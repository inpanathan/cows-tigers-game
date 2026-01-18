# Reinforcement Learning AI for Aadu Puli Attam

## Overview
Replace the current Minimax AI with an AlphaZero-style reinforcement learning model that can play both Tiger and Goat roles, with configurable integration via HTTP API or Unity ML-Agents.

---

## Project Structure

```
game_project/
├── clients/unity/Assets/Scripts/
│   └── AI/
│       ├── GameAI.cs              # Existing (keep as fallback)
│       ├── IAIPlayer.cs           # NEW: Interface for AI implementations
│       ├── RLModelClient.cs       # NEW: HTTP client for RL model
│       ├── MLAgentsAI.cs          # NEW: Unity ML-Agents integration
│       └── AIFactory.cs           # NEW: Factory to select AI implementation
├── ml/                            # NEW: RL Training Module
│   ├── src/
│   │   ├── game/
│   │   │   ├── __init__.py
│   │   │   ├── board.py           # Python port of Board.cs
│   │   │   ├── game_state.py      # Python port of GameState.cs
│   │   │   └── move.py            # Python port of Move.cs
│   │   ├── model/
│   │   │   ├── __init__.py
│   │   │   ├── network.py         # Neural network (policy + value heads)
│   │   │   └── mcts.py            # Monte Carlo Tree Search
│   │   ├── training/
│   │   │   ├── __init__.py
│   │   │   ├── self_play.py       # Self-play game generation
│   │   │   ├── trainer.py         # Training loop
│   │   │   └── replay_buffer.py   # Experience storage
│   │   └── server/
│   │       ├── __init__.py
│   │       └── api.py             # FastAPI server for Unity
│   ├── scripts/
│   │   ├── train.py               # Training entry point
│   │   ├── evaluate.py            # Model evaluation
│   │   └── serve.py               # Start model server
│   ├── models/                    # Saved model checkpoints
│   ├── configs/
│   │   └── training_config.yaml   # Hyperparameters
│   ├── requirements.txt
│   └── README.md
```

---

## Phase 1: Python Game Environment

### Files to Create:
- `ml/src/game/board.py` - Port Board.cs logic (23 positions, adjacency, valid jumps)
- `ml/src/game/game_state.py` - Port GameState.cs (legal moves, apply move, win conditions)
- `ml/src/game/move.py` - Port Move.cs (placement, regular, capture moves)

### State Representation (for neural network input):
```
Shape: (7, 23) tensor
- Channel 0: Tiger positions (1 where tiger, 0 elsewhere)
- Channel 1: Goat positions (1 where goat, 0 elsewhere)
- Channel 2: Empty positions (1 where empty, 0 elsewhere)
- Channel 3: Current player (all 1s if Tiger's turn, all 0s if Goat)
- Channel 4: Game phase (all 1s if placing, all 0s if moving)
- Channel 5: Tigers placed / 3 (normalized)
- Channel 6: Goats captured / 5 (normalized)
```

### Action Space:
- Total actions: 23 (placement) + 23*23 (moves) = 552 possible actions
- Mask invalid actions during inference

---

## Phase 2: AlphaZero Neural Network

### Architecture (`ml/src/model/network.py`):
```python
class AaduPuliNetwork(nn.Module):
    # Input: (batch, 7, 23) state representation

    # Shared trunk:
    # - Flatten to (batch, 161)
    # - FC(161 -> 256) + ReLU + BatchNorm
    # - FC(256 -> 256) + ReLU + BatchNorm
    # - FC(256 -> 256) + ReLU + BatchNorm

    # Policy head:
    # - FC(256 -> 552) + Softmax
    # - Output: action probabilities

    # Value head:
    # - FC(256 -> 64) + ReLU
    # - FC(64 -> 1) + Tanh
    # - Output: position evaluation [-1, 1]
```

### MCTS (`ml/src/model/mcts.py`):
- Implements UCB selection with neural network priors
- Configurable: simulations=800, c_puct=1.5, temperature schedule
- Returns action probabilities from visit counts

---

## Phase 3: Training Infrastructure

### Self-Play (`ml/src/training/self_play.py`):
- Plays games using current best model + MCTS
- Collects (state, policy_target, value_target) tuples
- Supports parallel game generation

### Trainer (`ml/src/training/trainer.py`):
- AlphaZero training loop:
  1. Generate N games via self-play
  2. Train network on replay buffer
  3. Evaluate new model vs current best
  4. Replace best if win rate > 55%
- Checkpoints saved to `ml/models/`

### Config (`ml/configs/training_config.yaml`):
```yaml
training:
  num_iterations: 100
  games_per_iteration: 100
  training_epochs: 10
  batch_size: 256
  learning_rate: 0.001

mcts:
  num_simulations: 800
  c_puct: 1.5
  temperature: 1.0
  temperature_drop_move: 10

model:
  hidden_size: 256
  num_layers: 3
```

---

## Phase 4: Model Server

### FastAPI Server (`ml/src/server/api.py`):
```python
POST /predict
Request: {
    "board": [0,0,0,...],  # 23 piece types (0=empty, 1=tiger, 2=goat)
    "current_player": "tiger",
    "phase": "placing",
    "tigers_placed": 2,
    "goats_placed": 5,
    "goats_captured": 1
}
Response: {
    "move": {"type": "placement", "to": 15},
    "confidence": 0.85
}
```

