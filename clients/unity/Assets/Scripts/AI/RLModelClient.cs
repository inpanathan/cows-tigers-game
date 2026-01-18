using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using UnityEngine;

namespace AaduPuliAttam.AI
{
    /// <summary>
    /// HTTP client for communicating with the RL model server.
    /// </summary>
    public class RLModelClient : IAIPlayer
    {
        private readonly string serverUrl;
        private readonly HttpClient httpClient;
        private bool isReady = false;
        private const int TimeoutSeconds = 30;

        public RLModelClient(string url)
        {
            serverUrl = url.TrimEnd('/');
            httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(TimeoutSeconds)
            };

            // Check server availability
            CheckServerHealth();
        }

        public Move GetBestMove(GameState state)
        {
            try
            {
                var request = CreateRequest(state);
                var json = JsonUtility.ToJson(request);

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = httpClient.PostAsync($"{serverUrl}/predict", content).Result;

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = response.Content.ReadAsStringAsync().Result;
                    var moveResponse = JsonUtility.FromJson<MoveResponse>(responseJson);
                    return ParseMove(moveResponse);
                }
                else
                {
                    Debug.LogError($"RL server returned error: {response.StatusCode}");
                    return GetFallbackMove(state);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Error calling RL server: {ex.Message}");
                return GetFallbackMove(state);
            }
        }

        public bool IsReady => isReady;

        public string Name => "RL Model (HTTP)";

        public void Initialize()
        {
            CheckServerHealth();
        }

        public void Shutdown()
        {
            httpClient?.Dispose();
        }

        private void CheckServerHealth()
        {
            try
            {
                var response = httpClient.GetAsync($"{serverUrl}/health").Result;
                if (response.IsSuccessStatusCode)
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    var health = JsonUtility.FromJson<HealthResponse>(json);
                    isReady = health.model_loaded;

                    if (isReady)
                    {
                        Debug.Log($"RL server connected: {serverUrl}");
                    }
                    else
                    {
                        Debug.LogWarning("RL server is running but model not loaded");
                    }
                }
                else
                {
                    isReady = false;
                    Debug.LogWarning($"RL server health check failed: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                isReady = false;
                Debug.LogWarning($"Cannot connect to RL server at {serverUrl}: {ex.Message}");
            }
        }

        private GameStateRequest CreateRequest(GameState state)
        {
            var board = new int[Board.TotalPositions];
            for (int i = 0; i < Board.TotalPositions; i++)
            {
                var pos = new BoardPosition(i);
                var piece = state.Board.GetPieceAt(pos);
                board[i] = piece switch
                {
                    PieceType.Tiger => 1,
                    PieceType.Goat => 2,
                    _ => 0
                };
            }

            return new GameStateRequest
            {
                board = board,
                current_player = state.CurrentPlayer == Player.Tiger ? "tiger" : "goat",
                phase = state.Phase == GamePhase.PlacingGoats ? "placing" : "moving",
                tigers_placed = state.TigersPlaced,
                goats_placed = state.GoatsPlaced,
                goats_captured = state.GoatsCaptured
            };
        }

        private Move ParseMove(MoveResponse response)
        {
            return response.move_type switch
            {
                "placement" => Move.Placement(new BoardPosition(response.to_pos)),
                "capture" => Move.Capture(
                    new BoardPosition(response.from_pos),
                    new BoardPosition(response.to_pos)
                ),
                _ => Move.Regular(
                    new BoardPosition(response.from_pos),
                    new BoardPosition(response.to_pos)
                )
            };
        }

        private Move GetFallbackMove(GameState state)
        {
            // Return first legal move as fallback
            var moves = state.GetLegalMoves();
            return moves.Count > 0 ? moves[0] : Move.Regular(new BoardPosition(0), new BoardPosition(0));
        }

        // JSON serialization classes
        [Serializable]
        private class GameStateRequest
        {
            public int[] board;
            public string current_player;
            public string phase;
            public int tigers_placed;
            public int goats_placed;
            public int goats_captured;
        }

        [Serializable]
        private class MoveResponse
        {
            public string move_type;
            public int from_pos;
            public int to_pos;
            public float confidence;
        }

        [Serializable]
        private class HealthResponse
        {
            public string status;
            public bool model_loaded;
            public string model_path;
        }
    }
}
