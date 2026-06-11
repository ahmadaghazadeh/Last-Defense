using System;
using UnityEngine;

namespace LastDefense.TowerDefense
{
    [CreateAssetMenu(fileName = "LevelDefinition", menuName = "Tower Defense/Level Definition")]
    public class LevelDefinition : ScriptableObject
    {
        public string levelId = "Level01";
        public string displayName = "Forest Path";
        public string nextLevelScene;
        public Sprite backgroundSprite;
        public float mapWidth = 16.72f;
        public float mapHeight = 9.41f;
        public float cameraPadding = 0.25f;

        [Header("Path")]
        public Vector2[] pathWaypointsNormalized = Array.Empty<Vector2>();
        public Vector2 spawnPointNormalized = new(0.1f, 0.88f);
        public Vector2 exitPointNormalized = new(0.95f, 0.88f);

        [Header("Build Pads")]
        public Vector2[] buildSlotPositionsNormalized = Array.Empty<Vector2>();
        public float buildSlotRadius = 0.36f;

        [Header("Economy")]
        public int startingGold = 250;
        public int startingLives = 10;

        [Header("Waves")]
        [SerializeField] TextAsset waveConfigJson;

        [NonSerialized] LevelWaveConfigData cachedWaveConfig;

        LevelWaveConfigData WaveConfig
        {
            get
            {
                if (cachedWaveConfig != null && cachedWaveConfig.TotalWaveCount > 0)
                {
                    return cachedWaveConfig;
                }

                cachedWaveConfig = LevelWaveConfigLoader.Load(waveConfigJson)
                        ?? LevelWaveConfigLoader.LoadForLevel(levelId);

                if (cachedWaveConfig == null)
                {
                    Debug.LogWarning($"No wave config found for level '{levelId}'.");
                    cachedWaveConfig = new LevelWaveConfigData { levelId = levelId };
                }

                return cachedWaveConfig;
            }
        }

        public int TotalWaveCount => WaveConfig.TotalWaveCount;

        public WaveDefinition GetWave(int waveIndex) => WaveConfig.GetWave(waveIndex);

        public void AssignWaveConfig(TextAsset jsonAsset)
        {
            waveConfigJson = jsonAsset;
            InvalidateWaveCache();
        }

        public void InvalidateWaveCache()
        {
            cachedWaveConfig = null;
        }

        public Vector2 ToWorld(Vector2 normalized)
        {
            return new Vector2(
                (normalized.x * mapWidth) - (mapWidth * 0.5f),
                (normalized.y * mapHeight) - (mapHeight * 0.5f));
        }

        public Vector3 ToWorld3(Vector2 normalized, float z = 0f)
        {
            var world = ToWorld(normalized);
            return new Vector3(world.x, world.y, z);
        }
    }

    [Serializable]
    public struct WaveDefinition
    {
        public int waveNumber;
        public int enemyCount;
        public float spawnInterval;
        public float enemyHealth;
        public float enemySpeed;
        public string enemyType;
        public int killBounty;

        public bool IsBoss => string.Equals(enemyType, "boss", StringComparison.OrdinalIgnoreCase);
    }
}
