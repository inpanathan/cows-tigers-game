"""Game state representation for Aadu Puli Attam."""

from enum import IntEnum
from typing import List, Optional, Tuple
import numpy as np

from .board import Board, PieceType
from .move import Move, MoveType, NUM_ACTIONS


class Player(IntEnum):
    """Player in the game."""
    TIGER = 0
    GOAT = 1


class GamePhase(IntEnum):
    """Phase of the game."""
    PLACING = 0  # Placing goats (and tigers initially)
    MOVING = 1   # All pieces placed, now moving


class GameState:
    """
    Complete state of the game.

    Tracks board positions, current player, game phase,
    pieces placed, captures, and game over status.
    """

    def __init__(self):
        """Initialize a new game state."""
        self.board = Board()
        self.current_player = Player.TIGER
        self.phase = GamePhase.PLACING
        self.tigers_placed = 0
        self.goats_placed = 0
        self.goats_captured = 0
        self.winner: Optional[Player] = None
        self.is_game_over = False

    def clone(self) -> 'GameState':
        """Create a deep copy of the game state."""
        new_state = GameState.__new__(GameState)
        new_state.board = self.board.clone()
        new_state.current_player = self.current_player
        new_state.phase = self.phase
        new_state.tigers_placed = self.tigers_placed
        new_state.goats_placed = self.goats_placed
        new_state.goats_captured = self.goats_captured
        new_state.winner = self.winner
        new_state.is_game_over = self.is_game_over
        return new_state

    def get_legal_moves(self) -> List[Move]:
        """Get all legal moves for the current player."""
        if self.is_game_over:
            return []

        moves = []

        if self.phase == GamePhase.PLACING:
            if self.current_player == Player.TIGER and self.tigers_placed < 3:
                # Tiger can place if hasn't placed all 3 yet
                for pos in range(Board.TOTAL_POSITIONS):
                    if self.board.is_empty(pos):
                        moves.append(Move.placement(pos))

            elif self.current_player == Player.GOAT and self.goats_placed < Board.TOTAL_GOATS:
                # Goat can place if hasn't placed all 15 yet
                for pos in range(Board.TOTAL_POSITIONS):
                    if self.board.is_empty(pos):
                        moves.append(Move.placement(pos))

            elif self.current_player == Player.TIGER and self.tigers_placed >= 3:
                # Tiger has placed all 3, can now move existing tigers
                moves.extend(self._get_tiger_movement_moves())

        else:
            # Movement phase
            if self.current_player == Player.TIGER:
                moves.extend(self._get_tiger_movement_moves())
            else:
                moves.extend(self._get_goat_movement_moves())

        return moves

    def _get_tiger_movement_moves(self) -> List[Move]:
        """Get all legal movement moves for tigers."""
        moves = []
        tiger_positions = self.board.get_positions_with_piece(PieceType.TIGER)

        for from_pos in tiger_positions:
            # Regular moves to adjacent empty positions
            for to_pos in self.board.get_adjacent_positions(from_pos):
                if self.board.is_empty(to_pos):
                    moves.append(Move.regular(from_pos, to_pos))

            # Capture moves (only if all 3 tigers are placed)
            if self.tigers_placed >= 3:
                for adjacent in self.board.get_adjacent_positions(from_pos):
                    if self.board.get_piece_at(adjacent) == PieceType.GOAT:
                        # Check if we can jump over the goat
                        for landing in self.board.get_adjacent_positions(adjacent):
                            if self.board.is_empty(landing) and landing != from_pos:
                                # Verify this is a valid jump
                                middle = self.board.get_middle_position(from_pos, landing)
                                if middle is not None and middle == adjacent:
                                    moves.append(Move.capture(from_pos, landing))

        return moves

    def _get_goat_movement_moves(self) -> List[Move]:
        """Get all legal movement moves for goats."""
        moves = []
        goat_positions = self.board.get_positions_with_piece(PieceType.GOAT)

        for from_pos in goat_positions:
            # Regular moves to adjacent empty positions only
            for to_pos in self.board.get_adjacent_positions(from_pos):
                if self.board.is_empty(to_pos):
                    moves.append(Move.regular(from_pos, to_pos))

        return moves

    def is_legal_move(self, move: Move) -> bool:
        """Check if a move is legal."""
        return move in self.get_legal_moves()

    def apply_move(self, move: Move) -> bool:
        """
        Apply a move to the game state.

        Returns:
            True if move was applied successfully, False otherwise.
        """
        if not self.is_legal_move(move):
            return False

        if move.is_placement:
            if self.current_player == Player.TIGER:
                self.board.set_piece_at(move.to_pos, PieceType.TIGER)
                self.tigers_placed += 1
            else:
                self.board.set_piece_at(move.to_pos, PieceType.GOAT)
                self.goats_placed += 1

            # Check if all pieces are placed
            if self.tigers_placed >= 3 and self.goats_placed >= Board.TOTAL_GOATS:
                self.phase = GamePhase.MOVING

        elif move.is_capture:
            # Tiger captures goat
            middle = self.board.get_middle_position(move.from_pos, move.to_pos)
            if middle is not None and self.board.get_piece_at(middle) == PieceType.GOAT:
                self.board.set_piece_at(middle, PieceType.NONE)
                self.goats_captured += 1
            self.board.set_piece_at(move.to_pos, self.board.get_piece_at(move.from_pos))
            self.board.set_piece_at(move.from_pos, PieceType.NONE)

        else:
            # Regular move
            self.board.set_piece_at(move.to_pos, self.board.get_piece_at(move.from_pos))
            self.board.set_piece_at(move.from_pos, PieceType.NONE)

        # Check win conditions BEFORE switching players
        self._check_win_conditions()

        # Switch player
        self.current_player = Player.GOAT if self.current_player == Player.TIGER else Player.TIGER

        # If the next player has no legal moves, handle it
        if not self.is_game_over and len(self.get_legal_moves()) == 0:
            self._handle_no_legal_moves()

        return True

    def _check_win_conditions(self) -> None:
        """Check if the game has been won."""
        # Tiger wins if they captured enough goats
        if self.goats_captured >= Board.GOATS_TO_WIN:
            self.winner = Player.TIGER
            self.is_game_over = True
            return

        # Check if tigers are completely blocked (Goat wins)
        if self.phase == GamePhase.MOVING and self.current_player == Player.GOAT:
            # Check if any tiger has a legal move
            tiger_has_moves = False
            tiger_positions = self.board.get_positions_with_piece(PieceType.TIGER)

            for from_pos in tiger_positions:
                # Check for regular moves
                for to_pos in self.board.get_adjacent_positions(from_pos):
                    if self.board.is_empty(to_pos):
                        tiger_has_moves = True
                        break

                if not tiger_has_moves:
                    # Check for capture moves
                    for adjacent in self.board.get_adjacent_positions(from_pos):
                        if self.board.get_piece_at(adjacent) == PieceType.GOAT:
                            for landing in self.board.get_adjacent_positions(adjacent):
                                if self.board.is_empty(landing) and landing != from_pos:
                                    middle = self.board.get_middle_position(from_pos, landing)
                                    if middle is not None and middle == adjacent:
                                        tiger_has_moves = True
                                        break
                            if tiger_has_moves:
                                break

                if tiger_has_moves:
                    break

            if not tiger_has_moves:
                self.winner = Player.GOAT
                self.is_game_over = True

    def _handle_no_legal_moves(self) -> None:
        """Handle the case when a player has no legal moves."""
        if self.phase == GamePhase.MOVING and self.current_player == Player.TIGER:
            # Tiger has no moves in moving phase = Goat wins
            self.winner = Player.GOAT
            self.is_game_over = True
        elif self.phase == GamePhase.PLACING and self.current_player == Player.TIGER:
            # Tiger has no moves during placement phase = skip their turn
            self.current_player = Player.GOAT

    def get_state_tensor(self) -> np.ndarray:
        """
        Convert game state to tensor for neural network input.

        Returns:
            numpy array of shape (7, 23):
            - Channel 0: Tiger positions
            - Channel 1: Goat positions
            - Channel 2: Empty positions
            - Channel 3: Current player (1s if Tiger, 0s if Goat)
            - Channel 4: Game phase (1s if placing, 0s if moving)
            - Channel 5: Tigers placed / 3 (normalized)
            - Channel 6: Goats captured / 5 (normalized)
        """
        tensor = np.zeros((7, Board.TOTAL_POSITIONS), dtype=np.float32)

        # Channel 0: Tiger positions
        tensor[0] = (self.board.positions == PieceType.TIGER.value).astype(np.float32)

        # Channel 1: Goat positions
        tensor[1] = (self.board.positions == PieceType.GOAT.value).astype(np.float32)

        # Channel 2: Empty positions
        tensor[2] = (self.board.positions == PieceType.NONE.value).astype(np.float32)

        # Channel 3: Current player
        tensor[3] = 1.0 if self.current_player == Player.TIGER else 0.0

        # Channel 4: Game phase
        tensor[4] = 1.0 if self.phase == GamePhase.PLACING else 0.0

        # Channel 5: Tigers placed (normalized)
        tensor[5] = self.tigers_placed / 3.0

        # Channel 6: Goats captured (normalized)
        tensor[6] = self.goats_captured / 5.0

        return tensor

    def get_valid_action_mask(self) -> np.ndarray:
        """
        Get mask of valid actions.

        Returns:
            Boolean array of shape (NUM_ACTIONS,) where True means valid action.
        """
        mask = np.zeros(NUM_ACTIONS, dtype=bool)
        for move in self.get_legal_moves():
            mask[move.to_action_index()] = True
        return mask

    def get_reward(self, player: Player) -> float:
        """
        Get reward for a player.

        Returns:
            1.0 if player won, -1.0 if player lost, 0.0 if game not over.
        """
        if not self.is_game_over:
            return 0.0
        if self.winner == player:
            return 1.0
        return -1.0

    def __repr__(self) -> str:
        return (
            f"GameState(phase={self.phase.name}, player={self.current_player.name}, "
            f"tigers={self.tigers_placed}, goats={self.goats_placed}/{Board.TOTAL_GOATS}, "
            f"captured={self.goats_captured}, game_over={self.is_game_over})"
        )
