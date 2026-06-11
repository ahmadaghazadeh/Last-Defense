using UnityEngine;

namespace LastDefense.TowerDefense
{
    [CreateAssetMenu(fileName = "UpgradeData", menuName = "Tower Defense/Upgrade Data")]
    public class UpgradeData : ScriptableObject
    {
        public string towerId;
        public int upgradeLevel = 1;
        public string upgradeName;
        public float damageIncrease;
        public float rangeIncrease;
        public float fireRateIncrease;
        public float powerMultiplier = 1f;
        public TowerData visualUpgradeReference;
        public GameObject upgradeVfxPrefab;
        [TextArea(2, 3)]
        public string visualDescription;
    }
}
