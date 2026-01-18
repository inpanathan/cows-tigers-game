"""AlphaZero training loop for Aadu Puli Attam."""

import os
import torch
import torch.nn as nn
import torch.optim as optim
import numpy as np
from typing import Dict, Any, Optional, Tuple
from dataclasses import dataclass
from tqdm import tqdm
import logging

from ..game.game_state import GameState, Player
from ..game.move import NUM_ACTIONS
from ..model.network import AaduPuliNetwork, create_model
from ..model.mcts import MCTS
from .self_play import SelfPlay, ParallelSelfPlay, GameRecord
from .replay_buffer import ReplayBuffer

logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)


@dataclass
class TrainingConfig:
    """Configuration for AlphaZero training."""
    # Training loop
    num_iterations: int = 100
    games_per_iteration: int = 100
    training_epochs: int = 10
    batch_size: int = 256
    learning_rate: float = 0.001
    weight_decay: float = 1e-4

    # MCTS
    num_simulations: int = 800
    c_puct: float = 1.5
    temperature: float = 1.0
    temperature_drop_move: int = 10

    # Model
    hidden_size: int = 256
    num_res_blocks: int = 4

    # Evaluation
    eval_games: int = 20
    eval_threshold: float = 0.55  # Win rate threshold to replace best model

    # Replay buffer
    buffer_size: int = 100000

    # Checkpointing
    checkpoint_dir: str = "models"
    checkpoint_frequency: int = 5

    # Parallel self-play
    num_workers: int = 4

    @classmethod
    def from_dict(cls, config: Dict[str, Any]) -> 'TrainingConfig':
        """Create config from dictionary."""
        return cls(**{k: v for k, v in config.items() if k in cls.__dataclass_fields__})


