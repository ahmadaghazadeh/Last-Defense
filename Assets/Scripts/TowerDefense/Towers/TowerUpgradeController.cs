using UnityEngine;

namespace LastDefense.TowerDefense
{
    [DisallowMultipleComponent]
    public class TowerUpgradeController : MonoBehaviour
    {
        [SerializeField] TowerStats stats;
        [SerializeField] UpgradeData currentUpgrade;
        [SerializeField] Transform upgradeAnchor;

        public UpgradeData CurrentUpgrade => currentUpgrade;
        public Transform UpgradeAnchor => upgradeAnchor;

        public void Initialize(TowerStats towerStats, UpgradeData upgradeData, Transform anchor)
        {
            stats = towerStats;
            currentUpgrade = upgradeData;
            upgradeAnchor = anchor;
        }

        public bool CanUpgrade => currentUpgrade != null && currentUpgrade.visualUpgradeReference != null;

        public TowerData GetNextTowerData()
        {
            return currentUpgrade != null ? currentUpgrade.visualUpgradeReference : null;
        }
    }
}
