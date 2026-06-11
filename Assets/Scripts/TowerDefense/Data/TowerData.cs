using System.Collections.Generic;
using UnityEngine;

namespace LastDefense.TowerDefense
{
    [CreateAssetMenu(fileName = "TowerData", menuName = "Tower Defense/Tower Data")]
    public class TowerData : ScriptableObject
    {
        public string towerId;
        public string displayName;
        public string role;
        public string attackType;
        public int tier = 1;
        public string tierName;

        public float damage = 10f;
        public float range = 5f;
        public float fireRate = 1f;
        public int cost = 100;

        public UpgradeData[] upgradeLevels;
        public AbilityData ability;

        public GameObject towerPrefab;
        public GameObject projectilePrefab;
        public Sprite baseSprite;
        public Sprite turretSprite;
    }

    [CreateAssetMenu(fileName = "TowerCatalog", menuName = "Tower Defense/Tower Catalog")]
    public class TowerCatalog : ScriptableObject
    {
        public List<TowerData> towers = new();
    }
}
