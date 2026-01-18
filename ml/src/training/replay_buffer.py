"""Replay buffer for storing self-play experience."""

import numpy as np
from collections import deque
from dataclasses import dataclass
from typing import List, Tuple, Optional
import random


@dataclass
class Experience:
    """Single training example from self-play."""
    state: np.ndarray      # State tensor (7, 23)
    policy: np.ndarray     # MCTS policy (NUM_ACTIONS,)
    value: float           # Game outcome from this player's perspective


class ReplayBuffer:
    """
    Replay buffer for storing and sampling self-play experiences.

    Uses a deque to maintain a sliding window of recent games.
    """

    def __init__(self, max_size: int = 100000):
        """
        Initialize the replay buffer.

        Args:
            max_size: Maximum number of experiences to store
        """
        self.max_size = max_size
        self.buffer: deque = deque(maxlen=max_size)

    def add(self, experience: Experience) -> None:
        """Add a single experience to the buffer."""
        self.buffer.append(experience)

    def add_game(
        self,
        states: List[np.ndarray],
        policies: List[np.ndarray],
        winner_value: float
    ) -> None:
        """
        Add all experiences from a complete game.

        Args:
            states: List of state tensors for each move
            policies: List of MCTS policies for each move
            winner_value: 1.0 if first player won, -1.0 if second player won
        """
        # Assign values from each player's perspective
        # First player moves on even indices, second player on odd indices
        for i, (state, policy) in enumerate(zip(states, policies)):
            # Value is winner_value for first player (even indices)
            # Negative winner_value for second player (odd indices)
            if i % 2 == 0:
                value = winner_value
            else:
                value = -winner_value

            self.add(Experience(state=state, policy=policy, value=value))

    def sample(
        self,
        batch_size: int
    ) -> Tuple[np.ndarray, np.ndarray, np.ndarray]:
        """
        Sample a batch of experiences.

        Args:
            batch_size: Number of experiences to sample

        Returns:
            states: Array of shape (batch_size, 7, 23)
            policies: Array of shape (batch_size, NUM_ACTIONS)
            values: Array of shape (batch_size,)
        """
        if len(self.buffer) < batch_size:
            batch_size = len(self.buffer)

        batch = random.sample(list(self.buffer), batch_size)

        states = np.stack([exp.state for exp in batch])
        policies = np.stack([exp.policy for exp in batch])
        values = np.array([exp.value for exp in batch], dtype=np.float32)

        return states, policies, values

    def __len__(self) -> int:
        """Return the number of experiences in the buffer."""
        return len(self.buffer)

    def clear(self) -> None:
        """Clear all experiences from the buffer."""
        self.buffer.clear()

    def save(self, path: str) -> None:
        """Save buffer to file."""
        data = {
            'states': np.stack([exp.state for exp in self.buffer]),
            'policies': np.stack([exp.policy for exp in self.buffer]),
            'values': np.array([exp.value for exp in self.buffer], dtype=np.float32)
        }
        np.savez_compressed(path, **data)

    def load(self, path: str) -> None:
        """Load buffer from file."""
        data = np.load(path)
        self.buffer.clear()

        for i in range(len(data['values'])):
            self.add(Experience(
                state=data['states'][i],
                policy=data['policies'][i],
                value=data['values'][i]
            ))
