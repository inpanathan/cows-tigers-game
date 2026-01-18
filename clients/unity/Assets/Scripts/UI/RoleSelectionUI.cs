using UnityEngine;
using UnityEngine.UI;

namespace AaduPuliAttam.UI
{
    /// <summary>
    /// UI for selecting player role (Tiger or Goat)
    /// </summary>
    public class RoleSelectionUI : MonoBehaviour
    {
        [SerializeField] private GameObject selectionPanel;
        [SerializeField] private Button goatButton;
        [SerializeField] private Button tigerButton;
        [SerializeField] private Text titleText;
        [SerializeField] private Text goatButtonText;
        [SerializeField] private Text tigerButtonText;

        private System.Action<Player> onRoleSelected;

        /// <summary>
        /// Show the role selection dialog
        /// </summary>
        public void ShowSelection(System.Action<Player> callback)
        {
            onRoleSelected = callback;
            
            if (selectionPanel != null)
            {
                selectionPanel.SetActive(true);
            }
            
            // Setup buttons
            if (goatButton != null)
            {
                goatButton.onClick.RemoveAllListeners();
                goatButton.onClick.AddListener(() => OnRoleSelected(Player.Goat));
            }
            
            if (tigerButton != null)
            {
                tigerButton.onClick.RemoveAllListeners();
                tigerButton.onClick.AddListener(() => OnRoleSelected(Player.Tiger));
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

        private void OnRoleSelected(Player role)
        {
            HideSelection();
            onRoleSelected?.Invoke(role);
        }
    }
}

