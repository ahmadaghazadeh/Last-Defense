using UnityEngine;

namespace LastDefense.TowerDefense
{
    [DisallowMultipleComponent]
    public class Projectile : MonoBehaviour
    {
        [SerializeField] float speed = 12f;
        [SerializeField] float lifetime = 4f;

        Transform target;
        float damage;
        string attackType;
        float lifeTimer;

        public void Initialize(Transform newTarget, float projectileDamage, string newAttackType)
        {
            target = newTarget;
            damage = projectileDamage;
            attackType = newAttackType;
            lifeTimer = lifetime;
        }

        void Update()
        {
            lifeTimer -= Time.deltaTime;
            if (lifeTimer <= 0f)
            {
                Destroy(gameObject);
                return;
            }

            if (target == null)
            {
                Destroy(gameObject);
                return;
            }

            var direction = (target.position - transform.position).normalized;
            transform.position += direction * (speed * Time.deltaTime);
            transform.right = direction;

            if (Vector2.Distance(transform.position, target.position) < 0.2f)
            {
                ApplyHit();
                Destroy(gameObject);
            }
        }

        void ApplyHit()
        {
            if (target != null && target.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.TakeDamage(damage, attackType);
            }
        }
    }

    public interface IDamageable
    {
        void TakeDamage(float amount, string attackType);
    }
}
