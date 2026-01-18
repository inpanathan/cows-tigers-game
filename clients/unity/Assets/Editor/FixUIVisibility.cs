using UnityEngine;
using UnityEditor;

namespace AaduPuliAttam.Editor
{
    public class FixUIVisibility : EditorWindow
    {
        [MenuItem("Aadu Puli Attam/4. Fix UI Panel Visibility")]
        public static void FixPanelVisibility()
        {
            Debug.Log("=== FIXING UI PANEL VISIBILITY ===");
            
            // Find and activate the panels
            GameObject rolePanel = GameObject.Find("RoleSelectionPanel");
            GameObject diffPanel = GameObject.Find("DifficultySelectionPanel");
            GameObject gameOverPanel = GameObject.Find("GameOverPanel");
            
            bool changesMade = false;
            
            if (rolePanel != null)
            {
                // Role panel should START active (shown at game start)
                if (!rolePanel.activeSelf)
                {
                    rolePanel.SetActive(true);
                    Debug.Log("✅ Activated RoleSelectionPanel");
                    changesMade = true;
                }
                else
                {
                    Debug.Log("✓ RoleSelectionPanel was already active");
                }
            }
            else
            {
                Debug.LogError("❌ RoleSelectionPanel not found!");
            }
            
            if (diffPanel != null)
            {
                // Difficulty panel should START inactive (hidden until after role selection)
                if (diffPanel.activeSelf)
                {
                    diffPanel.SetActive(false);
                    Debug.Log("✅ Deactivated DifficultySelectionPanel (will show after role selection)");
                    changesMade = true;
                }
                else
                {
                    Debug.Log("✓ DifficultySelectionPanel was already inactive");
                }
            }
            else
            {
                Debug.LogError("❌ DifficultySelectionPanel not found!");
            }
            
            if (gameOverPanel != null)
            {
                // Game over panel should START inactive
                if (gameOverPanel.activeSelf)
                {
                    gameOverPanel.SetActive(false);
                    Debug.Log("✅ Deactivated GameOverPanel");
                    changesMade = true;
                }
                else
                {
                    Debug.Log("✓ GameOverPanel was already inactive");
                }
            }
            
            // Check Canvas
            Canvas canvas = GameObject.FindObjectOfType<Canvas>();
            if (canvas != null)
            {
                if (!canvas.gameObject.activeSelf)
                {
                    canvas.gameObject.SetActive(true);
                    Debug.Log("✅ Activated Canvas");
                    changesMade = true;
                }
                else
                {
                    Debug.Log("✓ Canvas is active");
                }
                
                Debug.Log($"Canvas Render Mode: {canvas.renderMode}");
            }
            else
            {
                Debug.LogError("❌ Canvas not found!");
            }
            
            if (changesMade)
            {
                UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
                Debug.Log("=== CHANGES MADE - SAVE THE SCENE ===");
                EditorUtility.DisplayDialog("UI Visibility Fixed", 
                    "✅ Panel visibility fixed!\n\n" +
                    "IMPORTANT: Press Cmd+S (or Ctrl+S) to SAVE the scene.\n\n" +
                    "Then press Play to test.", 
                    "OK");
            }
            else
            {
                Debug.Log("=== NO CHANGES NEEDED ===");
                EditorUtility.DisplayDialog("UI Visibility Check", 
                    "Panels appear to be configured correctly.\n\n" +
                    "The issue may be something else. Check Console for details.", 
                    "OK");
            }
        }
    }
}

