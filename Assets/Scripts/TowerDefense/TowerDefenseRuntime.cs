using UnityEngine;

namespace LastDefense.TowerDefense
{
    public class TowerDefenseRuntime : MonoBehaviour
    {
        [SerializeField] TowerCatalog catalog;

        public TowerCatalog Catalog => catalog;

        public void Configure(TowerCatalog towerCatalog)
        {
            catalog = towerCatalog;
        }

        public TowerData GetTowerData(string towerId, int tier)
        {
            if (catalog == null)
            {
                catalog = Resources.Load<TowerCatalog>("TowerCatalog");
            }

            if (catalog == null)
            {
                return null;
            }

            foreach (var tower in catalog.towers)
            {
                if (tower.towerId == towerId && tower.tier == tier)
                {
                    return tower;
                }
            }

            return null;
        }

        public GameObject SpawnTower(string towerId, int tier, Vector3 position)
        {
            var data = GetTowerData(towerId, tier);
            if (data == null || data.towerPrefab == null)
            {
                return null;
            }

            return Instantiate(data.towerPrefab, position, Quaternion.identity);
        }
    }
}
