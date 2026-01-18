using UnityEngine;
using UnityEngine.UI;

namespace AaduPuliAttam.UI
{
    /// <summary>
    /// UI for selecting AI difficulty level
    /// </summary>
    public class DifficultySelectionUI : MonoBehaviour
    {
        [SerializeField] private GameObject selectionPanel;
        [SerializeField] private Button easyButton;
        [SerializeField] private Button mediumButton;
        [SerializeField] private Button hardButton;
        [SerializeField] private Text titleText;
        [SerializeField] private Text easyButtonText;
        [SerializeField] private Text mediumButtonText;
        [SerializeField] private Text hardButtonText;

        private System.Action<DifficultyLevel> onDifficultySelected;

        /// <summary>
        /// Show the difficulty selection dialog
        /// </summary>
        public void ShowSelection(System.Action<DifficultyLevel> callback)
        {
            UnityEngine.Debug.Log("DifficultySelectionUI.ShowSelection called");
            onDifficultySelected = callback;
            
            if (selectionPanel != null)
            {
                selectionPanel.SetActive(true);
                UnityEngine.Debug.Log("Difficulty selection panel activated");
            }
            else
            {
                UnityEngine.Debug.LogError("DifficultySelectionUI: selectionPanel is NULL!");
            }
            
            // Setup buttons
            if (easyButton != null)
            {
                easyButton.onClick.RemoveAllListeners();
                easyButton.onClick.AddListener(() => OnDifficultySelected(DifficultyLevel.Easy));
                UnityEngine.Debug.Log("Easy button wired up");
            }
            else
            {
                UnityEngine.Debug.LogError("DifficultySelectionUI: easyButton is NULL!");
            }
            
            if (mediumButton != null)
            {
                mediumButton.onClick.RemoveAllListeners();
                mediumButton.onClick.AddListener(() => OnDifficultySelected(DifficultyLevel.Medium));
                UnityEngine.Debug.Log("Medium button wired up");
            }
            else
            {
                UnityEngine.Debug.LogError("DifficultySelectionUI: mediumButton is NULL!");
            }
            
            if (hardButton != null)
            {
                hardButton.onClick.RemoveAllListeners();
                hardButton.onClick.AddListener(() => OnDifficultySelected(DifficultyLevel.Hard));
                UnityEngine.Debug.Log("Hard button wired up");
            }
            else
            {
                UnityEngine.Debug.LogError("DifficultySelectionUI: hardButton is NULL!");
            }
        }

        /// <summary>
        /// Hide the selection dialog
        /// </summary>
        public void HideSelection()
        {
            if (selectionPanel != null)
            {
                selectionPanel.SetActive(false);
            }
        }

        private void OnDifficultySelected(DifficultyLevel difficulty)
        {
            UnityEngine.Debug.Log($"Difficulty button clicked: {difficulty}");
            HideSelection();
            UnityEngine.Debug.Log($"Panel hidden, invoking callback...");
            onDifficultySelected?.Invoke(difficulty);
            UnityEngine.Debug.Log($"Callback invoked");
        }
    }
}

