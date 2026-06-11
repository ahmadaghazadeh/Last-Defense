using UnityEngine;

namespace LastDefense.TowerDefense
{
    [DisallowMultipleComponent]
    public class TowerStats : MonoBehaviour
    {
        [SerializeField] TowerData data;

        public TowerData Data => data;
        public float Damage => data != null ? data.damage : 0f;
        public float Range => data != null ? data.range : 0f;
        public float FireRate => data != null ? data.fireRate : 0f;
        public int Cost => data != null ? data.cost : 0;

        public void Initialize(TowerData towerData)
        {
            data = towerData;
        }
    }
}
