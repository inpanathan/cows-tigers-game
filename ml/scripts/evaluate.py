#!/usr/bin/env python3
"""Evaluation script for Aadu Puli Attam models."""

import argparse
import os
import sys
from tqdm import tqdm

# Add project root to path
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

from src.game.game_state import GameState, Player
from src.game.board import Board
from src.model.network import AaduPuliNetwork
from src.model.mcts import MCTS


class MinimaxOpponent:
    """Simple minimax opponent for evaluation."""

    def __init__(self, player: Player, depth: int = 4):
        self.player = player
        self.depth = depth

    def get_best_move(self, state: GameState):
        """Get best move using minimax."""
        moves = state.get_legal_moves()
        if not moves:
            return None

        best_move = moves[0]
        best_score = float('-inf')

        for move in moves:
            new_state = state.clone()
            new_state.apply_move(move)
            score = -self._minimax(new_state, self.depth - 1, float('-inf'), float('inf'), False)
            if score > best_score:
                best_score = score
                best_move = move

        return best_move

    def _minimax(self, state: GameState, depth: int, alpha: float, beta: float, maximizing: bool) -> float:
        if state.is_game_over:
            if state.winner == self.player:
                return 10000 + depth
            else:
                return -10000 - depth

        if depth == 0:
            return self._evaluate(state)

        moves = state.get_legal_moves()
        if not moves:
            return -10000 if maximizing else 10000

        if maximizing:
            max_eval = float('-inf')
            for move in moves:
                new_state = state.clone()
                new_state.apply_move(move)
                eval_score = self._minimax(new_state, depth - 1, alpha, beta, False)
                max_eval = max(max_eval, eval_score)
                alpha = max(alpha, eval_score)
                if beta <= alpha:
                    break
            return max_eval
        else:
            min_eval = float('inf')
            for move in moves:
                new_state = state.clone()
                new_state.apply_move(move)
                eval_score = self._minimax(new_state, depth - 1, alpha, beta, True)
                min_eval = min(min_eval, eval_score)
                beta = min(beta, eval_score)
                if beta <= alpha:
                    break
            return min_eval

    def _evaluate(self, state: GameState) -> float:
        """Simple evaluation function."""
        if self.player == Player.TIGER:
            # Tiger: maximize captures, maximize mobility
            score = state.goats_captured * 100
            tiger_moves = len([m for m in state.get_legal_moves()
                             if state.current_player == Player.TIGER])
            score += tiger_moves * 5
            return score
        else:
            # Goat: minimize captures, block tigers
            score = -state.goats_captured * 100
            goats_on_board = state.board.count_pieces(2)  # PieceType.GOAT = 2
            score += goats_on_board * 10
            return score


def evaluate_model(
    model_path: str,
    opponent: str = "minimax",
    num_games: int = 100,
    num_simulations: int = 800,
    minimax_depth: int = 4
):
    """Evaluate a trained model."""
    print(f"Loading model from {model_path}...")
    model = AaduPuliNetwork.load(model_path)
    model.eval()

    mcts = MCTS(
        network=model,
        num_simulations=num_simulations,
        temperature=0,
        add_dirichlet_noise=False
    )

    results = {
        'rl_wins_as_tiger': 0,
        'rl_wins_as_goat': 0,
        'minimax_wins': 0,
        'draws': 0,
        'total_moves': 0
    }

    print(f"Evaluating against {opponent} opponent ({num_games} games)...")

    for game_idx in tqdm(range(num_games)):
        # Alternate roles
        rl_plays_tiger = (game_idx % 2 == 0)

        state = GameState()
        move_count = 0

        # Create minimax opponent for the role RL doesn't play
        if rl_plays_tiger:
            minimax_player = MinimaxOpponent(Player.GOAT, minimax_depth)
        else:
            minimax_player = MinimaxOpponent(Player.TIGER, minimax_depth)

        while not state.is_game_over and move_count < 500:
            is_tiger_turn = (state.current_player == Player.TIGER)
            use_rl = (is_tiger_turn == rl_plays_tiger)

            if use_rl:
                move = mcts.get_best_move(state)
            else:
                move = minimax_player.get_best_move(state)

            if move is None:
                break

            state.apply_move(move)
            move_count += 1

        results['total_moves'] += move_count

        # Record result
        if state.winner is None:
            results['draws'] += 1
        elif state.winner == Player.TIGER:
            if rl_plays_tiger:
                results['rl_wins_as_tiger'] += 1
            else:
                results['minimax_wins'] += 1
        else:  # Goat wins
            if not rl_plays_tiger:
                results['rl_wins_as_goat'] += 1
            else:
                results['minimax_wins'] += 1

    # Calculate statistics
    rl_total_wins = results['rl_wins_as_tiger'] + results['rl_wins_as_goat']
    win_rate = (rl_total_wins + 0.5 * results['draws']) / num_games
    avg_moves = results['total_moves'] / num_games

    print("\n" + "=" * 50)
    print("EVALUATION RESULTS")
    print("=" * 50)
    print(f"RL Model: {model_path}")
    print(f"Opponent: {opponent} (depth={minimax_depth})")
    print(f"Games played: {num_games}")
    print("-" * 50)
    print(f"RL wins as Tiger: {results['rl_wins_as_tiger']}")
    print(f"RL wins as Goat:  {results['rl_wins_as_goat']}")
    print(f"RL total wins:    {rl_total_wins}")
    print(f"Minimax wins:     {results['minimax_wins']}")
    print(f"Draws:            {results['draws']}")
    print("-" * 50)
    print(f"Win rate: {win_rate:.1%}")
    print(f"Average moves per game: {avg_moves:.1f}")
    print("=" * 50)

    return results


def main():
    parser = argparse.ArgumentParser(description="Evaluate Aadu Puli Attam RL model")

    parser.add_argument(
        "--model",
        type=str,
        required=True,
        help="Path to trained model"
    )
    parser.add_argument(
        "--opponent",
        type=str,
        default="minimax",
        choices=["minimax", "random"],
        help="Opponent type"
    )
    parser.add_argument(
        "--games",
        type=int,
        default=100,
        help="Number of evaluation games"
    )
    parser.add_argument(
        "--simulations",
        type=int,
        default=800,
        help="MCTS simulations per move"
    )
    parser.add_argument(
        "--minimax-depth",
        type=int,
        default=4,
        help="Minimax search depth"
    )

    args = parser.parse_args()

    evaluate_model(
        model_path=args.model,
        opponent=args.opponent,
        num_games=args.games,
        num_simulations=args.simulations,
        minimax_depth=args.minimax_depth
    )


if __name__ == "__main__":
    main()
