using UnityEditor;
using UnityEngine;
using System.Linq;

namespace AaduPuliAttam.Editor
{
    public class BuildScript
    {
        private static string[] GetScenes()
        {
            return EditorBuildSettings.scenes
                .Where(s => s.enabled)
                .Select(s => s.path)
                .ToArray();
        }

        [MenuItem("Build/Build Mac")]
        public static void BuildMac()
        {
            string buildPath = "../../build/mac/AaduPuliAttam.app";
            
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = GetScenes(),
                locationPathName = buildPath,
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.None,
                targetGroup = BuildTargetGroup.Standalone
            };

            BuildPipeline.BuildPlayer(options);
            Debug.Log($"Mac build completed: {buildPath}");
        }

        [MenuItem("Build/Build Windows")]
        public static void BuildWindows()
        {
            string buildPath = "../../build/windows/AaduPuliAttam/AaduPuliAttam.exe";
            
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = GetScenes(),
                locationPathName = buildPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
                targetGroup = BuildTargetGroup.Standalone
            };

            BuildPipeline.BuildPlayer(options);
            Debug.Log($"Windows build completed: {buildPath}");
        }

        // Command-line build methods
        public static void BuildMacFromCommandLine()
        {
            string[] scenes = GetScenes();
            if (scenes.Length == 0)
            {
                scenes = new[] { "Assets/Scenes/GameScene.unity" };
            }

            string buildPath = "../../build/mac/AaduPuliAttam.app";
            
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = buildPath,
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            
            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.Log($"Build succeeded: {buildPath}");
                Debug.Log($"Total size: {report.summary.totalSize} bytes");
                EditorApplication.Exit(0);
            }
            else
            {
                Debug.LogError($"Build failed with {report.summary.totalErrors} errors");
                EditorApplication.Exit(1);
            }
        }

        public static void BuildWindowsFromCommandLine()
        {
            string[] scenes = GetScenes();
            if (scenes.Length == 0)
            {
                scenes = new[] { "Assets/Scenes/GameScene.unity" };
            }

            string buildPath = "../../build/windows/AaduPuliAttam/AaduPuliAttam.exe";
            
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = buildPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            
            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.Log($"Build succeeded: {buildPath}");
                Debug.Log($"Total size: {report.summary.totalSize} bytes");
                EditorApplication.Exit(0);
            }
            else
            {
                Debug.LogError($"Build failed with {report.summary.totalErrors} errors");
                EditorApplication.Exit(1);
            }
        }
    }
}

