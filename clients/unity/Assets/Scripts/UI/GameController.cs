using UnityEngine;
using AaduPuliAttam.AI;
using System.Collections;

namespace AaduPuliAttam.UI
{
    /// <summary>
    /// Main game controller - manages game flow and input
    /// </summary>
    public class GameController : MonoBehaviour
    {
        [SerializeField] private BoardRenderer boardRenderer;
        [SerializeField] private UIManager uiManager;
        [SerializeField] private RoleSelectionUI roleSelectionUI;
        [SerializeField] private DifficultySelectionUI difficultySelectionUI;

        [Header("AI Configuration")]
        [SerializeField] private AIMode aiMode = AIMode.Minimax;
        [SerializeField] private string rlServerUrl = "http://localhost:5001";

        private GameState gameState;
        private IAIPlayer tigerAI;
        private IAIPlayer goatAI;
        private BoardPosition? selectedPosition;
        private bool waitingForAI = false;
        private Player humanPlayer = Player.Tiger; // Default to tiger (human places first)
        private DifficultyLevel selectedDifficulty = DifficultyLevel.Medium; // Default difficulty
        private bool gameInitialized = false;

        /// <summary>
        /// Current AI mode being used.
        /// </summary>
        public AIMode CurrentAIMode => aiMode;

        /// <summary>
        /// Set the AI mode for the game.
        /// Must be called before InitializeGame().
        /// </summary>
        public void SetAIMode(AIMode mode)
        {
            aiMode = mode;
            Debug.Log($"AI mode set to: {mode}");
        }

        /// <summary>
        /// Set the RL server URL for HTTP-based AI.
        /// </summary>
        public void SetRLServerUrl(string url)
        {
            rlServerUrl = url;
            AIFactory.SetRLServerUrl(url);
        }

        private void Start()
        {
            // Configure AI factory with server URL
            AIFactory.SetRLServerUrl(rlServerUrl);

            ShowRoleSelection();
        }

        private void ShowRoleSelection()
        {
            if (roleSelectionUI != null)
            {
                roleSelectionUI.ShowSelection(OnRoleSelected);
            }
            else
            {
                // No role selection UI, start with default (human plays Tiger and places first)
                OnRoleSelected(Player.Tiger);
            }
        }

        private void OnRoleSelected(Player selectedRole)
        {
            humanPlayer = selectedRole;
            ShowDifficultySelection();
        }

        private void ShowDifficultySelection()
        {
            Debug.Log("GameController.ShowDifficultySelection called");
            if (difficultySelectionUI != null)
            {
                Debug.Log("DifficultySelectionUI found, showing selection...");
                difficultySelectionUI.ShowSelection(OnDifficultySelected);
            }
            else
            {
                Debug.LogError("GameController: difficultySelectionUI is NULL! Using default Medium difficulty");
                // No difficulty selection UI, use default (Medium)
                OnDifficultySelected(DifficultyLevel.Medium);
            }
        }

        private void OnDifficultySelected(DifficultyLevel difficulty)
        {
            selectedDifficulty = difficulty;
            Debug.Log($"GameController.OnDifficultySelected: {difficulty}");
            InitializeGame();
        }

        public void InitializeGame()
        {
            gameState = new GameState();

            // Set starting player based on user choice - user ALWAYS goes first
            gameState.CurrentPlayer = humanPlayer;

            // Create AI using factory with fallback support
            tigerAI = AIFactory.CreateAIWithFallback(Player.Tiger, aiMode, selectedDifficulty);
            goatAI = AIFactory.CreateAIWithFallback(Player.Goat, aiMode, selectedDifficulty);

            // Initialize AI instances
            tigerAI.Initialize();
            goatAI.Initialize();

            selectedPosition = null;
            waitingForAI = false;
            gameInitialized = true;

            Debug.Log($"Game initialized. Human plays: {humanPlayer}, Difficulty: {selectedDifficulty}, " +
                      $"AI Mode: {aiMode}, Tiger AI: {tigerAI.Name}, Goat AI: {goatAI.Name}");

            if (boardRenderer != null)
            {
                boardRenderer.RenderGameState(gameState);
            }

            if (uiManager != null)
            {
                uiManager.UpdateGameInfo(gameState, selectedDifficulty);
            }

            // Human always goes first, so don't check AI turn at start
            // AI will go after human's first move
        }

        private void Update()
        {
            if (gameState == null || waitingForAI || gameState.IsGameOver)
                return;

            HandleInput();
        }

        private void HandleInput()
        {
            if (Input.GetMouseButtonDown(0))
            {
                var worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                var clickedPos = BoardVisualizer.GetClosestPosition(new Vector3(worldPos.x, worldPos.y, 0));

                if (clickedPos.HasValue)
                {
                    HandlePositionClick(clickedPos.Value);
                }
            }
        }