### Startup Script (`ml/scripts/serve.py`):
```bash
python ml/scripts/serve.py --model models/best.pt --port 5001
```

---

## Phase 5: Unity Integration

### Interface (`IAIPlayer.cs`):
```csharp
public interface IAIPlayer
{
    Move GetBestMove(GameState state);
    bool IsReady { get; }
}
```

### HTTP Client (`RLModelClient.cs`):
- Implements IAIPlayer
- Sends game state to Python server via HTTP POST
- Parses response into Move object
- Configurable server URL

### ML-Agents (`MLAgentsAI.cs`):
- Implements IAIPlayer
- Uses Unity ML-Agents for direct inference
- Loads ONNX model exported from PyTorch

### Factory (`AIFactory.cs`):
```csharp
public enum AIMode { Minimax, RLHttp, MLAgents }

public static IAIPlayer CreateAI(Player player, AIMode mode, DifficultyLevel difficulty)
{
    return mode switch
    {
        AIMode.Minimax => new GameAI(player, difficulty),
        AIMode.RLHttp => new RLModelClient(serverUrl),
        AIMode.MLAgents => new MLAgentsAI(modelPath),
        _ => new GameAI(player, difficulty)
    };
}
```

### GameController Changes:
- Replace direct `GameAI` usage with `IAIPlayer` interface
- Add AI mode selection to UI (dropdown or settings)
- Fallback to Minimax if RL server unavailable

---

## Scripts

### `ml/scripts/train.py`:
```bash
# Start training from scratch
python ml/scripts/train.py --config configs/training_config.yaml

# Resume from checkpoint
python ml/scripts/train.py --resume models/checkpoint_50.pt
```

### `ml/scripts/evaluate.py`:
```bash
# Evaluate model against Minimax
python ml/scripts/evaluate.py --model models/best.pt --opponent minimax --games 100
```

### `ml/scripts/serve.py`:
```bash
# Start inference server
python ml/scripts/serve.py --model models/best.pt --port 5001
```

---

## Implementation Order

1. **Python Game Logic** (~2 files)
   - Port Board, GameState, Move to Python
   - Add unit tests to verify parity with C#

2. **Neural Network + MCTS** (~2 files)
   - Implement network architecture
   - Implement MCTS with neural network priors

3. **Training Loop** (~3 files)
   - Self-play generation
   - Replay buffer
   - Training and evaluation

4. **API Server** (~1 file)
   - FastAPI endpoints
   - Model loading

5. **Unity Refactoring** (~4 files)
   - IAIPlayer interface
   - RLModelClient HTTP implementation
   - MLAgentsAI implementation
   - AIFactory and GameController updates

6. **Scripts + Config** (~3 files)
   - Training script
   - Evaluation script
   - Serve script

---

## Verification

### Training Verification:
```bash
cd ml
pip install -r requirements.txt
python scripts/train.py --config configs/training_config.yaml --iterations 5
# Should see loss decreasing, games completing
```

### Server Verification:
```bash
python scripts/serve.py --model models/best.pt --port 5000
curl -X POST http://localhost:5001/predict -H "Content-Type: application/json" \
  -d '{"board":[0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0],"current_player":"tiger","phase":"placing","tigers_placed":0,"goats_placed":0,"goats_captured":0}'
# Should return valid move JSON
```

### Unity Integration Verification:
1. Start Python server: `python ml/scripts/serve.py`
2. Open Unity project
3. Select "RL (HTTP)" as AI mode
4. Play game - AI moves should come from RL model
5. If server unavailable, should fallback to Minimax

### Performance Evaluation:
```bash
python scripts/evaluate.py --model models/best.pt --opponent minimax --games 100
# Target: >70% win rate against Hard Minimax
```

---

## Dependencies

### Python (`ml/requirements.txt`):
```
torch>=2.0.0
numpy>=1.24.0
fastapi>=0.100.0
uvicorn>=0.22.0
pyyaml>=6.0
tqdm>=4.65.0
```

### Unity:
- ML-Agents package (optional, for MLAgentsAI mode)
- Newtonsoft.Json (for HTTP responses)

---

## Key Files to Modify

| File | Change |
|------|--------|
| `clients/unity/Assets/Scripts/AI/GameAI.cs` | Keep as fallback, no changes |
| `clients/unity/Assets/Scripts/UI/GameController.cs` | Use IAIPlayer interface, add AI mode selection |

## New Files to Create

| File | Purpose |
|------|---------|
| `ml/src/game/*.py` | Python game logic (3 files) |
| `ml/src/model/*.py` | Neural network + MCTS (2 files) |
| `ml/src/training/*.py` | Training infrastructure (3 files) |
| `ml/src/server/api.py` | FastAPI server |
| `ml/scripts/*.py` | Training/eval/serve scripts (3 files) |
| `ml/configs/training_config.yaml` | Hyperparameters |
| `clients/unity/Assets/Scripts/AI/IAIPlayer.cs` | AI interface |
| `clients/unity/Assets/Scripts/AI/RLModelClient.cs` | HTTP client |
| `clients/unity/Assets/Scripts/AI/MLAgentsAI.cs` | ML-Agents wrapper |
| `clients/unity/Assets/Scripts/AI/AIFactory.cs` | Factory pattern |
