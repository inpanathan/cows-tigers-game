"""Board representation for Aadu Puli Attam."""

from enum import IntEnum
from typing import List, Optional, Set, Tuple
import numpy as np


class PieceType(IntEnum):
    """Type of piece on the board."""
    NONE = 0
    TIGER = 1
    GOAT = 2


class Board:
    """
    Traditional Aadu Puli Attam board.

    23 positions arranged in a pyramid shape:
    - 4 horizontal lines
    - 6 slanted straight lines
    """

    TOTAL_POSITIONS = 23
    TOTAL_TIGERS = 3
    TOTAL_GOATS = 15
    GOATS_TO_WIN = 5

    # Adjacency list for each position
    # Horizontal: 1-2-3-4-5-6, 7-8-9-10-11-12, 13-14-15-16-17-18, 19-20-21-22
    # Slanted: 1-7-13, 0-2-8-14-19, 0-3-9-15-20, 0-4-10-16-21, 0-5-11-17-22, 6-12-18
    ADJACENCY: dict[int, List[int]] = {
        # Position 0 (apex) - connects to 4 slanted lines
        0: [2, 3, 4, 5],

        # Row 1 (positions 1-6)
        1: [2, 7],                    # Horizontal to 2, slanted to 7
        2: [0, 1, 3, 8],              # Apex, horizontal both sides, slanted to 8
        3: [0, 2, 4, 9],              # Apex, horizontal both sides, slanted to 9
        4: [0, 3, 5, 10],             # Apex, horizontal both sides, slanted to 10
        5: [0, 4, 6, 11],             # Apex, horizontal both sides, slanted to 11
        6: [5, 12],                   # Horizontal to 5, slanted to 12

        # Row 2 (positions 7-12)
        7: [1, 8, 13],                # Slanted from 1, horizontal to 8, slanted to 13
        8: [2, 7, 9, 14],             # Slanted from 2, horizontal both sides, slanted to 14
        9: [3, 8, 10, 15],            # Slanted from 3, horizontal both sides, slanted to 15
        10: [4, 9, 11, 16],           # Slanted from 4, horizontal both sides, slanted to 16
        11: [5, 10, 12, 17],          # Slanted from 5, horizontal both sides, slanted to 17
        12: [6, 11, 18],              # Slanted from 6, horizontal to 11, slanted to 18

        # Row 3 (positions 13-18)
        13: [7, 14],                  # Slanted from 7, horizontal to 14
        14: [8, 13, 15, 19],          # Slanted from 8, horizontal both sides, slanted to 19
        15: [9, 14, 16, 20],          # Slanted from 9, horizontal both sides, slanted to 20
        16: [10, 15, 17, 21],         # Slanted from 10, horizontal both sides, slanted to 21
        17: [11, 16, 18, 22],         # Slanted from 11, horizontal both sides, slanted to 22
        18: [12, 17],                 # Slanted from 12, horizontal to 17

        # Row 4 (positions 19-22)
        19: [14, 20],                 # Slanted from 14, horizontal to 20
        20: [15, 19, 21],             # Slanted from 15, horizontal both sides
        21: [16, 20, 22],             # Slanted from 16, horizontal both sides
        22: [17, 21],                 # Slanted from 17, horizontal to 21
    }

    # Valid jump paths for captures: (from, to) -> middle position
    VALID_JUMPS: dict[Tuple[int, int], int] = {
        # Horizontal line 1: 1-2-3-4-5-6
        (1, 3): 2, (3, 1): 2,
        (2, 4): 3, (4, 2): 3,
        (3, 5): 4, (5, 3): 4,
        (4, 6): 5, (6, 4): 5,

        # Horizontal line 2: 7-8-9-10-11-12
        (7, 9): 8, (9, 7): 8,
        (8, 10): 9, (10, 8): 9,
        (9, 11): 10, (11, 9): 10,
        (10, 12): 11, (12, 10): 11,

        # Horizontal line 3: 13-14-15-16-17-18
        (13, 15): 14, (15, 13): 14,
        (14, 16): 15, (16, 14): 15,
        (15, 17): 16, (17, 15): 16,
        (16, 18): 17, (18, 16): 17,

        # Horizontal line 4: 19-20-21-22
        (19, 21): 20, (21, 19): 20,
        (20, 22): 21, (22, 20): 21,

        # Slanted line 1: 1-7-13
        (1, 13): 7, (13, 1): 7,

        # Slanted line 2: 0-2-8-14-19
        (0, 8): 2, (8, 0): 2,
        (2, 14): 8, (14, 2): 8,
        (8, 19): 14, (19, 8): 14,

        # Slanted line 3: 0-3-9-15-20
        (0, 9): 3, (9, 0): 3,
        (3, 15): 9, (15, 3): 9,
        (9, 20): 15, (20, 9): 15,

        # Slanted line 4: 0-4-10-16-21
        (0, 10): 4, (10, 0): 4,
        (4, 16): 10, (16, 4): 10,
        (10, 21): 16, (21, 10): 16,

        # Slanted line 5: 0-5-11-17-22
        (0, 11): 5, (11, 0): 5,
        (5, 17): 11, (17, 5): 11,
        (11, 22): 17, (22, 11): 17,

        # Slanted line 6: 6-12-18
        (6, 18): 12, (18, 6): 12,
    }

    def __init__(self, positions: Optional[np.ndarray] = None):
        """
        Initialize the board.

        Args:
            positions: Optional initial positions array. If None, creates empty board.
        """
        if positions is not None:
            self.positions = positions.copy()
        else:
            self.positions = np.zeros(self.TOTAL_POSITIONS, dtype=np.int8)

    def get_piece_at(self, pos: int) -> PieceType:
        """Get the piece at a position."""
        if 0 <= pos < self.TOTAL_POSITIONS:
            return PieceType(self.positions[pos])
        return PieceType.NONE

    def set_piece_at(self, pos: int, piece: PieceType) -> None:
        """Set a piece at a position."""
        if 0 <= pos < self.TOTAL_POSITIONS:
            self.positions[pos] = piece.value

    def is_empty(self, pos: int) -> bool:
        """Check if a position is empty."""
        return self.get_piece_at(pos) == PieceType.NONE

    def get_adjacent_positions(self, pos: int) -> List[int]:
        """Get all positions adjacent to the given position."""
        return self.ADJACENCY.get(pos, [])

    def are_adjacent(self, from_pos: int, to_pos: int) -> bool:
        """Check if two positions are adjacent."""
        return to_pos in self.get_adjacent_positions(from_pos)

    def get_middle_position(self, from_pos: int, to_pos: int) -> Optional[int]:
        """Get the middle position for a jump, if valid."""
        return self.VALID_JUMPS.get((from_pos, to_pos))

    def count_pieces(self, piece_type: PieceType) -> int:
        """Count pieces of a given type on the board."""
        return int(np.sum(self.positions == piece_type.value))

    def get_positions_with_piece(self, piece_type: PieceType) -> List[int]:
        """Get all positions containing a specific piece type."""
        return list(np.where(self.positions == piece_type.value)[0])

    def clone(self) -> 'Board':
        """Create a copy of the board."""
        return Board(self.positions)

    def to_array(self) -> np.ndarray:
        """Get the positions array."""
        return self.positions.copy()

    def __repr__(self) -> str:
        """String representation showing piece positions."""
        pieces = {
            PieceType.NONE: '.',
            PieceType.TIGER: 'T',
            PieceType.GOAT: 'G'
        }
        rows = [
            [0],
            [1, 2, 3, 4, 5, 6],
            [7, 8, 9, 10, 11, 12],
            [13, 14, 15, 16, 17, 18],
            [19, 20, 21, 22]
        ]
        lines = []
        for row in rows:
            line = ' '.join(pieces[self.get_piece_at(p)] for p in row)
            lines.append(line.center(20))
        return '\n'.join(lines)
