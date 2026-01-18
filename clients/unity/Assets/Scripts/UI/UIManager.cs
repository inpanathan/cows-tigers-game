using UnityEngine;
using UnityEngine.UI;

namespace AaduPuliAttam.UI
{
    /// <summary>
    /// Manages UI elements and displays game information
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("Game Info")]
        [SerializeField] private Text currentPlayerText;
        [SerializeField] private Text phaseText;
        [SerializeField] private Text tigersPlacedText;
        [SerializeField] private Text goatsPlacedText;
        [SerializeField] private Text goatsCapturedText;
        [SerializeField] private Text difficultyText;

        [Header("Visual Counters")]
        [SerializeField] private Transform goatsRemainingContainer;
        [SerializeField] private Transform tigersContainer;
        [SerializeField] private GameObject goatIconPrefab;
        [SerializeField] private GameObject tigerIconPrefab;

        [Header("Game Over")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Text winnerText;

        [Header("Buttons")]
        [SerializeField] private Button restartButton;
        [SerializeField] private Button quitButton;

        private readonly System.Collections.Generic.List<GameObject> goatIcons = new System.Collections.Generic.List<GameObject>();
        private readonly System.Collections.Generic.List<GameObject> tigerIcons = new System.Collections.Generic.List<GameObject>();
        
        private GameController gameController;

        private void Awake()
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }
            
            // Find the GameController in the scene
            gameController = FindObjectOfType<GameController>();
            
            // Wire up button click events
            SetupButtons();
        }
        
        private void SetupButtons()
        {
            if (restartButton != null && gameController != null)
            {
                restartButton.onClick.RemoveAllListeners();
                restartButton.onClick.AddListener(() => gameController.RestartGame());
            }
            
            if (quitButton != null && gameController != null)
            {
                quitButton.onClick.RemoveAllListeners();
                quitButton.onClick.AddListener(() => gameController.QuitGame());
            }
        }

        public void UpdateGameInfo(GameState gameState, DifficultyLevel difficulty = DifficultyLevel.Medium)
        {
            if (currentPlayerText != null)
            {
                currentPlayerText.text = $"Current Turn: {gameState.CurrentPlayer}";
                currentPlayerText.color = new Color(0.0f, 0.0f, 0.6f); // Dark Blue
            }

            if (phaseText != null)
            {
                string phaseDescription;
                if (gameState.Phase == GamePhase.PlacingGoats)
                {
                    // During placement phase, show what's being placed
                    if (gameState.TigersPlaced < 3)
                    {
                        phaseDescription = "Placing Tigers";
                    }
                    else if (gameState.GoatsPlaced < Board.TotalGoats)
                    {
                        phaseDescription = "Placing Goats";
                    }
                    else
                    {
                        phaseDescription = "Placement Complete";
                    }
                }
                else
                {
                    phaseDescription = "Moving Pieces";
                }
                phaseText.text = $"Phase: {phaseDescription}";
                phaseText.color = new Color(0.0f, 0.0f, 0.6f); // Dark Blue
            }

            // Tigers info with orange color
            if (tigersPlacedText != null)
            {
                tigersPlacedText.text = $"Tigers: {gameState.TigersPlaced}/3";
                tigersPlacedText.color = new Color(0.0f, 0.0f, 0.6f); // Dark Blue
            }

            // Goats info with cream color
            if (goatsPlacedText != null)
            {
                goatsPlacedText.text = $"Goats: {gameState.GoatsPlaced}/15";
                goatsPlacedText.color = new Color(0.0f, 0.0f, 0.6f); // Dark Blue
            }

            // Captured goats with red color (on separate line)
            if (goatsCapturedText != null)
            {
                goatsCapturedText.text = $"Goats Captured: {gameState.GoatsCaptured}/{Board.GoatsToWin}";
                goatsCapturedText.color = new Color(0.0f, 0.0f, 0.6f); // Dark Blue
            }

            if (difficultyText != null)
            {
                difficultyText.text = $"AI Difficulty: {difficulty}";
                difficultyText.color = new Color(0.0f, 0.0f, 0.6f); // Dark Blue
            }

            // Update visual counters
            UpdateVisualCounters(gameState);
        }

        private void UpdateVisualCounters(GameState gameState)
        {
            // Update tigers remaining (to be placed)
            if (tigersContainer != null)
            {
                int tigersRemaining = 3 - gameState.TigersPlaced;
                UpdateIconCount(tigersContainer, tigerIcons, tigerIconPrefab, tigersRemaining, new Color(1f, 0.5f, 0f)); // Orange
            }

            // Update goats remaining (to be placed)
            if (goatsRemainingContainer != null)
            {
                int goatsRemaining = Board.TotalGoats - gameState.GoatsPlaced;
                UpdateIconCount(goatsRemainingContainer, goatIcons, goatIconPrefab, goatsRemaining, new Color(0.9f, 0.85f, 0.7f)); // Cream color
            }
        }

        private void UpdateIconCount(Transform container, System.Collections.Generic.List<GameObject> icons, GameObject prefab, int count, Color iconColor)
        {
            // Remove excess icons
            while (icons.Count > count)
            {
                var last = icons[icons.Count - 1];
                icons.RemoveAt(icons.Count - 1);
                if (last != null) Destroy(last);
            }

            // Add missing icons
            while (icons.Count < count)
            {
                GameObject icon;
                if (prefab != null)
                {
                    icon = Instantiate(prefab, container);
                }
                else
                {
                    // Create simple colored square as default icon
                    icon = new GameObject($"Icon_{icons.Count}");
                    icon.transform.SetParent(container);
                    icon.transform.localScale = Vector3.one;
                    
                    var image = icon.AddComponent<Image>();
                    image.color = iconColor;
                    
                    var rectTransform = icon.GetComponent<RectTransform>();
                    rectTransform.sizeDelta = new Vector2(20, 20);
                }
                icons.Add(icon);
            }
        }

        public void ShowGameOver(Player winner)
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }

            if (winnerText != null)
            {
                winnerText.text = $"{winner} Wins!";
                winnerText.color = new Color(0.0f, 0.0f, 0.6f); // Dark Blue
            }
        }

        public void HideGameOver()
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }
        }
    }
}

