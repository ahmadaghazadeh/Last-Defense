using System;
using UnityEngine;

namespace LastDefense.TowerDefense
{
    [Serializable]
    public class WaveRecordData
    {
        public int waveNumber;
        public int enemyCount;
        public float spawnInterval;
        public float enemyHealth;
        public float enemySpeed;
        public string enemyType;
        public int killBounty;

        public bool IsBoss => string.Equals(enemyType, "boss", StringComparison.OrdinalIgnoreCase);

        public WaveDefinition ToDefinition()
        {
            var resolvedEnemyType = string.IsNullOrWhiteSpace(enemyType) ? "normal" : enemyType;
            var isBoss = string.Equals(resolvedEnemyType, "boss", StringComparison.OrdinalIgnoreCase);
            var bounty = killBounty > 0
                    ? killBounty
                    : LevelEconomy.RecommendKillBounty(enemyHealth, isBoss);

            return new WaveDefinition
            {
                waveNumber = waveNumber,
                enemyCount = enemyCount,
                spawnInterval = spawnInterval,
                enemyHealth = enemyHealth,
                enemySpeed = enemySpeed,
                enemyType = resolvedEnemyType,
                killBounty = bounty,
            };
        }
    }

    [Serializable]
    public class LevelWaveConfigData
    {
        public string levelId;
        public WaveRecordData[] waves;

        public int TotalWaveCount => waves != null ? waves.Length : 0;

        public WaveDefinition GetWave(int waveIndex)
        {
            if (waves == null || waveIndex < 0 || waveIndex >= waves.Length || waves[waveIndex] == null)
            {
                return default;
            }

            return waves[waveIndex].ToDefinition();
        }
    }

    public static class LevelWaveConfigLoader
    {
        public static LevelWaveConfigData Load(TextAsset jsonAsset)
        {
            if (jsonAsset == null || string.IsNullOrWhiteSpace(jsonAsset.text))
            {
                return null;
            }

            var config = JsonUtility.FromJson<LevelWaveConfigData>(jsonAsset.text);
            if (config == null || config.TotalWaveCount == 0)
            {
                Debug.LogWarning($"Wave config '{jsonAsset.name}' loaded 0 waves. Check JSON format.");
                return null;
            }

            return config;
        }

        public static LevelWaveConfigData LoadForLevel(string levelId)
        {
            if (string.IsNullOrWhiteSpace(levelId))
            {
                return null;
            }

            var resourcePath = $"Levels/{levelId}_Waves";
            return Load(Resources.Load<TextAsset>(resourcePath));
        }
    }
}
