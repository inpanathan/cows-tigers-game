# Aadu Puli Attam - AlphaZero RL Training

This module implements an AlphaZero-style reinforcement learning system for the Aadu Puli Attam (Goats and Tigers) game.

## Overview

The system uses:
- **Neural Network**: Policy + Value network for board evaluation
- **MCTS**: Monte Carlo Tree Search with neural network priors
- **Self-Play**: Generates training data by playing against itself
- **Training Loop**: AlphaZero-style iteration (self-play → train → evaluate)

## Installation

```bash
cd ml
pip install -r requirements.txt
```

## Quick Start

### 1. Train a Model

```bash
# Start training with default config
python scripts/train.py --config configs/training_config.yaml

# Quick training (fewer iterations for testing)
python scripts/train.py --iterations 5 --games 10 --simulations 100

# Resume from checkpoint
python scripts/train.py --resume models/checkpoint_50.pt
```

### 2. Evaluate a Model

```bash
# Evaluate against minimax opponent
python scripts/evaluate.py --model models/best.pt --games 100

# Evaluate with different minimax depth
python scripts/evaluate.py --model models/best.pt --minimax-depth 6
```

### 3. Serve Model for Unity

```bash
# Start the API server
python scripts/serve.py --model models/best.pt --port 5001

# The API will be available at http://localhost:5001
# API docs: http://localhost:5001/docs
```

## Project Structure

```
ml/
├── src/
│   ├── game/              # Python game logic (mirrors Unity C#)
│   │   ├── board.py       # Board representation and adjacency
│   │   ├── game_state.py  # Game state and legal moves
│   │   └── move.py        # Move representation
│   ├── model/             # Neural network and MCTS
│   │   ├── network.py     # AlphaZero neural network
│   │   └── mcts.py        # Monte Carlo Tree Search
│   ├── training/          # Training infrastructure
│   │   ├── self_play.py   # Self-play game generation
│   │   ├── replay_buffer.py # Experience storage
│   │   └── trainer.py     # Training loop
│   └── server/            # HTTP API for Unity
│       └── api.py         # FastAPI server
├── scripts/               # Entry point scripts
│   ├── train.py          # Training script
│   ├── evaluate.py       # Evaluation script
│   └── serve.py          # Server script
├── configs/              # Configuration files
│   └── training_config.yaml
├── models/               # Saved model checkpoints
└── requirements.txt
```

## API Reference

### POST /predict

Get the best move using MCTS.

**Request:**
```json
{
    "board": [0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0],
    "current_player": "tiger",
    "phase": "placing",
    "tigers_placed": 0,
    "goats_placed": 0,
    "goats_captured": 0
}
```

**Response:**
```json
{
    "move_type": "placement",
    "from_pos": -1,
    "to_pos": 10,
    "confidence": 0.85
}
```

### POST /predict/fast

Get a move using only the neural network (faster, but lower quality).

### GET /health

Check server status and model loading.

### GET /model/info

Get information about the loaded model.

## Configuration

Edit `configs/training_config.yaml` to customize:

| Parameter | Description | Default |
|-----------|-------------|---------|
| `num_iterations` | Training iterations | 100 |
| `games_per_iteration` | Self-play games per iteration | 100 |
| `num_simulations` | MCTS simulations per move | 800 |
| `hidden_size` | Neural network hidden layer size | 256 |
| `num_res_blocks` | Number of residual blocks | 4 |
| `learning_rate` | Adam optimizer learning rate | 0.001 |
| `num_workers` | Parallel self-play workers | 4 |

## Training Tips

1. **Start small**: Use `--simulations 100 --games 10` for quick iteration
2. **Monitor progress**: Check training loss and evaluation win rate
3. **GPU acceleration**: Training automatically uses CUDA if available
4. **Adjust difficulty**: Increase `num_simulations` for stronger play

## Unity Integration

The trained model can be used in Unity via:

1. **HTTP API**: Start the server and connect from Unity
2. **ONNX Export**: Export to ONNX for direct Unity inference

See `RLModelClient.cs` in the Unity project for HTTP integration.
