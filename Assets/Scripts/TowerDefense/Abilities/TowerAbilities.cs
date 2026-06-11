using UnityEngine;

namespace LastDefense.TowerDefense.Abilities
{
    public static class AbilityCombatUtility
    {
        public static void DealAreaDamage(Vector3 center, float radius, float damage, string attackType, LayerMask mask)
        {
            var hits = Physics2D.OverlapCircleAll(center, radius, mask);
            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<IDamageable>(out var damageable))
                {
                    damageable.TakeDamage(damage, attackType);
                }
            }
        }
    }

    public class RainOfArrowsAbility : AbilityBase
    {
        protected override bool ExecuteAbility()
        {
            AbilityCombatUtility.DealAreaDamage(
                Tower.transform.position,
                AbilityData.radius,
                AbilityData.damage,
                "Arrow",
                ~0);
            return true;
        }
    }

    public class EarthquakeBlastAbility : AbilityBase
    {
        protected override bool ExecuteAbility()
        {
            AbilityCombatUtility.DealAreaDamage(
                Tower.transform.position,
                AbilityData.radius,
                AbilityData.damage,
                "Explosive Cannonball",
                ~0);
            return true;
        }
    }

    public class ArcaneStormAbility : AbilityBase
    {
        protected override bool ExecuteAbility()
        {
            AbilityCombatUtility.DealAreaDamage(
                Tower.transform.position,
                AbilityData.radius,
                AbilityData.damage,
                "Arcane Bolt",
                ~0);
            return true;
        }
    }

    public class FrozenDomainAbility : AbilityBase
    {
        protected override bool ExecuteAbility()
        {
            AbilityCombatUtility.DealAreaDamage(
                Tower.transform.position,
                AbilityData.radius,
                AbilityData.damage,
                "Ice Shard",
                ~0);
            return true;
        }
    }

    public class MeteorRainAbility : AbilityBase
    {
        protected override bool ExecuteAbility()
        {
            AbilityCombatUtility.DealAreaDamage(
                Tower.transform.position,
                AbilityData.radius,
                AbilityData.damage * 1.5f,
                "Fire Beam",
                ~0);
            return true;
        }
    }

    public class ToxicCloudAbility : AbilityBase
    {
        protected override bool ExecuteAbility()
        {
            AbilityCombatUtility.DealAreaDamage(
                Tower.transform.position,
                AbilityData.radius,
                AbilityData.damage,
                "Poison Dart",
                ~0);
            return true;
        }
    }

    public class StormChainAbility : AbilityBase
    {
        protected override bool ExecuteAbility()
        {
            var finder = Tower.GetComponent<TargetFinder>();
            var target = finder != null ? finder.CurrentTarget : null;
            if (target == null)
            {
                return false;
            }

            if (target.TryGetComponent<IDamageable>(out var primary))
            {
                primary.TakeDamage(AbilityData.damage, "Lightning Bolt");
            }

            var hits = Physics2D.OverlapCircleAll(target.position, AbilityData.radius, ~0);
            var chains = 0;
            foreach (var hit in hits)
            {
                if (hit.transform == target || chains >= 3)
                {
                    continue;
                }

                if (hit.TryGetComponent<IDamageable>(out var chained))
                {
                    chained.TakeDamage(AbilityData.damage * 0.65f, "Lightning Bolt");
                    chains++;
                }
            }

            return true;
        }
    }

    public class DeadeyeAbility : AbilityBase
    {
        protected override bool ExecuteAbility()
        {
            var finder = Tower.GetComponent<TargetFinder>();
            var target = finder != null ? finder.CurrentTarget : null;
            if (target == null)
            {
                return false;
            }

            if (target.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.TakeDamage(AbilityData.damage * 2.5f, "Precision Shot");
            }

            return true;
        }
    }
}
