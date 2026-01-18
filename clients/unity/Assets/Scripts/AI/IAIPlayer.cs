namespace AaduPuliAttam.AI
{
    /// <summary>
    /// Interface for AI player implementations.
    /// Allows switching between different AI backends (Minimax, RL HTTP, ML-Agents).
    /// </summary>
    public interface IAIPlayer
    {
        /// <summary>
        /// Get the best move for the given game state.
        /// </summary>
        /// <param name="state">Current game state</param>
        /// <returns>The best move to make</returns>
        Move GetBestMove(GameState state);

        /// <summary>
        /// Whether this AI is ready to make moves.
        /// For HTTP-based AI, this checks if the server is reachable.
        /// </summary>
        bool IsReady { get; }

        /// <summary>
        /// The name of this AI implementation.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Optional initialization. Called before the first move.
        /// </summary>
        void Initialize();

        /// <summary>
        /// Optional cleanup. Called when the AI is no longer needed.
        /// </summary>
        void Shutdown();
    }
}
