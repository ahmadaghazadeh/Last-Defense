using UnityEngine;

namespace LastDefense.TowerDefense
{
    [DisallowMultipleComponent]
    public class ProjectileSpawner : MonoBehaviour
    {
        [SerializeField] Transform firePoint;

        TowerStats stats;

        void Awake()
        {
            stats = GetComponent<TowerStats>();
        }

        public void SetFirePoint(Transform point)
        {
            firePoint = point;
        }

        public void FireAt(Transform target)
        {
            if (target == null || stats?.Data?.projectilePrefab == null || firePoint == null)
            {
                return;
            }

            var direction = (target.position - firePoint.position).normalized;
            var rotation = direction.sqrMagnitude > 0.001f
                ? Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg)
                : firePoint.rotation;

            var projectileObject = Instantiate(stats.Data.projectilePrefab, firePoint.position, rotation);
            if (projectileObject.TryGetComponent<Projectile>(out var projectile))
            {
                projectile.Initialize(target, stats.Damage, stats.Data.attackType);
            }
        }
    }
}