        private void HandlePositionClick(BoardPosition pos)
        {
            // Check if human is playing this turn
            bool isHumanTurn = (gameState.CurrentPlayer == humanPlayer);

            if (!isHumanTurn)
                return;

            // Handle placement phase
            if (gameState.Phase == GamePhase.PlacingGoats)
            {
                // Check if this player still needs to place pieces
                if ((gameState.CurrentPlayer == Player.Tiger && gameState.TigersPlaced < 3) ||
                    (gameState.CurrentPlayer == Player.Goat && gameState.GoatsPlaced < Board.TotalGoats))
                {
                    // Placement - click to place piece
                    var move = Move.Placement(pos);
                    if (gameState.IsLegalMove(move))
                    {
                        ApplyMove(move);
                        return;
                    }
                }

                // If player has placed all their pieces, they can move existing pieces
                // (Tiger can move after placing 3 tigers)
                if (gameState.CurrentPlayer == Player.Tiger && gameState.TigersPlaced >= 3)
                {
                    // Handle movement (same as Moving phase logic below)
                    if (selectedPosition == null)
                    {
                        if (gameState.Board.GetPieceAt(pos) == PieceType.Tiger)
                        {
                            selectedPosition = pos;
                            if (boardRenderer != null)
                            {
                                boardRenderer.HighlightPosition(pos, true);
                            }
                        }
                    }
                    else
                    {
                        var regularMove = Move.Regular(selectedPosition.Value, pos);
                        var captureMove = Move.Capture(selectedPosition.Value, pos);

                        Debug.Log($"Trying to move from {selectedPosition.Value.Index} to {pos.Index}");
                        Debug.Log($"TigersPlaced: {gameState.TigersPlaced}, Can capture: {gameState.TigersPlaced >= 3}");

                        if (gameState.IsLegalMove(captureMove))
                        {
                            Debug.Log($"CAPTURE MOVE! From {selectedPosition.Value.Index} to {pos.Index}");
                            ApplyMove(captureMove);
                            ClearSelection();
                        }
                        else if (gameState.IsLegalMove(regularMove))
                        {
                            Debug.Log($"Regular move from {selectedPosition.Value.Index} to {pos.Index}");
                            ApplyMove(regularMove);
                            ClearSelection();
                        }
                        else
                        {
                            Debug.Log($"Invalid move from {selectedPosition.Value.Index} to {pos.Index}");
                            ClearSelection();
                        }
                    }
                }
            }
            else
            {
                // Movement phase
                if (selectedPosition == null)
                {
                    // Select piece
                    var pieceType = gameState.CurrentPlayer == Player.Tiger ? PieceType.Tiger : PieceType.Goat;
                    if (gameState.Board.GetPieceAt(pos) == pieceType)
                    {
                        selectedPosition = pos;
                        if (boardRenderer != null)
                        {
                            boardRenderer.HighlightPosition(pos, true);
                        }
                    }
                }
                else
                {
                    // Try to move selected piece
                    var regularMove = Move.Regular(selectedPosition.Value, pos);
                    var captureMove = Move.Capture(selectedPosition.Value, pos);

                    if (gameState.IsLegalMove(captureMove))
                    {
                        ApplyMove(captureMove);
                        ClearSelection();
                    }
                    else if (gameState.IsLegalMove(regularMove))
                    {
                        ApplyMove(regularMove);
                        ClearSelection();
                    }
                    else
                    {
                        // Invalid move, clear selection
                        ClearSelection();
                    }
                }
            }
        }

        private void ClearSelection()
        {
            if (selectedPosition.HasValue && boardRenderer != null)
            {
                boardRenderer.HighlightPosition(selectedPosition.Value, false);
            }
            selectedPosition = null;
        }

        private void ApplyMove(Move move)
        {
            if (gameState.ApplyMove(move))
            {
                UpdateVisualization();

                if (gameState.IsGameOver)
                {
                    HandleGameOver();
                }
                else
                {
                    CheckAITurn();
                }
            }
        }

        private void CheckAITurn()
        {
            if (!gameInitialized || waitingForAI || gameState.IsGameOver)
                return;

            // Check if it's AI's turn (AI plays the role human didn't choose)
            bool isAITurn = (gameState.CurrentPlayer != humanPlayer);

            if (isAITurn)
            {
                StartCoroutine(ExecuteAIMove());
            }
        }

        private IEnumerator ExecuteAIMove()
        {
            waitingForAI = true;

            // Small delay so player can see the board state
            yield return new WaitForSeconds(0.5f);

            var ai = gameState.CurrentPlayer == Player.Tiger ? tigerAI : goatAI;

            // Check if AI is ready
            if (!ai.IsReady)
            {
                Debug.LogWarning($"AI not ready, skipping turn");
                waitingForAI = false;
                yield break;
            }

            var move = ai.GetBestMove(gameState);

            // Check if the move is legal before applying
            if (gameState.IsLegalMove(move))
            {
                ApplyMove(move);
            }
            else
            {
                Debug.LogWarning($"AI returned invalid move for {gameState.CurrentPlayer} in phase {gameState.Phase}. Move: {move}");
            }

            waitingForAI = false;
        }

        private void UpdateVisualization()
        {
            if (boardRenderer != null)
            {
                boardRenderer.RenderGameState(gameState);
            }

            if (uiManager != null)
            {
                uiManager.UpdateGameInfo(gameState, selectedDifficulty);
            }
        }

        private void HandleGameOver()
        {
            if (uiManager != null)
            {
                uiManager.ShowGameOver(gameState.Winner.Value);
            }
        }

        public void RestartGame()
        {
            // Hide game over panel
            if (uiManager != null)
            {
                uiManager.HideGameOver();
            }

            // Clear any selection
            ClearSelection();

            // Shutdown existing AI instances
            tigerAI?.Shutdown();
            goatAI?.Shutdown();

            // Reset game state
            gameState = null;
            gameInitialized = false;
            waitingForAI = false;
            selectedPosition = null;

            // Show role selection again for new game
            ShowRoleSelection();
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void OnDestroy()
        {
            // Clean up AI instances
            tigerAI?.Shutdown();
            goatAI?.Shutdown();
        }
    }
}
