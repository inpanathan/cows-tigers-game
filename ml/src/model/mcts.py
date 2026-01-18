"""Monte Carlo Tree Search with neural network priors."""

import math
import numpy as np
from typing import Dict, List, Optional, Tuple
from dataclasses import dataclass, field

from ..game.game_state import GameState, Player
from ..game.move import Move, NUM_ACTIONS
from .network import AaduPuliNetwork


@dataclass
class MCTSNode:
    """Node in the MCTS tree."""
    state: GameState
    parent: Optional['MCTSNode'] = None
    action: Optional[Move] = None  # Action that led to this node

    # Statistics
    visit_count: int = 0
    value_sum: float = 0.0
    prior: float = 0.0

    # Children
    children: Dict[int, 'MCTSNode'] = field(default_factory=dict)
    is_expanded: bool = False

    @property
    def value(self) -> float:
        """Average value of this node."""
        if self.visit_count == 0:
            return 0.0
        return self.value_sum / self.visit_count

    def ucb_score(self, c_puct: float = 1.5) -> float:
        """
        Calculate UCB score for node selection.

        UCB = Q + c_puct * P * sqrt(N_parent) / (1 + N)

        Where:
            Q = average value
            P = prior probability
            N_parent = parent visit count
            N = this node's visit count
        """
        if self.parent is None:
            return 0.0

        exploration = c_puct * self.prior * math.sqrt(self.parent.visit_count) / (1 + self.visit_count)
        return self.value + exploration


