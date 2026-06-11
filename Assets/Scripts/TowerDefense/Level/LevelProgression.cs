using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastDefense.TowerDefense
{
    public static class LevelProgression
    {
        public static bool TryLoadNextLevel(LevelDefinition currentLevel)
        {
            if (currentLevel == null || string.IsNullOrWhiteSpace(currentLevel.nextLevelScene))
            {
                return false;
            }

            var sceneName = currentLevel.nextLevelScene.Trim();
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogWarning($"Next level scene '{sceneName}' is not in the build settings.");
                return false;
            }

            SceneManager.LoadScene(sceneName);
            return true;
        }
    }
}
