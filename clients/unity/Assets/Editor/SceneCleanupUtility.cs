using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;

namespace AaduPuliAttam.Editor
{
    /// <summary>
    /// Utility to clean up the game scene before automated setup
    /// </summary>
    public class SceneCleanupUtility : EditorWindow
    {
        [MenuItem("Aadu Puli Attam/1. Clean Up Scene (Reset)")]
        public static void CleanUpScene()
        {
            if (EditorUtility.DisplayDialog("Clean Up Scene",
                "This will remove all game-related objects from the scene, leaving only the Main Camera.\n\n" +
                "This is useful if manual setup failed or you want to start fresh.\n\n" +
                "Continue?",
                "Yes, Clean Up", "Cancel"))
            {
                PerformCleanup();
            }
        }

        private static void PerformCleanup()
        {
            Debug.Log("Starting scene cleanup...");
            int removedCount = 0;

            // List of GameObjects to remove
            string[] objectsToRemove = new string[]
            {
                "GameController",
                "Game Controller",
                "GameManager",
                "Canvas",
                "UI Canvas",
                "EventSystem",
                "Event System",
                "UIManager",
                "UI Manager",
                "BoardRenderer",
                "Board Renderer"
            };

            // Remove by name
            foreach (string objName in objectsToRemove)
            {
                GameObject obj = GameObject.Find(objName);
                if (obj != null)
                {
                    Debug.Log($"Removing: {objName}");
                    DestroyImmediate(obj);
                    removedCount++;
                }
            }

            // Find and remove any objects with our scripts
            MonoBehaviour[] allComponents = Object.FindObjectsOfType<MonoBehaviour>();
            foreach (MonoBehaviour component in allComponents)
            {
                if (component != null)
                {
                    string typeName = component.GetType().FullName;
                    if (typeName != null && typeName.StartsWith("AaduPuliAttam"))
                    {
                        Debug.Log($"Removing component: {typeName} from {component.gameObject.name}");
                        DestroyImmediate(component.gameObject);
                        removedCount++;
                    }
                }
            }

            // Remove any Canvas objects
            Canvas[] canvases = Object.FindObjectsOfType<Canvas>();
            foreach (Canvas canvas in canvases)
            {
                Debug.Log($"Removing Canvas: {canvas.gameObject.name}");
                DestroyImmediate(canvas.gameObject);
                removedCount++;
            }

            // Remove any EventSystem objects
            UnityEngine.EventSystems.EventSystem[] eventSystems = Object.FindObjectsOfType<UnityEngine.EventSystems.EventSystem>();
            foreach (UnityEngine.EventSystems.EventSystem es in eventSystems)
            {
                Debug.Log($"Removing EventSystem: {es.gameObject.name}");
                DestroyImmediate(es.gameObject);
                removedCount++;
            }

            // Clean up any orphaned UI elements
            Text[] texts = Object.FindObjectsOfType<Text>();
            foreach (Text text in texts)
            {
                Debug.Log($"Removing orphaned Text: {text.gameObject.name}");
                DestroyImmediate(text.gameObject);
                removedCount++;
            }

            Image[] images = Object.FindObjectsOfType<Image>();
            foreach (Image image in images)
            {
                Debug.Log($"Removing orphaned Image: {image.gameObject.name}");
                DestroyImmediate(image.gameObject);
                removedCount++;
            }

            Button[] buttons = Object.FindObjectsOfType<Button>();
            foreach (Button button in buttons)
            {
                Debug.Log($"Removing orphaned Button: {button.gameObject.name}");
                DestroyImmediate(button.gameObject);
                removedCount++;
            }

            // Mark scene as dirty and save
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();

            Debug.Log($"✓✓✓ Cleanup complete! Removed {removedCount} objects. ✓✓✓");
            EditorUtility.DisplayDialog("Cleanup Complete",
                $"Scene cleanup complete!\n\n" +
                $"Removed {removedCount} objects.\n\n" +
                $"Your scene now only has the Main Camera.\n\n" +
                $"Next step: Run 'Aadu Puli Attam → 2. Setup Game Scene'",
                "OK");
        }

        [MenuItem("Aadu Puli Attam/Reset Scene to Empty")]
        public static void ResetSceneCompletely()
        {
            if (EditorUtility.DisplayDialog("Reset Scene Completely",
                "This will delete EVERYTHING except the Main Camera.\n\n" +
                "Use this if the scene is corrupted or cleanup didn't work.\n\n" +
                "Continue?",
                "Yes, Reset Everything", "Cancel"))
            {
                // Delete everything except Main Camera
                GameObject[] allObjects = Object.FindObjectsOfType<GameObject>();
                int count = 0;
                foreach (GameObject obj in allObjects)
                {
                    if (obj.name != "Main Camera" && obj.transform.parent == null)
                    {
                        Debug.Log($"Deleting: {obj.name}");
                        DestroyImmediate(obj);
                        count++;
                    }
                }

                // Ensure we have a Main Camera
                Camera mainCam = Camera.main;
                if (mainCam == null)
                {
                    GameObject camObj = new GameObject("Main Camera");
                    camObj.tag = "MainCamera";
                    Camera cam = camObj.AddComponent<Camera>();
                    cam.orthographic = true;
                    cam.orthographicSize = 3.5f;
                    cam.clearFlags = CameraClearFlags.SolidColor;
                    cam.backgroundColor = new Color(0.19f, 0.30f, 0.47f);
                    camObj.transform.position = new Vector3(-2, 2, -10);
                    camObj.AddComponent<AudioListener>();
                    Debug.Log("Created new Main Camera");
                }

                EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
                EditorSceneManager.SaveOpenScenes();

                Debug.Log($"✓ Reset complete! Deleted {count} objects.");
                EditorUtility.DisplayDialog("Reset Complete",
                    $"Scene has been reset!\n\n" +
                    $"Deleted {count} objects.\n\n" +
                    $"Only Main Camera remains.\n\n" +
                    $"Next: Run 'Aadu Puli Attam → 2. Setup Game Scene'",
                    "OK");
            }
        }
    }
}