class MCTS:
    """
    Monte Carlo Tree Search with neural network priors.

    Uses the AlphaZero approach:
    1. Selection: Follow UCB until reaching unexpanded node
    2. Expansion: Use neural network to get priors and value
    3. Backup: Propagate value back up the tree
    """

    def __init__(
        self,
        network: AaduPuliNetwork,
        num_simulations: int = 800,
        c_puct: float = 1.5,
        temperature: float = 1.0,
        add_dirichlet_noise: bool = True,
        dirichlet_alpha: float = 0.3,
        dirichlet_epsilon: float = 0.25
    ):
        """
        Initialize MCTS.

        Args:
            network: Neural network for policy and value prediction
            num_simulations: Number of MCTS simulations per move
            c_puct: Exploration constant for UCB
            temperature: Temperature for action selection (higher = more random)
            add_dirichlet_noise: Whether to add noise at root for exploration
            dirichlet_alpha: Alpha parameter for Dirichlet noise
            dirichlet_epsilon: Weight of Dirichlet noise
        """
        self.network = network
        self.num_simulations = num_simulations
        self.c_puct = c_puct
        self.temperature = temperature
        self.add_dirichlet_noise = add_dirichlet_noise
        self.dirichlet_alpha = dirichlet_alpha
        self.dirichlet_epsilon = dirichlet_epsilon

    def search(self, state: GameState) -> Tuple[Move, np.ndarray]:
        """
        Run MCTS search from the given state.

        Args:
            state: Current game state

        Returns:
            best_move: Selected move
            action_probs: Action probabilities from MCTS visit counts
        """
        root = MCTSNode(state=state.clone())

        # Expand root
        self._expand_node(root)

        # Add Dirichlet noise to root priors for exploration
        if self.add_dirichlet_noise and root.children:
            self._add_dirichlet_noise(root)

        # Run simulations
        for _ in range(self.num_simulations):
            node = root
            search_path = [node]

            # Selection: traverse tree until we reach an unexpanded node
            while node.is_expanded and node.children:
                node = self._select_child(node)
                search_path.append(node)

            # Check if game is over
            if node.state.is_game_over:
                value = node.state.get_reward(root.state.current_player)
            else:
                # Expansion
                value = self._expand_node(node)

                # Value is from perspective of node's player, need to flip for root's player
                if node.state.current_player != root.state.current_player:
                    value = -value

            # Backup
            self._backup(search_path, value, root.state.current_player)

        # Get action probabilities from visit counts
        action_probs = self._get_action_probs(root)

        # Select best action
        best_move = self._select_action(root, action_probs)

        return best_move, action_probs

    def _expand_node(self, node: MCTSNode) -> float:
        """
        Expand a node using the neural network.

        Returns:
            Value estimate for this node's state
        """
        state = node.state
        legal_moves = state.get_legal_moves()

        if not legal_moves or state.is_game_over:
            node.is_expanded = True
            return state.get_reward(state.current_player)

        # Get neural network predictions
        state_tensor = state.get_state_tensor()
        valid_mask = state.get_valid_action_mask()
        policy, value = self.network.predict(state_tensor, valid_mask)

        # Create children for each legal move
        for move in legal_moves:
            action_idx = move.to_action_index()
            child_state = state.clone()
            child_state.apply_move(move)

            child = MCTSNode(
                state=child_state,
                parent=node,
                action=move,
                prior=policy[action_idx]
            )
            node.children[action_idx] = child

        node.is_expanded = True
        return value

    def _select_child(self, node: MCTSNode) -> MCTSNode:
        """Select child with highest UCB score."""
        best_score = float('-inf')
        best_child = None

        for child in node.children.values():
            # Flip value since we're selecting for the opponent
            score = -child.value + self.c_puct * child.prior * math.sqrt(node.visit_count) / (1 + child.visit_count)

            if score > best_score:
                best_score = score
                best_child = child

        return best_child

    def _backup(
        self,
        search_path: List[MCTSNode],
        value: float,
        root_player: Player
    ) -> None:
        """Propagate value back up the search path."""
        for node in reversed(search_path):
            node.visit_count += 1
            # Value is from root player's perspective
            # Flip value for opponent's nodes
            if node.state.current_player == root_player:
                node.value_sum += value
            else:
                node.value_sum -= value

    def _add_dirichlet_noise(self, node: MCTSNode) -> None:
        """Add Dirichlet noise to root node priors for exploration."""
        actions = list(node.children.keys())
        noise = np.random.dirichlet([self.dirichlet_alpha] * len(actions))

        for i, action_idx in enumerate(actions):
            child = node.children[action_idx]
            child.prior = (
                (1 - self.dirichlet_epsilon) * child.prior +
                self.dirichlet_epsilon * noise[i]
            )

    def _get_action_probs(self, root: MCTSNode) -> np.ndarray:
        """Get action probabilities from visit counts."""
        action_probs = np.zeros(NUM_ACTIONS, dtype=np.float32)

        if not root.children:
            return action_probs

        # Get visit counts
        for action_idx, child in root.children.items():
            action_probs[action_idx] = child.visit_count

        # Apply temperature
        if self.temperature == 0:
            # Deterministic: pick best action
            best_action = max(root.children.keys(), key=lambda a: root.children[a].visit_count)
            action_probs = np.zeros(NUM_ACTIONS, dtype=np.float32)
            action_probs[best_action] = 1.0
        else:
            # Apply temperature and normalize
            action_probs = action_probs ** (1 / self.temperature)
            action_probs = action_probs / action_probs.sum()

        return action_probs

    def _select_action(
        self,
        root: MCTSNode,
        action_probs: np.ndarray
    ) -> Move:
        """Select action based on action probabilities."""
        if self.temperature == 0:
            # Deterministic selection
            action_idx = np.argmax(action_probs)
        else:
            # Sample from distribution
            action_idx = np.random.choice(len(action_probs), p=action_probs)

        # Get the corresponding move
        if action_idx in root.children:
            return root.children[action_idx].action

        # Fallback: find move with this action index
        for move in root.state.get_legal_moves():
            if move.to_action_index() == action_idx:
                return move

        # Should not reach here
        raise ValueError(f"Could not find move for action index {action_idx}")

    def get_best_move(self, state: GameState) -> Move:
        """
        Get the best move for the current state.

        Convenience method that runs MCTS and returns just the move.
        """
        move, _ = self.search(state)
        return move
