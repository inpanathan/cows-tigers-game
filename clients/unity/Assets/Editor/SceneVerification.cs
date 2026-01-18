using UnityEngine;
using UnityEditor;
using AaduPuliAttam.UI;

namespace AaduPuliAttam.Editor
{
    public class SceneVerification : EditorWindow
    {
        [MenuItem("Aadu Puli Attam/3. Verify Scene Setup")]
        public static void VerifyScene()
        {
            Debug.Log("=== SCENE VERIFICATION START ===");
            
            bool allGood = true;
            
            // 1. Check GameController
            GameController gameController = GameObject.FindObjectOfType<GameController>();
            if (gameController == null)
            {
                Debug.LogError("❌ GameController NOT FOUND in scene!");
                allGood = false;
            }
            else
            {
                Debug.Log("✅ GameController found");
                
                // Check GameController fields using reflection
                var roleUI = gameController.GetType().GetField("roleSelectionUI", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(gameController);
                var diffUI = gameController.GetType().GetField("difficultySelectionUI", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(gameController);
                var boardRend = gameController.GetType().GetField("boardRenderer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(gameController);
                var uiMgr = gameController.GetType().GetField("uiManager", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(gameController);
                
                if (roleUI == null)
                {
                    Debug.LogError("❌ GameController.roleSelectionUI is NULL!");
                    allGood = false;
                }
                else
                {
                    Debug.Log("✅ GameController.roleSelectionUI is set");
                }
                
                if (diffUI == null)
                {
                    Debug.LogError("❌ GameController.difficultySelectionUI is NULL!");
                    allGood = false;
                }
                else
                {
                    Debug.Log("✅ GameController.difficultySelectionUI is set");
                }
                
                if (boardRend == null)
                {
                    Debug.LogError("❌ GameController.boardRenderer is NULL!");
                    allGood = false;
                }
                else
                {
                    Debug.Log("✅ GameController.boardRenderer is set");
                }
                
                if (uiMgr == null)
                {
                    Debug.LogError("❌ GameController.uiManager is NULL!");
                    allGood = false;
                }
                else
                {
                    Debug.Log("✅ GameController.uiManager is set");
                }
            }
            
            // 2. Check DifficultySelectionUI
            DifficultySelectionUI difficultyUI = GameObject.FindObjectOfType<DifficultySelectionUI>();
            if (difficultyUI == null)
            {
                Debug.LogError("❌ DifficultySelectionUI component NOT FOUND in scene!");
                allGood = false;
            }
            else
            {
                Debug.Log("✅ DifficultySelectionUI component found");
                
                // Check its fields
                var panel = difficultyUI.GetType().GetField("selectionPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(difficultyUI);
                var easyBtn = difficultyUI.GetType().GetField("easyButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(difficultyUI);
                var mediumBtn = difficultyUI.GetType().GetField("mediumButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(difficultyUI);
                var hardBtn = difficultyUI.GetType().GetField("hardButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(difficultyUI);
                
                if (panel == null)
                {
                    Debug.LogError("❌ DifficultySelectionUI.selectionPanel is NULL!");
                    allGood = false;
                }
                else
                {
                    Debug.Log("✅ DifficultySelectionUI.selectionPanel is set");
                }
                
                if (easyBtn == null)
                {
                    Debug.LogError("❌ DifficultySelectionUI.easyButton is NULL!");
                    allGood = false;
                }
                else
                {
                    Debug.Log("✅ DifficultySelectionUI.easyButton is set");
                }
                
                if (mediumBtn == null)
                {
                    Debug.LogError("❌ DifficultySelectionUI.mediumButton is NULL!");
                    allGood = false;
                }
                else
                {
                    Debug.Log("✅ DifficultySelectionUI.mediumButton is set");
                }
                
                if (hardBtn == null)
                {
                    Debug.LogError("❌ DifficultySelectionUI.hardButton is NULL!");
                    allGood = false;
                }
                else
                {
                    Debug.Log("✅ DifficultySelectionUI.hardButton is set");
                }
            }
            
            // 3. Check if DifficultySelectionPanel GameObject exists
            GameObject diffPanel = GameObject.Find("DifficultySelectionPanel");
            if (diffPanel == null)
            {
                Debug.LogError("❌ DifficultySelectionPanel GameObject NOT FOUND in scene!");
                allGood = false;
            }
            else
            {
                Debug.Log("✅ DifficultySelectionPanel GameObject found");
                Debug.Log($"   Active: {diffPanel.activeSelf}");
            }
            
            // 4. Check EventSystem
            var eventSystem = GameObject.FindObjectOfType<UnityEngine.EventSystems.EventSystem>();
            if (eventSystem == null)
            {
                Debug.LogError("❌ EventSystem NOT FOUND in scene!");
                allGood = false;
            }
            else
            {
                Debug.Log("✅ EventSystem found");
            }
            
            Debug.Log("=== SCENE VERIFICATION END ===");
            
            if (allGood)
            {
                Debug.Log("🎉 ALL CHECKS PASSED! Scene is properly set up.");
                EditorUtility.DisplayDialog("Scene Verification", 
                    "✅ All checks passed!\n\n" +
                    "The scene appears to be properly set up.\n\n" +
                    "If difficulty selection still doesn't work, there may be a runtime issue. Check the Console for debug logs when you play.", 
                    "OK");
            }
            else
            {
                Debug.LogError("⚠️ SOME CHECKS FAILED! See console for details.");
                EditorUtility.DisplayDialog("Scene Verification", 
                    "❌ Some checks failed!\n\n" +
                    "See the Console for details.\n\n" +
                    "You may need to re-run 'Setup Game Scene'.", 
                    "OK");
            }
        }
    }
}

