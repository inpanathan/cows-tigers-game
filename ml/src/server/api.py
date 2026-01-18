"""FastAPI server for serving the RL model to Unity."""

import os
import numpy as np
from typing import Optional, List
from pydantic import BaseModel
from fastapi import FastAPI, HTTPException
from fastapi.middleware.cors import CORSMiddleware

from ..game.game_state import GameState, Player, GamePhase
from ..game.board import Board, PieceType
from ..game.move import Move
from ..model.network import AaduPuliNetwork
from ..model.mcts import MCTS

# Global model and MCTS instances
model: Optional[AaduPuliNetwork] = None
mcts: Optional[MCTS] = None
model_path: Optional[str] = None

# FastAPI app
app = FastAPI(
    title="Aadu Puli Attam RL API",
    description="API for serving RL model predictions to Unity game",
    version="1.0.0"
)

# Enable CORS for Unity to connect
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)


class GameStateRequest(BaseModel):
    """Request model for game state."""
    board: List[int]  # 23 piece types (0=empty, 1=tiger, 2=goat)
    current_player: str  # "tiger" or "goat"
    phase: str  # "placing" or "moving"
    tigers_placed: int
    goats_placed: int
    goats_captured: int


class MoveResponse(BaseModel):
    """Response model for move prediction."""
    move_type: str  # "placement", "regular", or "capture"
    from_pos: int  # -1 for placement
    to_pos: int
    confidence: float


class HealthResponse(BaseModel):
    """Health check response."""
    status: str
    model_loaded: bool
    model_path: Optional[str]


def load_model(path: str, num_simulations: int = 800) -> None:
    """Load the RL model from file."""
    global model, mcts, model_path

    if not os.path.exists(path):
        raise FileNotFoundError(f"Model file not found: {path}")

    model = AaduPuliNetwork.load(path)
    model.eval()

    mcts = MCTS(
        network=model,
        num_simulations=num_simulations,
        temperature=0,  # Deterministic for inference
        add_dirichlet_noise=False
    )

    model_path = path


def request_to_game_state(request: GameStateRequest) -> GameState:
    """Convert API request to GameState object."""
    state = GameState()

    # Set board positions
    for i, piece in enumerate(request.board):
        if piece == 1:
            state.board.set_piece_at(i, PieceType.TIGER)
        elif piece == 2:
            state.board.set_piece_at(i, PieceType.GOAT)

    # Set current player
    state.current_player = Player.TIGER if request.current_player.lower() == "tiger" else Player.GOAT

    # Set phase
    state.phase = GamePhase.PLACING if request.phase.lower() == "placing" else GamePhase.MOVING

    # Set counters
    state.tigers_placed = request.tigers_placed
    state.goats_placed = request.goats_placed
    state.goats_captured = request.goats_captured

    return state


@app.get("/health", response_model=HealthResponse)
async def health_check():
    """Check if server and model are ready."""
    return HealthResponse(
        status="healthy",
        model_loaded=(model is not None),
        model_path=model_path
    )


@app.post("/predict", response_model=MoveResponse)
async def predict_move(request: GameStateRequest):
    """
    Predict the best move for the given game state.

    Request body:
        board: List of 23 integers (0=empty, 1=tiger, 2=goat)
        current_player: "tiger" or "goat"
        phase: "placing" or "moving"
        tigers_placed: Number of tigers placed (0-3)
        goats_placed: Number of goats placed (0-15)
        goats_captured: Number of goats captured (0-5)

    Returns:
        move_type: Type of move ("placement", "regular", "capture")
        from_pos: Starting position (-1 for placement)
        to_pos: Destination position
        confidence: Model's confidence in the move (0-1)
    """
    if model is None or mcts is None:
        raise HTTPException(status_code=503, detail="Model not loaded")

    # Validate request
    if len(request.board) != 23:
        raise HTTPException(status_code=400, detail="Board must have 23 positions")

    if request.current_player.lower() not in ["tiger", "goat"]:
        raise HTTPException(status_code=400, detail="current_player must be 'tiger' or 'goat'")

    if request.phase.lower() not in ["placing", "moving"]:
        raise HTTPException(status_code=400, detail="phase must be 'placing' or 'moving'")

    try:
        # Convert request to game state
        state = request_to_game_state(request)

        # Check if game is over
        legal_moves = state.get_legal_moves()
        if not legal_moves:
            raise HTTPException(status_code=400, detail="No legal moves available")

        # Get best move using MCTS
        move, action_probs = mcts.search(state)

        # Calculate confidence as the probability of the chosen action
        action_idx = move.to_action_index()
        confidence = float(action_probs[action_idx])

        # Determine move type string
        if move.is_placement:
            move_type = "placement"
        elif move.is_capture:
            move_type = "capture"
        else:
            move_type = "regular"

        return MoveResponse(
            move_type=move_type,
            from_pos=move.from_pos,
            to_pos=move.to_pos,
            confidence=confidence
        )

    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


@app.post("/predict/fast", response_model=MoveResponse)
async def predict_move_fast(request: GameStateRequest):
    """
    Fast move prediction using only neural network (no MCTS).

    Faster but potentially lower quality than /predict endpoint.
    """
    if model is None:
        raise HTTPException(status_code=503, detail="Model not loaded")

    if len(request.board) != 23:
        raise HTTPException(status_code=400, detail="Board must have 23 positions")

    try:
        # Convert request to game state
        state = request_to_game_state(request)

        # Get legal moves
        legal_moves = state.get_legal_moves()
        if not legal_moves:
            raise HTTPException(status_code=400, detail="No legal moves available")

        # Get neural network prediction
        state_tensor = state.get_state_tensor()
        valid_mask = state.get_valid_action_mask()
        policy, value = model.predict(state_tensor, valid_mask)

        # Select move with highest probability
        best_action_idx = np.argmax(policy)
        confidence = float(policy[best_action_idx])

        # Find corresponding move
        move = None
        for m in legal_moves:
            if m.to_action_index() == best_action_idx:
                move = m
                break

        if move is None:
            # Fallback to first legal move
            move = legal_moves[0]
            confidence = 0.0

        # Determine move type string
        if move.is_placement:
            move_type = "placement"
        elif move.is_capture:
            move_type = "capture"
        else:
            move_type = "regular"

        return MoveResponse(
            move_type=move_type,
            from_pos=move.from_pos,
            to_pos=move.to_pos,
            confidence=confidence
        )

    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


@app.get("/model/info")
async def model_info():
    """Get information about the loaded model."""
    if model is None:
        raise HTTPException(status_code=503, detail="Model not loaded")

    return {
        "model_path": model_path,
        "hidden_size": model.input_fc.out_features,
        "num_res_blocks": len(model.res_blocks),
        "device": next(model.parameters()).device.type
    }
