using UnityEngine;

namespace LastDefense.TowerDefense
{
    [DisallowMultipleComponent]
    public class TargetFinder : MonoBehaviour
    {
        [SerializeField] LayerMask enemyMask;
        [SerializeField] float scanInterval = 0.15f;

        float scanTimer;
        Transform currentTarget;

        public Transform CurrentTarget => currentTarget;

        void Awake()
        {
            if (enemyMask.value == 0)
            {
                enemyMask = GameLayers.EnemyMask;
            }
        }

        public void Configure(float range)
        {
            Scan(range);
        }

        void Update()
        {
            var stats = GetComponent<TowerStats>();
            if (stats == null || stats.Data == null)
            {
                return;
            }

            scanTimer -= Time.deltaTime;
            if (scanTimer <= 0f)
            {
                scanTimer = scanInterval;
                Scan(stats.Range);
            }
        }

        void Scan(float range)
        {
            var hits = Physics2D.OverlapCircleAll(transform.position, range, enemyMask);
            Transform best = null;
            var bestDistance = float.MaxValue;

            foreach (var hit in hits)
            {
                if (hit.transform == transform)
                {
                    continue;
                }

                var distance = Vector2.Distance(transform.position, hit.transform.position);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = hit.transform;
                }
            }

            currentTarget = best;
        }
    }
}
