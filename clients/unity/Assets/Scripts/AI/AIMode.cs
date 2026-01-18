namespace AaduPuliAttam.AI
{
    /// <summary>
    /// Available AI implementation modes.
    /// </summary>
    public enum AIMode
    {
        /// <summary>
        /// Traditional minimax with alpha-beta pruning.
        /// Always available, no external dependencies.
        /// </summary>
        Minimax,

        /// <summary>
        /// Reinforcement learning model via HTTP API.
        /// Requires running Python server.
        /// </summary>
        RLHttp,

        /// <summary>
        /// Unity ML-Agents with ONNX model.
        /// Requires ML-Agents package and exported model.
        /// </summary>
        MLAgents
    }
}
