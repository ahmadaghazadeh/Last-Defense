using UnityEngine;

namespace LastDefense.TowerDefense
{
    public static class LevelEconomy
    {
        /// <summary>
        /// Recommends starting gold for a level with no kill rewards yet.
        /// Targets enough towers to cover ~25% of build pads before wave 1, plus a small buffer.
        /// </summary>
        public static int RecommendStartingGold(int buildSlotCount, int defaultTowerCost, int minimumOpeningTowers = 3)
        {
            var openingTowers = Mathf.Max(minimumOpeningTowers, Mathf.CeilToInt(buildSlotCount * 0.27f));
            var reserve = Mathf.Max(25, Mathf.RoundToInt(defaultTowerCost * 0.3f));
            return defaultTowerCost * openingTowers + reserve;
        }

        public static int RecommendStartingGold(LevelDefinition level, int defaultTowerCost, int minimumOpeningTowers = 3)
        {
            var slotCount = level?.buildSlotPositionsNormalized?.Length ?? 0;
            if (slotCount <= 0)
            {
                slotCount = 15;
            }

            return RecommendStartingGold(slotCount, defaultTowerCost, minimumOpeningTowers);
        }

        public static int RecommendKillBounty(float enemyHealth, bool isBoss)
        {
            if (isBoss)
            {
                return Mathf.Max(75, Mathf.RoundToInt(enemyHealth * 0.2f));
            }

            return Mathf.Max(5, Mathf.RoundToInt(enemyHealth * 0.25f));
        }
    }
}