class Trainer:
    """
    AlphaZero training loop.

    The training process:
    1. Generate self-play games using current best model + MCTS
    2. Train new model on collected experiences
    3. Evaluate new model against current best
    4. If new model wins > threshold, replace best model
    5. Repeat
    """

    def __init__(
        self,
        config: TrainingConfig,
        device: str = None
    ):
        """
        Initialize trainer.

        Args:
            config: Training configuration
            device: Device to train on (default: auto-detect)
        """
        self.config = config
        self.device = device or ('cuda' if torch.cuda.is_available() else 'cpu')

        # Initialize model
        self.model = create_model(
            hidden_size=config.hidden_size,
            num_res_blocks=config.num_res_blocks,
            device=self.device
        )
        self.best_model = create_model(
            hidden_size=config.hidden_size,
            num_res_blocks=config.num_res_blocks,
            device=self.device
        )
        self.best_model.load_state_dict(self.model.state_dict())

        # Initialize optimizer
        self.optimizer = optim.Adam(
            self.model.parameters(),
            lr=config.learning_rate,
            weight_decay=config.weight_decay
        )

        # Initialize replay buffer
        self.replay_buffer = ReplayBuffer(max_size=config.buffer_size)

        # Create checkpoint directory
        os.makedirs(config.checkpoint_dir, exist_ok=True)

        # Training statistics
        self.iteration = 0
        self.total_games = 0
        self.training_history = []

    def train(self, resume_from: str = None) -> None:
        """
        Run the full training loop.

        Args:
            resume_from: Optional path to checkpoint to resume from
        """
        if resume_from:
            self.load_checkpoint(resume_from)

        logger.info(f"Starting training on {self.device}")
        logger.info(f"Config: {self.config}")

        for iteration in range(self.iteration, self.config.num_iterations):
            self.iteration = iteration
            logger.info(f"\n{'='*50}")
            logger.info(f"Iteration {iteration + 1}/{self.config.num_iterations}")
            logger.info(f"{'='*50}")

            # 1. Self-play: generate games
            logger.info("Generating self-play games...")
            games = self._generate_games()
            self._process_games(games)

            # 2. Training: update model
            logger.info(f"Training on {len(self.replay_buffer)} experiences...")
            train_loss = self._train_epoch()

            # 3. Evaluation: compare new model vs best
            logger.info("Evaluating new model...")
            win_rate = self._evaluate_model()

            # 4. Update best model if improved
            if win_rate >= self.config.eval_threshold:
                logger.info(f"New model wins {win_rate:.1%} - updating best model!")
                self.best_model.load_state_dict(self.model.state_dict())
            else:
                logger.info(f"New model wins {win_rate:.1%} - keeping current best")

            # Record stats
            stats = {
                'iteration': iteration + 1,
                'games': len(games),
                'buffer_size': len(self.replay_buffer),
                'train_loss': train_loss,
                'win_rate': win_rate
            }
            self.training_history.append(stats)
            logger.info(f"Stats: {stats}")

            # Checkpoint
            if (iteration + 1) % self.config.checkpoint_frequency == 0:
                self.save_checkpoint(f"checkpoint_{iteration + 1}.pt")

        # Save final model
        self.save_checkpoint("final.pt")
        self.best_model.save(os.path.join(self.config.checkpoint_dir, "best.pt"))
        logger.info("Training complete!")

    def _generate_games(self) -> list:
        """Generate self-play games using the best model."""
        self.best_model.eval()

        if self.config.num_workers > 1:
            self_play = ParallelSelfPlay(
                network=self.best_model,
                num_workers=self.config.num_workers,
                num_simulations=self.config.num_simulations,
                c_puct=self.config.c_puct,
                temperature=self.config.temperature,
                temperature_drop_move=self.config.temperature_drop_move
            )
        else:
            self_play = SelfPlay(
                network=self.best_model,
                num_simulations=self.config.num_simulations,
                c_puct=self.config.c_puct,
                temperature=self.config.temperature,
                temperature_drop_move=self.config.temperature_drop_move
            )

        games = []
        pbar = tqdm(total=self.config.games_per_iteration, desc="Self-play")

        def progress_callback(completed, total, game):
            pbar.update(1)
            pbar.set_postfix({'moves': game.num_moves, 'winner': game.winner.name if game.winner else 'draw'})

        games = self_play.generate_games(
            self.config.games_per_iteration,
            progress_callback=progress_callback
        )
        pbar.close()

        self.total_games += len(games)
        return games

    def _process_games(self, games: list) -> None:
        """Add game experiences to replay buffer."""
        for game in games:
            if game.winner is None:
                # Draw - value is 0 for both players
                winner_value = 0.0
            elif game.winner == Player.TIGER:
                # Tiger (first player) won
                winner_value = 1.0
            else:
                # Goat (second player) won
                winner_value = -1.0

            self.replay_buffer.add_game(game.states, game.policies, winner_value)

    def _train_epoch(self) -> float:
        """Train the model for one epoch on replay buffer data."""
        self.model.train()
        total_loss = 0.0
        num_batches = 0

        # Calculate number of batches
        buffer_size = len(self.replay_buffer)
        batches_per_epoch = max(1, buffer_size // self.config.batch_size)

        pbar = tqdm(total=self.config.training_epochs * batches_per_epoch, desc="Training")

        for epoch in range(self.config.training_epochs):
            for _ in range(batches_per_epoch):
                # Sample batch
                states, policies, values = self.replay_buffer.sample(self.config.batch_size)

                # Convert to tensors
                states = torch.from_numpy(states).float().to(self.device)
                policies = torch.from_numpy(policies).float().to(self.device)
                values = torch.from_numpy(values).float().to(self.device)

                # Forward pass
                self.optimizer.zero_grad()
                log_policy, value_pred = self.model(states)

                # Policy loss (cross-entropy)
                policy_loss = -torch.sum(policies * log_policy) / policies.shape[0]

                # Value loss (MSE)
                value_loss = torch.mean((value_pred.squeeze() - values) ** 2)

                # Total loss
                loss = policy_loss + value_loss
                total_loss += loss.item()
                num_batches += 1

                # Backward pass
                loss.backward()
                self.optimizer.step()

                pbar.update(1)
                pbar.set_postfix({'loss': loss.item()})

        pbar.close()
        return total_loss / num_batches

    def _evaluate_model(self) -> float:
        """
        Evaluate new model against best model.

        Returns:
            Win rate of new model against best model
        """
        self.model.eval()
        self.best_model.eval()

        wins = 0
        draws = 0

        for game_idx in tqdm(range(self.config.eval_games), desc="Evaluation"):
            # Alternate who plays first
            new_plays_tiger = (game_idx % 2 == 0)

            # Create MCTS for both models
            new_mcts = MCTS(
                network=self.model,
                num_simulations=self.config.num_simulations,
                c_puct=self.config.c_puct,
                temperature=0,  # Deterministic for evaluation
                add_dirichlet_noise=False
            )
            best_mcts = MCTS(
                network=self.best_model,
                num_simulations=self.config.num_simulations,
                c_puct=self.config.c_puct,
                temperature=0,
                add_dirichlet_noise=False
            )

            # Play game
            state = GameState()
            move_count = 0

            while not state.is_game_over and move_count < 500:
                is_tiger_turn = (state.current_player == Player.TIGER)
                use_new_model = (is_tiger_turn == new_plays_tiger)

                mcts = new_mcts if use_new_model else best_mcts
                move = mcts.get_best_move(state)
                state.apply_move(move)
                move_count += 1

            # Determine result for new model
            if state.winner is None:
                draws += 1
            elif (state.winner == Player.TIGER) == new_plays_tiger:
                wins += 1

        # Win rate includes draws as 0.5
        win_rate = (wins + 0.5 * draws) / self.config.eval_games
        logger.info(f"Evaluation: {wins} wins, {draws} draws, {self.config.eval_games - wins - draws} losses")
        return win_rate

    def save_checkpoint(self, filename: str) -> None:
        """Save training checkpoint."""
        path = os.path.join(self.config.checkpoint_dir, filename)
        checkpoint = {
            'iteration': self.iteration,
            'model_state': self.model.state_dict(),
            'best_model_state': self.best_model.state_dict(),
            'optimizer_state': self.optimizer.state_dict(),
            'total_games': self.total_games,
            'training_history': self.training_history,
            'config': self.config.__dict__
        }
        torch.save(checkpoint, path)
        logger.info(f"Saved checkpoint to {path}")

    def load_checkpoint(self, path: str) -> None:
        """Load training checkpoint or model-only checkpoint."""
        checkpoint = torch.load(path, map_location=self.device)

        # Check if this is a full training checkpoint or model-only checkpoint
        if 'iteration' in checkpoint:
            # Full training checkpoint
            self.iteration = checkpoint['iteration']
            self.model.load_state_dict(checkpoint['model_state'])
            self.best_model.load_state_dict(checkpoint['best_model_state'])
            self.optimizer.load_state_dict(checkpoint['optimizer_state'])
            self.total_games = checkpoint['total_games']
            self.training_history = checkpoint['training_history']
            logger.info(f"Loaded full checkpoint from {path} (iteration {self.iteration})")
        elif 'state_dict' in checkpoint:
            # Model-only checkpoint (e.g., from network.save())
            self.model.load_state_dict(checkpoint['state_dict'])
            self.best_model.load_state_dict(checkpoint['state_dict'])
            self.iteration = 0
            self.total_games = 0
            self.training_history = []
            logger.info(f"Loaded model weights from {path} (starting from iteration 0)")
        else:
            raise ValueError(f"Unknown checkpoint format. Keys: {list(checkpoint.keys())}")
