#!/usr/bin/env python3
"""Training script for Aadu Puli Attam AlphaZero."""

import argparse
import os
import sys
import yaml

# Add project root to path
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

from src.training.trainer import Trainer, TrainingConfig


def main():
    parser = argparse.ArgumentParser(description="Train AlphaZero for Aadu Puli Attam")

    parser.add_argument(
        "--config",
        type=str,
        default="configs/training_config.yaml",
        help="Path to training config YAML file"
    )
    parser.add_argument(
        "--resume",
        type=str,
        default=None,
        help="Path to checkpoint to resume from"
    )
    parser.add_argument(
        "--iterations",
        type=int,
        default=None,
        help="Override number of training iterations"
    )
    parser.add_argument(
        "--games",
        type=int,
        default=None,
        help="Override games per iteration"
    )
    parser.add_argument(
        "--simulations",
        type=int,
        default=None,
        help="Override MCTS simulations per move"
    )
    parser.add_argument(
        "--workers",
        type=int,
        default=None,
        help="Override number of parallel workers"
    )
    parser.add_argument(
        "--device",
        type=str,
        default=None,
        help="Device to train on (cpu, cuda, mps)"
    )
    parser.add_argument(
        "--output-dir",
        type=str,
        default="models",
        help="Directory to save models"
    )

    args = parser.parse_args()

    # Load config
    config_path = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), args.config)
    if os.path.exists(config_path):
        with open(config_path, 'r') as f:
            config_dict = yaml.safe_load(f)
            # Flatten nested config
            flat_config = {}
            for section in config_dict.values():
                if isinstance(section, dict):
                    flat_config.update(section)
                else:
                    flat_config.update(config_dict)
                    break
            config = TrainingConfig.from_dict(flat_config)
    else:
        print(f"Config file not found: {config_path}")
        print("Using default configuration")
        config = TrainingConfig()

    # Override config with command line arguments
    if args.iterations is not None:
        config.num_iterations = args.iterations
    if args.games is not None:
        config.games_per_iteration = args.games
    if args.simulations is not None:
        config.num_simulations = args.simulations
    if args.workers is not None:
        config.num_workers = args.workers

    config.checkpoint_dir = args.output_dir

    print("=" * 60)
    print("Aadu Puli Attam AlphaZero Training")
    print("=" * 60)
    print(f"Iterations: {config.num_iterations}")
    print(f"Games per iteration: {config.games_per_iteration}")
    print(f"MCTS simulations: {config.num_simulations}")
    print(f"Parallel workers: {config.num_workers}")
    print(f"Output directory: {config.checkpoint_dir}")
    print("=" * 60)

    # Create trainer and start training
    trainer = Trainer(config, device=args.device)
    trainer.train(resume_from=args.resume)


if __name__ == "__main__":
    main()
