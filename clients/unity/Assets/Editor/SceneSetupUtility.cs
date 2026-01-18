using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using AaduPuliAttam.UI;

namespace AaduPuliAttam.Editor
{
    /// <summary>
    /// Editor utility to automatically set up the Aadu Puli Attam game scene
    /// </summary>
    public class SceneSetupUtility : EditorWindow
    {
        [MenuItem("Aadu Puli Attam/2. Setup Game Scene")]
        public static void SetupGameScene()
        {
            if (EditorUtility.DisplayDialog("Setup Game Scene",
                "This will set up the GameScene with all required GameObjects and UI elements.\n\n" +
                "If you haven't already, run 'Clean Up Scene' first to remove any old objects.\n\n" +
                "Continue?",
                "Yes, Setup", "Cancel"))
            {
                CreateGameScene();
            }
        }

        private static void CreateGameScene()
        {
            Debug.Log("Starting game scene setup...");

            // Auto-cleanup: Remove any existing game objects to avoid conflicts
            Debug.Log("Cleaning up existing objects...");
            string[] objectsToRemove = { "GameController", "Game Controller", "Canvas", "UI Canvas", "EventSystem", "UIManager" };
            foreach (string objName in objectsToRemove)
            {
                GameObject obj = GameObject.Find(objName);
                if (obj != null)
                {
                    Debug.Log($"  Removing existing: {objName}");
                    DestroyImmediate(obj);
                }
            }

            // 1. Create GameController with BoardRenderer
            GameObject gameControllerObj = new GameObject("GameController");
            GameController gameController = gameControllerObj.AddComponent<GameController>();
            BoardRenderer boardRenderer = gameControllerObj.AddComponent<BoardRenderer>();
            
            Debug.Log("✓ Created GameController with BoardRenderer");

            // 2. Create Canvas
            GameObject canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            
            canvasObj.AddComponent<GraphicRaycaster>();
            
            Debug.Log("✓ Created Canvas");

            // 3. Create EventSystem if it doesn't exist
            if (GameObject.Find("EventSystem") == null)
            {
                GameObject eventSystemObj = new GameObject("EventSystem");
                eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystemObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
                Debug.Log("✓ Created EventSystem");
            }

            // 4. Create UIManager GameObject
            GameObject uiManagerObj = new GameObject("UIManager");
            uiManagerObj.transform.SetParent(canvasObj.transform, false);
            UIManager uiManager = uiManagerObj.AddComponent<UIManager>();
            
            Debug.Log("✓ Created UIManager");

            // 5. Create UI Text Elements (increased font sizes, reorganized layout)
            GameObject turnTextObj = CreateTextElement("TurnText", uiManagerObj.transform, 
                new Vector2(-650, 480), new Vector2(500, 80), "Current Turn: Goat", 42, Color.white, TextAnchor.MiddleLeft);
            
            GameObject messageTextObj = CreateTextElement("MessageText", uiManagerObj.transform,
                new Vector2(0, 480), new Vector2(800, 80), "Click to place a goat", 38, Color.yellow, TextAnchor.MiddleCenter);
            
            GameObject tigersCountTextObj = CreateTextElement("TigersCountText", uiManagerObj.transform,
                new Vector2(550, 480), new Vector2(300, 40), "Tigers: 0/3", 32, new Color(1f, 0.5f, 0f), TextAnchor.MiddleLeft);
            
            GameObject goatsCountTextObj = CreateTextElement("GoatsCountText", uiManagerObj.transform,
                new Vector2(550, 440), new Vector2(300, 40), "Goats: 0/15", 32, new Color(0.9f, 0.85f, 0.7f), TextAnchor.MiddleLeft);
            
            GameObject capturedTextObj = CreateTextElement("CapturedText", uiManagerObj.transform,
                new Vector2(550, 400), new Vector2(350, 40), "Goats Captured: 0/5", 32, new Color(1f, 0.3f, 0.3f), TextAnchor.MiddleLeft);
            
            GameObject difficultyDisplayTextObj = CreateTextElement("DifficultyText", uiManagerObj.transform,
                new Vector2(-650, 440), new Vector2(350, 40), "AI: Medium", 32, Color.yellow, TextAnchor.MiddleLeft);
            
            Debug.Log("✓ Created UI text elements with larger fonts");

            // 6. Create Tiger Icon Container (left side of board)
            GameObject tigersContainerObj = new GameObject("TigersContainer");
            tigersContainerObj.transform.SetParent(uiManagerObj.transform, false);
            RectTransform tigersRect = tigersContainerObj.AddComponent<RectTransform>();
            tigersRect.anchoredPosition = new Vector2(-500, 0); // Left of board
            tigersRect.sizeDelta = new Vector2(100, 400);
            
            HorizontalOrVerticalLayoutGroup tigersLayout = tigersContainerObj.AddComponent<VerticalLayoutGroup>();
            tigersLayout.spacing = 10;
            tigersLayout.childAlignment = TextAnchor.MiddleCenter;
            tigersLayout.childControlWidth = false;
            tigersLayout.childControlHeight = false;
            tigersLayout.childForceExpandWidth = false;
            tigersLayout.childForceExpandHeight = false;
            
            // Title for tiger container
            GameObject tigersLabelObj = CreateTextElement("TigersLabel", tigersContainerObj.transform,
                new Vector2(0, 150), new Vector2(100, 40), "Tigers", 28, new Color(1f, 0.5f, 0f), TextAnchor.MiddleCenter);
            
            Debug.Log("✓ Created Tiger Icon Container");

            // 7. Create Goat Icon Container (right side of board)
            GameObject goatsContainerObj = new GameObject("GoatsContainer");
            goatsContainerObj.transform.SetParent(uiManagerObj.transform, false);
            RectTransform goatsRect = goatsContainerObj.AddComponent<RectTransform>();
            goatsRect.anchoredPosition = new Vector2(500, 0); // Right of board
            goatsRect.sizeDelta = new Vector2(100, 400);
            
            HorizontalOrVerticalLayoutGroup goatsLayout = goatsContainerObj.AddComponent<VerticalLayoutGroup>();
            goatsLayout.spacing = 8;
            goatsLayout.childAlignment = TextAnchor.MiddleCenter;
            goatsLayout.childControlWidth = false;
            goatsLayout.childControlHeight = false;
            goatsLayout.childForceExpandWidth = false;
            goatsLayout.childForceExpandHeight = false;
            
            // Title for goat container
            GameObject goatsLabelObj = CreateTextElement("GoatsLabel", goatsContainerObj.transform,
                new Vector2(0, 220), new Vector2(100, 40), "Goats", 28, new Color(0.9f, 0.85f, 0.7f), TextAnchor.MiddleCenter);
            
            Debug.Log("✓ Created Goat Icon Container");

            // 8. Create Game Over Panel
            GameObject gameOverPanelObj = new GameObject("GameOverPanel");
            gameOverPanelObj.transform.SetParent(canvasObj.transform, false);
            RectTransform panelRect = gameOverPanelObj.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.sizeDelta = Vector2.zero;
            panelRect.anchoredPosition = Vector2.zero;
            
            Image panelImage = gameOverPanelObj.AddComponent<Image>();
            panelImage.color = new Color(0, 0, 0, 0.8f);
            
            gameOverPanelObj.SetActive(false); // Start disabled
            
            Debug.Log("✓ Created Game Over Panel");

            // 9. Create Game Over Text
            GameObject gameOverTextObj = CreateTextElement("GameOverText", gameOverPanelObj.transform,
                new Vector2(0, 100), new Vector2(800, 100), "Game Over!", 72, Color.white, TextAnchor.MiddleCenter);
            
            // 10. Create New Game Button
            GameObject buttonObj = new GameObject("NewGameButton");
            buttonObj.transform.SetParent(gameOverPanelObj.transform, false);
            RectTransform buttonRect = buttonObj.AddComponent<RectTransform>();
            buttonRect.anchoredPosition = new Vector2(0, -50);
            buttonRect.sizeDelta = new Vector2(300, 80);
            
            Image buttonImage = buttonObj.AddComponent<Image>();
            buttonImage.color = new Color(0.2f, 0.6f, 0.2f, 1f);
            
            Button button = buttonObj.AddComponent<Button>();
            
            // Button text
            GameObject buttonTextObj = new GameObject("Text");
            buttonTextObj.transform.SetParent(buttonObj.transform, false);
            RectTransform buttonTextRect = buttonTextObj.AddComponent<RectTransform>();
            buttonTextRect.anchorMin = Vector2.zero;
            buttonTextRect.anchorMax = Vector2.one;
            buttonTextRect.sizeDelta = Vector2.zero;
            buttonTextRect.anchoredPosition = Vector2.zero;
            
            Text buttonText = buttonTextObj.AddComponent<Text>();
            buttonText.text = "New Game";
            buttonText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            buttonText.fontSize = 32;
            buttonText.color = Color.white;
            buttonText.alignment = TextAnchor.MiddleCenter;
            
            Debug.Log("✓ Created New Game Button");

            // 11. Create Role Selection UI
            GameObject roleSelectionPanelObj = new GameObject("RoleSelectionPanel");
            roleSelectionPanelObj.transform.SetParent(canvasObj.transform, false);
            RectTransform roleSelectionRect = roleSelectionPanelObj.AddComponent<RectTransform>();
            roleSelectionRect.anchorMin = Vector2.zero;
            roleSelectionRect.anchorMax = Vector2.one;
            roleSelectionRect.sizeDelta = Vector2.zero;
            roleSelectionRect.anchoredPosition = Vector2.zero;
            
            Image roleSelectionImage = roleSelectionPanelObj.AddComponent<Image>();
            roleSelectionImage.color = new Color(0.1f, 0.1f, 0.2f, 0.95f); // Dark blue background
            
            RoleSelectionUI roleSelectionUI = roleSelectionPanelObj.AddComponent<RoleSelectionUI>();
            
            // Title text
            GameObject roleTitleObj = CreateTextElement("TitleText", roleSelectionPanelObj.transform,
                new Vector2(0, 200), new Vector2(800, 100), "Choose Your Role", 60, Color.white, TextAnchor.MiddleCenter);
            
            // Description text
            GameObject roleDescObj = CreateTextElement("DescriptionText", roleSelectionPanelObj.transform,
                new Vector2(0, 100), new Vector2(900, 60), "You will always go first!", 32, Color.yellow, TextAnchor.MiddleCenter);
            
            // Tiger Button
            GameObject tigerButtonObj = new GameObject("TigerButton");
            tigerButtonObj.transform.SetParent(roleSelectionPanelObj.transform, false);
            RectTransform tigerButtonRect = tigerButtonObj.AddComponent<RectTransform>();
            tigerButtonRect.anchoredPosition = new Vector2(-200, -50);
            tigerButtonRect.sizeDelta = new Vector2(350, 100);
            
            Image tigerButtonImage = tigerButtonObj.AddComponent<Image>();
            tigerButtonImage.color = new Color(1f, 0.4f, 0f, 1f); // Orange for tiger
            
            Button tigerButton = tigerButtonObj.AddComponent<Button>();
            
            // Tiger button text
            GameObject tigerTextObj = new GameObject("Text");
            tigerTextObj.transform.SetParent(tigerButtonObj.transform, false);
            RectTransform tigerTextRect = tigerTextObj.AddComponent<RectTransform>();
            tigerTextRect.anchorMin = Vector2.zero;
            tigerTextRect.anchorMax = Vector2.one;
            tigerTextRect.sizeDelta = Vector2.zero;
            tigerTextRect.anchoredPosition = Vector2.zero;
            
            Text tigerText = tigerTextObj.AddComponent<Text>();
            tigerText.text = "Play as TIGER\n(Attack)";
            tigerText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tigerText.fontSize = 32;
            tigerText.color = Color.white;
            tigerText.alignment = TextAnchor.MiddleCenter;
            tigerText.fontStyle = FontStyle.Bold;
            
            // Goat Button
            GameObject goatButtonObj = new GameObject("GoatButton");
            goatButtonObj.transform.SetParent(roleSelectionPanelObj.transform, false);
            RectTransform goatButtonRect = goatButtonObj.AddComponent<RectTransform>();
            goatButtonRect.anchoredPosition = new Vector2(200, -50);
            goatButtonRect.sizeDelta = new Vector2(350, 100);
            
            Image goatButtonImage = goatButtonObj.AddComponent<Image>();
            goatButtonImage.color = new Color(0.9f, 0.9f, 0.7f, 1f); // Cream for goat
            
            Button goatButton = goatButtonObj.AddComponent<Button>();
            
            // Goat button text
            GameObject goatTextObj = new GameObject("Text");
            goatTextObj.transform.SetParent(goatButtonObj.transform, false);
            RectTransform goatTextRect = goatTextObj.AddComponent<RectTransform>();
            goatTextRect.anchorMin = Vector2.zero;
            goatTextRect.anchorMax = Vector2.one;
            goatTextRect.sizeDelta = Vector2.zero;
            goatTextRect.anchoredPosition = Vector2.zero;
            
            Text goatText = goatTextObj.AddComponent<Text>();
            goatText.text = "Play as GOAT\n(Defend)";
            goatText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            goatText.fontSize = 32;
            goatText.color = Color.black;
            goatText.alignment = TextAnchor.MiddleCenter;
            goatText.fontStyle = FontStyle.Bold;
            
            Debug.Log("✓ Created Role Selection UI");
            
            // Role selection should be visible at game start
            roleSelectionPanelObj.SetActive(true);

            // 12. Create Difficulty Selection UI
            GameObject difficultySelectionPanelObj = new GameObject("DifficultySelectionPanel");
            difficultySelectionPanelObj.transform.SetParent(canvasObj.transform, false);
            RectTransform difficultySelectionRect = difficultySelectionPanelObj.AddComponent<RectTransform>();
            difficultySelectionRect.anchorMin = Vector2.zero;
            difficultySelectionRect.anchorMax = Vector2.one;
            difficultySelectionRect.sizeDelta = Vector2.zero;
            difficultySelectionRect.anchoredPosition = Vector2.zero;
            
            Image difficultySelectionImage = difficultySelectionPanelObj.AddComponent<Image>();
            difficultySelectionImage.color = new Color(0.15f, 0.15f, 0.25f, 0.95f); // Dark blue-purple background
            
            DifficultySelectionUI difficultySelectionUI = difficultySelectionPanelObj.AddComponent<DifficultySelectionUI>();
            
            // Title text
            GameObject diffTitleObj = CreateTextElement("TitleText", difficultySelectionPanelObj.transform,
                new Vector2(0, 220), new Vector2(800, 100), "Select Difficulty Level", 56, Color.white, TextAnchor.MiddleCenter);
            
            // Description text
            GameObject diffDescObj = CreateTextElement("DescriptionText", difficultySelectionPanelObj.transform,
                new Vector2(0, 140), new Vector2(1000, 60), "Choose how challenging you want the AI opponent to be", 28, new Color(0.9f, 0.9f, 0.7f), TextAnchor.MiddleCenter);
            
            // Easy Button
            GameObject easyButtonObj = new GameObject("EasyButton");
            easyButtonObj.transform.SetParent(difficultySelectionPanelObj.transform, false);
            RectTransform easyButtonRect = easyButtonObj.AddComponent<RectTransform>();
            easyButtonRect.anchoredPosition = new Vector2(-350, -20);
            easyButtonRect.sizeDelta = new Vector2(300, 120);
            
            Image easyButtonImage = easyButtonObj.AddComponent<Image>();
            easyButtonImage.color = new Color(0.5f, 0.9f, 0.5f, 1f); // Light green for easy
            
            Button easyButton = easyButtonObj.AddComponent<Button>();
            
            // Easy button text
            GameObject easyTextObj = new GameObject("Text");
            easyTextObj.transform.SetParent(easyButtonObj.transform, false);
            RectTransform easyTextRect = easyTextObj.AddComponent<RectTransform>();
            easyTextRect.anchorMin = Vector2.zero;
            easyTextRect.anchorMax = Vector2.one;
            easyTextRect.sizeDelta = Vector2.zero;
            easyTextRect.anchoredPosition = Vector2.zero;
            
            Text easyText = easyTextObj.AddComponent<Text>();
            easyText.text = "EASY\n\nBeginner\nDepth: 2";
            easyText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            easyText.fontSize = 28;
            easyText.color = Color.black;
            easyText.alignment = TextAnchor.MiddleCenter;
            easyText.fontStyle = FontStyle.Bold;
            
            // Medium Button
            GameObject mediumButtonObj = new GameObject("MediumButton");
            mediumButtonObj.transform.SetParent(difficultySelectionPanelObj.transform, false);
            RectTransform mediumButtonRect = mediumButtonObj.AddComponent<RectTransform>();
            mediumButtonRect.anchoredPosition = new Vector2(0, -20);
            mediumButtonRect.sizeDelta = new Vector2(300, 120);
            
            Image mediumButtonImage = mediumButtonObj.AddComponent<Image>();
            mediumButtonImage.color = new Color(1f, 0.9f, 0.4f, 1f); // Yellow for medium
            
            Button mediumButton = mediumButtonObj.AddComponent<Button>();
            
            // Medium button text
            GameObject mediumTextObj = new GameObject("Text");
            mediumTextObj.transform.SetParent(mediumButtonObj.transform, false);
            RectTransform mediumTextRect = mediumTextObj.AddComponent<RectTransform>();
            mediumTextRect.anchorMin = Vector2.zero;
            mediumTextRect.anchorMax = Vector2.one;
            mediumTextRect.sizeDelta = Vector2.zero;
            mediumTextRect.anchoredPosition = Vector2.zero;
            
            Text mediumText = mediumTextObj.AddComponent<Text>();
            mediumText.text = "MEDIUM\n\nNormal\nDepth: 5";
            mediumText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            mediumText.fontSize = 28;
            mediumText.color = Color.black;
            mediumText.alignment = TextAnchor.MiddleCenter;
            mediumText.fontStyle = FontStyle.Bold;
            
            // Hard Button
            GameObject hardButtonObj = new GameObject("HardButton");
            hardButtonObj.transform.SetParent(difficultySelectionPanelObj.transform, false);
            RectTransform hardButtonRect = hardButtonObj.AddComponent<RectTransform>();
            hardButtonRect.anchoredPosition = new Vector2(350, -20);
            hardButtonRect.sizeDelta = new Vector2(300, 120);
            
            Image hardButtonImage = hardButtonObj.AddComponent<Image>();
            hardButtonImage.color = new Color(1f, 0.5f, 0.5f, 1f); // Light red for hard
            
            Button hardButton = hardButtonObj.AddComponent<Button>();
            
            // Hard button text
            GameObject hardTextObj = new GameObject("Text");
            hardTextObj.transform.SetParent(hardButtonObj.transform, false);
            RectTransform hardTextRect = hardTextObj.AddComponent<RectTransform>();
            hardTextRect.anchorMin = Vector2.zero;
            hardTextRect.anchorMax = Vector2.one;
            hardTextRect.sizeDelta = Vector2.zero;
            hardTextRect.anchoredPosition = Vector2.zero;
            
            Text hardText = hardTextObj.AddComponent<Text>();
            hardText.text = "HARD\n\nExpert\nDepth: 8";
            hardText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            hardText.fontSize = 28;
            hardText.color = Color.black;
            hardText.alignment = TextAnchor.MiddleCenter;
            hardText.fontStyle = FontStyle.Bold;
            
            Debug.Log("✓ Created Difficulty Selection UI");
            
            // Difficulty selection should be hidden at start (shows after role selection)
            difficultySelectionPanelObj.SetActive(false);

            // 13. Wire up all references
            // UIManager references
            uiManager.GetType().GetField("currentPlayerText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(uiManager, turnTextObj.GetComponent<Text>());
            uiManager.GetType().GetField("phaseText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(uiManager, messageTextObj.GetComponent<Text>());
            uiManager.GetType().GetField("tigersPlacedText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(uiManager, tigersCountTextObj.GetComponent<Text>());
            uiManager.GetType().GetField("goatsPlacedText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(uiManager, goatsCountTextObj.GetComponent<Text>());
            uiManager.GetType().GetField("goatsCapturedText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(uiManager, capturedTextObj.GetComponent<Text>());
            uiManager.GetType().GetField("difficultyText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(uiManager, difficultyDisplayTextObj.GetComponent<Text>());
            uiManager.GetType().GetField("tigersContainer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(uiManager, tigersContainerObj.transform);
            uiManager.GetType().GetField("goatsRemainingContainer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(uiManager, goatsContainerObj.transform);
            uiManager.GetType().GetField("gameOverPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(uiManager, gameOverPanelObj);
            uiManager.GetType().GetField("winnerText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(uiManager, gameOverTextObj.GetComponent<Text>());
            uiManager.GetType().GetField("restartButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(uiManager, button);

            // RoleSelectionUI references
            roleSelectionUI.GetType().GetField("selectionPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(roleSelectionUI, roleSelectionPanelObj);
            roleSelectionUI.GetType().GetField("tigerButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(roleSelectionUI, tigerButton);
            roleSelectionUI.GetType().GetField("goatButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(roleSelectionUI, goatButton);
            roleSelectionUI.GetType().GetField("titleText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(roleSelectionUI, roleTitleObj.GetComponent<Text>());
            roleSelectionUI.GetType().GetField("tigerButtonText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(roleSelectionUI, tigerText);
            roleSelectionUI.GetType().GetField("goatButtonText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(roleSelectionUI, goatText);

            // DifficultySelectionUI references
            difficultySelectionUI.GetType().GetField("selectionPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(difficultySelectionUI, difficultySelectionPanelObj);
            difficultySelectionUI.GetType().GetField("easyButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(difficultySelectionUI, easyButton);
            difficultySelectionUI.GetType().GetField("mediumButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(difficultySelectionUI, mediumButton);
            difficultySelectionUI.GetType().GetField("hardButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(difficultySelectionUI, hardButton);
            difficultySelectionUI.GetType().GetField("titleText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(difficultySelectionUI, diffTitleObj.GetComponent<Text>());
            difficultySelectionUI.GetType().GetField("easyButtonText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(difficultySelectionUI, easyText);
            difficultySelectionUI.GetType().GetField("mediumButtonText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(difficultySelectionUI, mediumText);
            difficultySelectionUI.GetType().GetField("hardButtonText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(difficultySelectionUI, hardText);

            // GameController references
            gameController.GetType().GetField("boardRenderer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(gameController, boardRenderer);
            gameController.GetType().GetField("uiManager", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(gameController, uiManager);
            gameController.GetType().GetField("roleSelectionUI", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(gameController, roleSelectionUI);
            gameController.GetType().GetField("difficultySelectionUI", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(gameController, difficultySelectionUI);
            
            Debug.Log("✓ Wired up all references");

            // 14. Configure Main Camera for the true gopuram board layout
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                mainCam.orthographic = true;
                mainCam.orthographicSize = 6.0f; // Large enough to see apex (3.5) to bottom (-2.0)
                mainCam.clearFlags = CameraClearFlags.SolidColor;
                mainCam.backgroundColor = new Color(0.95f, 0.92f, 0.88f); // Light warm cream background
                mainCam.transform.position = new Vector3(0, 0.3f, -10); // Adjusted center: (3.5 + -2.0)/2 ≈ 0.75, moved down to 0.3
                Debug.Log("✓ Configured Main Camera for true gopuram board");
            }

            // 15. Mark scene as dirty and save
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            
            Debug.Log("✓✓✓ Game scene setup complete! ✓✓✓");
            EditorUtility.DisplayDialog("Success", 
                "Game scene setup complete!\n\n" +
                "✓ Board renderer\n" +
                "✓ Game controller\n" +
                "✓ UI Manager\n" +
                "✓ Role selection (Tiger/Goat)\n" +
                "✓ Difficulty selection (Easy/Medium/Hard)\n" +
                "✓ Game over panel\n\n" +
                "Press Play to start! You'll choose role and difficulty.", 
                "OK");
        }

        private static GameObject CreateTextElement(string name, Transform parent, Vector2 position, Vector2 size, 
            string text, int fontSize, Color color, TextAnchor alignment)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent, false);
            
            RectTransform rectTransform = textObj.AddComponent<RectTransform>();
            rectTransform.anchoredPosition = position;
            rectTransform.sizeDelta = size;
            
            Text textComponent = textObj.AddComponent<Text>();
            textComponent.text = text;
            textComponent.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            textComponent.fontSize = fontSize;
            textComponent.color = color;
            textComponent.alignment = alignment;
            textComponent.horizontalOverflow = HorizontalWrapMode.Overflow;
            
            return textObj;
        }
    }
}

