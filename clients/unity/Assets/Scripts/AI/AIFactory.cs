using UnityEngine;

namespace AaduPuliAttam.AI
{
    /// <summary>
    /// Factory for creating AI player instances.
    /// </summary>
    public static class AIFactory
    {
        private static string rlServerUrl = "http://localhost:5001";
        private static string mlAgentsModelPath = "";

        /// <summary>
        /// Set the URL for the RL HTTP server.
        /// </summary>
        public static void SetRLServerUrl(string url)
        {
            rlServerUrl = url;
        }

        /// <summary>
        /// Set the path for the ML-Agents ONNX model.
        /// </summary>
        public static void SetMLAgentsModelPath(string path)
        {
            mlAgentsModelPath = path;
        }

        /// <summary>
        /// Create an AI player for the given mode and configuration.
        /// </summary>
        /// <param name="player">The player (Tiger or Goat) this AI controls</param>
        /// <param name="mode">The AI implementation mode</param>
        /// <param name="difficulty">Difficulty level (used by Minimax)</param>
        /// <returns>An IAIPlayer instance</returns>
        public static IAIPlayer CreateAI(Player player, AIMode mode, DifficultyLevel difficulty)
        {
            switch (mode)
            {
                case AIMode.Minimax:
                    return new MinimaxAIAdapter(new GameAI(player, difficulty));

                case AIMode.RLHttp:
                    var httpClient = new RLModelClient(rlServerUrl);
                    // Test connection, fallback to minimax if unavailable
                    if (!httpClient.IsReady)
                    {
                        Debug.LogWarning($"RL server not available at {rlServerUrl}, falling back to Minimax");
                        return new MinimaxAIAdapter(new GameAI(player, difficulty));
                    }
                    return httpClient;

                case AIMode.MLAgents:
                    // ML-Agents implementation (placeholder)
                    Debug.LogWarning("ML-Agents not fully implemented, falling back to Minimax");
                    return new MinimaxAIAdapter(new GameAI(player, difficulty));

                default:
                    return new MinimaxAIAdapter(new GameAI(player, difficulty));
            }
        }

        /// <summary>
        /// Try to create an RL AI, falling back to Minimax if unavailable.
        /// </summary>
        public static IAIPlayer CreateAIWithFallback(Player player, AIMode preferredMode, DifficultyLevel difficulty)
        {
            var ai = CreateAI(player, preferredMode, difficulty);

            if (!ai.IsReady)
            {
                Debug.LogWarning($"{preferredMode} AI not ready, falling back to Minimax");
                return new MinimaxAIAdapter(new GameAI(player, difficulty));
            }

            return ai;
        }
    }

    /// <summary>
    /// Adapter to make GameAI implement IAIPlayer interface.
    /// </summary>
    public class MinimaxAIAdapter : IAIPlayer
    {
        private readonly GameAI gameAI;

        public MinimaxAIAdapter(GameAI ai)
        {
            gameAI = ai;
        }

        public Move GetBestMove(GameState state)
        {
            return gameAI.GetBestMove(state);
        }

        public bool IsReady => true;

        public string Name => $"Minimax ({gameAI.GetDifficulty()})";

        public void Initialize() { }

        public void Shutdown() { }
    }
}
