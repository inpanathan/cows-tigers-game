"""Self-play game generation for AlphaZero training."""

import numpy as np
from typing import List, Tuple, Optional
from dataclasses import dataclass
from concurrent.futures import ProcessPoolExecutor, as_completed
import multiprocessing as mp

from ..game.game_state import GameState, Player
from ..game.move import Move, NUM_ACTIONS
from ..model.network import AaduPuliNetwork
from ..model.mcts import MCTS


@dataclass
class GameRecord:
    """Record of a complete self-play game."""
    states: List[np.ndarray]
    policies: List[np.ndarray]
    winner: Optional[Player]
    num_moves: int


class SelfPlay:
    """
    Self-play game generator for AlphaZero training.

    Plays games using MCTS with the current neural network
    to generate training data.
    """

    def __init__(
        self,
        network: AaduPuliNetwork,
        num_simulations: int = 800,
        c_puct: float = 1.5,
        temperature: float = 1.0,
        temperature_drop_move: int = 10
    ):
        """
        Initialize self-play generator.

        Args:
            network: Neural network for MCTS
            num_simulations: Number of MCTS simulations per move
            c_puct: Exploration constant for UCB
            temperature: Initial temperature for action selection
            temperature_drop_move: Move number after which temperature drops to 0
        """
        self.network = network
        self.num_simulations = num_simulations
        self.c_puct = c_puct
        self.temperature = temperature
        self.temperature_drop_move = temperature_drop_move

    def play_game(self) -> GameRecord:
        """
        Play a single self-play game.

        Returns:
            GameRecord with states, policies, and outcome
        """
        state = GameState()
        states: List[np.ndarray] = []
        policies: List[np.ndarray] = []
        move_count = 0

        while not state.is_game_over:
            # Determine temperature based on move count
            temp = self.temperature if move_count < self.temperature_drop_move else 0.0

            # Create MCTS with current settings
            mcts = MCTS(
                network=self.network,
                num_simulations=self.num_simulations,
                c_puct=self.c_puct,
                temperature=temp,
                add_dirichlet_noise=(move_count < self.temperature_drop_move)
            )

            # Store state before move
            states.append(state.get_state_tensor())

            # Run MCTS to get move and policy
            move, policy = mcts.search(state)
            policies.append(policy)

            # Apply move
            state.apply_move(move)
            move_count += 1

            # Safety check for very long games
            if move_count > 500:
                break

        return GameRecord(
            states=states,
            policies=policies,
            winner=state.winner,
            num_moves=move_count
        )

    def generate_games(
        self,
        num_games: int,
        progress_callback=None
    ) -> List[GameRecord]:
        """
        Generate multiple self-play games.

        Args:
            num_games: Number of games to generate
            progress_callback: Optional callback for progress updates

        Returns:
            List of GameRecords
        """
        games = []

        for i in range(num_games):
            game = self.play_game()
            games.append(game)

            if progress_callback:
                progress_callback(i + 1, num_games, game)

        return games


def play_single_game_worker(
    network_state: dict,
    network_config: dict,
    mcts_config: dict
) -> GameRecord:
    """
    Worker function for parallel game generation.

    Args:
        network_state: Network state dict for loading
        network_config: Network configuration
        mcts_config: MCTS configuration

    Returns:
        GameRecord of the played game
    """
    # Reconstruct network in worker process
    network = AaduPuliNetwork(
        hidden_size=network_config['hidden_size'],
        num_res_blocks=network_config['num_res_blocks']
    )
    network.load_state_dict(network_state)
    network.eval()

    # Create self-play instance
    self_play = SelfPlay(
        network=network,
        num_simulations=mcts_config['num_simulations'],
        c_puct=mcts_config['c_puct'],
        temperature=mcts_config['temperature'],
        temperature_drop_move=mcts_config['temperature_drop_move']
    )

    return self_play.play_game()


class ParallelSelfPlay:
    """
    Parallel self-play game generator using multiprocessing.
    """

    def __init__(
        self,
        network: AaduPuliNetwork,
        num_workers: int = None,
        num_simulations: int = 800,
        c_puct: float = 1.5,
        temperature: float = 1.0,
        temperature_drop_move: int = 10
    ):
        """
        Initialize parallel self-play generator.

        Args:
            network: Neural network for MCTS
            num_workers: Number of parallel workers (default: CPU count)
            num_simulations: Number of MCTS simulations per move
            c_puct: Exploration constant for UCB
            temperature: Initial temperature for action selection
            temperature_drop_move: Move number after which temperature drops to 0
        """
        self.network = network
        self.num_workers = num_workers or mp.cpu_count()

        self.network_config = {
            'hidden_size': network.input_fc.out_features,
            'num_res_blocks': len(network.res_blocks)
        }

        self.mcts_config = {
            'num_simulations': num_simulations,
            'c_puct': c_puct,
            'temperature': temperature,
            'temperature_drop_move': temperature_drop_move
        }

    def generate_games(
        self,
        num_games: int,
        progress_callback=None
    ) -> List[GameRecord]:
        """
        Generate multiple self-play games in parallel.

        Args:
            num_games: Number of games to generate
            progress_callback: Optional callback for progress updates

        Returns:
            List of GameRecords
        """
        # Get network state for workers
        network_state = self.network.state_dict()

        games = []

        # For small number of games, just run sequentially
        if num_games <= self.num_workers:
            self_play = SelfPlay(
                network=self.network,
                **{k: v for k, v in self.mcts_config.items()}
            )
            for i in range(num_games):
                game = self_play.play_game()
                games.append(game)
                if progress_callback:
                    progress_callback(i + 1, num_games, game)
            return games

        # Use ProcessPoolExecutor for parallel generation
        # Use 'spawn' context for CUDA compatibility (fork doesn't work with CUDA)
        ctx = mp.get_context('spawn')
        with ProcessPoolExecutor(max_workers=self.num_workers, mp_context=ctx) as executor:
            futures = [
                executor.submit(
                    play_single_game_worker,
                    network_state,
                    self.network_config,
                    self.mcts_config
                )
                for _ in range(num_games)
            ]

            completed = 0
            for future in as_completed(futures):
                game = future.result()
                games.append(game)
                completed += 1

                if progress_callback:
                    progress_callback(completed, num_games, game)

        return games
