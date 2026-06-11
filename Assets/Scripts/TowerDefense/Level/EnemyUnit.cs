using System;
using UnityEngine;

namespace LastDefense.TowerDefense
{
    [DisallowMultipleComponent]
    public class EnemyUnit : MonoBehaviour, IDamageable
    {
        [SerializeField] float maxHealth = 30f;
        [SerializeField] float currentHealth = 30f;

        int killBounty;

        public float CurrentHealth => currentHealth;
        public int KillBounty => killBounty;
        public event Action<int> Killed;

        public void Initialize(float health, int bounty)
        {
            maxHealth = health;
            currentHealth = health;
            killBounty = Mathf.Max(0, bounty);
        }

        public void TakeDamage(float amount, string attackType)
        {
            currentHealth -= amount;
            if (currentHealth <= 0f)
            {
                Killed?.Invoke(killBounty);
                Destroy(gameObject);
            }
        }
    }
}
