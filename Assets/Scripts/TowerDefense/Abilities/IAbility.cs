using UnityEngine;

namespace LastDefense.TowerDefense
{
    public interface IAbility
    {
        string AbilityId { get; }
        AbilityData Data { get; }
        bool IsReady { get; }
        void Initialize(TowerController tower, AbilityData abilityData);
        bool TryActivate();
        void Tick(float deltaTime);
    }

    public abstract class AbilityBase : MonoBehaviour, IAbility
    {
        protected TowerController Tower;
        protected AbilityData AbilityData;
        float cooldownRemaining;

        public string AbilityId => AbilityData != null ? AbilityData.abilityId : string.Empty;
        public AbilityData Data => AbilityData;
        public bool IsReady => cooldownRemaining <= 0f;

        public virtual void Initialize(TowerController tower, AbilityData abilityData)
        {
            Tower = tower;
            AbilityData = abilityData;
            cooldownRemaining = 0f;
        }

        public bool TryActivate()
        {
            if (!IsReady || AbilityData == null)
            {
                return false;
            }

            if (!ExecuteAbility())
            {
                return false;
            }

            cooldownRemaining = AbilityData.cooldown;
            Tower?.PlayAbilityCastAnimation();
            SpawnAbilityVfx();
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (cooldownRemaining > 0f)
            {
                cooldownRemaining -= deltaTime;
            }
        }

        protected abstract bool ExecuteAbility();

        protected virtual void SpawnAbilityVfx()
        {
            if (AbilityData?.vfxPrefab == null || Tower == null)
            {
                return;
            }

            var anchor = Tower.AbilityAnchor != null ? Tower.AbilityAnchor : Tower.transform;
            Instantiate(AbilityData.vfxPrefab, anchor.position, Quaternion.identity);
        }
    }
}
