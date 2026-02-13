"""Neural network for Aadu Puli Attam AlphaZero."""

import torch
import torch.nn as nn
import torch.nn.functional as F
import numpy as np
from typing import Tuple

from ..game.move import NUM_ACTIONS
from ..game.board import Board


class ResidualBlock(nn.Module):
    """Residual block with skip connection."""

    def __init__(self, channels: int):
        super().__init__()
        self.fc1 = nn.Linear(channels, channels)
        self.bn1 = nn.BatchNorm1d(channels)
        self.fc2 = nn.Linear(channels, channels)
        self.bn2 = nn.BatchNorm1d(channels)

    def forward(self, x: torch.Tensor) -> torch.Tensor:
        residual = x
        x = F.relu(self.bn1(self.fc1(x)))
        x = self.bn2(self.fc2(x))
        x = F.relu(x + residual)
        return x


class AaduPuliNetwork(nn.Module):
    """
    AlphaZero-style neural network for Aadu Puli Attam.

    Input: (batch, 7, 23) state representation
    Output:
        - policy: (batch, NUM_ACTIONS) action probabilities
        - value: (batch, 1) position evaluation in [-1, 1]
    """

    def __init__(
        self,
        input_channels: int = 7,
        hidden_size: int = 256,
        num_res_blocks: int = 4,
        num_actions: int = NUM_ACTIONS
    ):
        super().__init__()

        self.input_size = input_channels * Board.TOTAL_POSITIONS  # 7 * 23 = 161

        # Input embedding
        self.input_fc = nn.Linear(self.input_size, hidden_size)
        self.input_bn = nn.BatchNorm1d(hidden_size)

        # Residual blocks
        self.res_blocks = nn.ModuleList([
            ResidualBlock(hidden_size) for _ in range(num_res_blocks)
        ])

        # Policy head
        self.policy_fc1 = nn.Linear(hidden_size, hidden_size // 2)
        self.policy_bn = nn.BatchNorm1d(hidden_size // 2)
        self.policy_fc2 = nn.Linear(hidden_size // 2, num_actions)

        # Value head
        self.value_fc1 = nn.Linear(hidden_size, hidden_size // 4)
        self.value_bn = nn.BatchNorm1d(hidden_size // 4)
        self.value_fc2 = nn.Linear(hidden_size // 4, 1)

    def forward(
        self,
        x: torch.Tensor,
        valid_action_mask: torch.Tensor = None
    ) -> Tuple[torch.Tensor, torch.Tensor]:
        """
        Forward pass.

        Args:
            x: State tensor of shape (batch, 7, 23) or (batch, 161)
            valid_action_mask: Optional boolean mask of shape (batch, NUM_ACTIONS)

        Returns:
            policy: Log probabilities of shape (batch, NUM_ACTIONS)
            value: Value estimate of shape (batch, 1)
        """
        # Flatten input if needed
        if x.dim() == 3:
            x = x.view(x.size(0), -1)

        # Input embedding
        x = F.relu(self.input_bn(self.input_fc(x)))

        # Residual blocks
        for block in self.res_blocks:
            x = block(x)

        # Policy head
        policy = F.relu(self.policy_bn(self.policy_fc1(x)))
        policy = self.policy_fc2(policy)

        # Mask invalid actions before softmax
        if valid_action_mask is not None:
            # Set invalid actions to very negative value
            policy = policy.masked_fill(~valid_action_mask, float('-inf'))

        policy = F.log_softmax(policy, dim=1)

        # Value head
        value = F.relu(self.value_bn(self.value_fc1(x)))
        value = torch.tanh(self.value_fc2(value))

        return policy, value

    def predict(
        self,
        state_tensor: np.ndarray,
        valid_action_mask: np.ndarray = None
    ) -> Tuple[np.ndarray, float]:
        """
        Predict policy and value for a single state.

        Args:
            state_tensor: State array of shape (7, 23)
            valid_action_mask: Optional boolean mask of shape (NUM_ACTIONS,)

        Returns:
            policy: Action probabilities of shape (NUM_ACTIONS,)
            value: Value estimate as float
        """
        self.eval()
        with torch.no_grad():
            # Get model device
            device = next(self.parameters()).device
            x = torch.from_numpy(state_tensor).float().unsqueeze(0).to(device)

            mask = None
            if valid_action_mask is not None:
                mask = torch.from_numpy(valid_action_mask).bool().unsqueeze(0).to(device)

            log_policy, value = self.forward(x, mask)

            # Convert log probs to probs (move to CPU for numpy conversion)
            policy = torch.exp(log_policy).squeeze(0).cpu().numpy()
            value = value.squeeze().item()

        return policy, value

    def save(self, path: str) -> None:
        """Save model weights to file."""
        torch.save({
            'state_dict': self.state_dict(),
            'config': {
                'hidden_size': self.input_fc.out_features,
                'num_res_blocks': len(self.res_blocks),
            }
        }, path)

    @classmethod
    def load(cls, path: str, device: str = 'cpu') -> 'AaduPuliNetwork':
        """Load model from file."""
        checkpoint = torch.load(path, map_location=device)
        config = checkpoint.get('config', {'hidden_size': 256, 'num_res_blocks': 4})

        model = cls(
            hidden_size=config['hidden_size'],
            num_res_blocks=config['num_res_blocks']
        )
        model.load_state_dict(checkpoint['state_dict'])
        model.to(device)
        return model


def create_model(
    hidden_size: int = 256,
    num_res_blocks: int = 4,
    device: str = 'cpu'
) -> AaduPuliNetwork:
    """
    Create a new model with the specified configuration.

    Args:
        hidden_size: Size of hidden layers
        num_res_blocks: Number of residual blocks
        device: Device to place model on

    Returns:
        Initialized AaduPuliNetwork model
    """
    model = AaduPuliNetwork(
        hidden_size=hidden_size,
        num_res_blocks=num_res_blocks
    )
    model.to(device)
    return model
