"""Move representation for Aadu Puli Attam."""

from enum import Enum
from dataclasses import dataclass
from typing import Optional


class MoveType(Enum):
    """Type of move in the game."""
    PLACEMENT = 0
    REGULAR = 1
    CAPTURE = 2


@dataclass(frozen=True)
class Move:
    """
    Represents a move in the game.

    Attributes:
        from_pos: Starting position (-1 for placements)
        to_pos: Destination position
        move_type: Type of move (placement, regular, capture)
    """
    from_pos: int
    to_pos: int
    move_type: MoveType

    @classmethod
    def placement(cls, to_pos: int) -> 'Move':
        """Create a placement move."""
        return cls(from_pos=-1, to_pos=to_pos, move_type=MoveType.PLACEMENT)

    @classmethod
    def regular(cls, from_pos: int, to_pos: int) -> 'Move':
        """Create a regular move."""
        return cls(from_pos=from_pos, to_pos=to_pos, move_type=MoveType.REGULAR)

    @classmethod
    def capture(cls, from_pos: int, to_pos: int) -> 'Move':
        """Create a capture move."""
        return cls(from_pos=from_pos, to_pos=to_pos, move_type=MoveType.CAPTURE)

    @property
    def is_placement(self) -> bool:
        """Check if this is a placement move."""
        return self.move_type == MoveType.PLACEMENT

    @property
    def is_capture(self) -> bool:
        """Check if this is a capture move."""
        return self.move_type == MoveType.CAPTURE

    @property
    def is_regular(self) -> bool:
        """Check if this is a regular move."""
        return self.move_type == MoveType.REGULAR

    def to_action_index(self) -> int:
        """
        Convert move to action index for neural network.

        Action space:
        - Indices 0-22: Placement moves (place at position i)
        - Indices 23-551: Movement moves (from_pos * 23 + to_pos + 23)

        Returns:
            Action index in range [0, 552)
        """
        if self.is_placement:
            return self.to_pos
        else:
            # Movement or capture: from_pos * 23 + to_pos + 23
            return self.from_pos * 23 + self.to_pos + 23

    @classmethod
    def from_action_index(cls, action_index: int, is_capture: bool = False) -> 'Move':
        """
        Create a move from action index.

        Args:
            action_index: Action index in range [0, 552)
            is_capture: Whether this is a capture move (for movements)

        Returns:
            Move object
        """
        if action_index < 23:
            return cls.placement(action_index)
        else:
            adjusted = action_index - 23
            from_pos = adjusted // 23
            to_pos = adjusted % 23
            if is_capture:
                return cls.capture(from_pos, to_pos)
            else:
                return cls.regular(from_pos, to_pos)

    def __repr__(self) -> str:
        if self.is_placement:
            return f"Place({self.to_pos})"
        elif self.is_capture:
            return f"Capture({self.from_pos}->{self.to_pos})"
        else:
            return f"Move({self.from_pos}->{self.to_pos})"


# Total number of possible actions
NUM_ACTIONS = 23 + 23 * 23  # 552
