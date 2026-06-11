using System.IO;
using UnityEditor;
using UnityEngine;

namespace LastDefense.TowerDefense.Editor
{
    [InitializeOnLoad]
    public static class TowerDefenseSetupRunner
    {
        const string FlagPath = "Assets/TowerDefenseAssetGenerator/Generated/.run-setup";
        static bool setupRunning;

        static TowerDefenseSetupRunner()
        {
            EditorApplication.update += PollForPendingSetup;
        }

        [MenuItem("Tower Defense/Run Full Setup (Build + Level 01)")]
        public static void RunFullSetup()
        {
            RunSetupInternal(showDialog: true);
        }

        static void PollForPendingSetup()
        {
            if (setupRunning || !File.Exists(FlagPath))
            {
                return;
            }

            setupRunning = true;
            EditorApplication.update -= PollForPendingSetup;
            File.Delete(FlagPath);
            RunSetupInternal(showDialog: true);
            setupRunning = false;
            EditorApplication.update += PollForPendingSetup;
        }

        static void RunSetupInternal(bool showDialog)
        {
            EditorUtility.DisplayProgressBar("Tower Defense Setup", "Building generated assets...", 0.2f);
            try
            {
                TowerDefenseAssetBuilder.BuildAll();
                EditorUtility.DisplayProgressBar("Tower Defense Setup", "Creating Level 01 scene...", 0.7f);
                FirstLevelSceneBuilder.CreateLevel01Scene();

                if (showDialog && !Application.isBatchMode)
                {
                    EditorUtility.DisplayDialog(
                        "Tower Defense Setup Complete",
                        "Generated assets and Level01_ForestPath scene are ready.\n\nOpen Assets/Scenes/Level01_ForestPath.unity and press Play.",
                        "OK");
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }
    }
}
