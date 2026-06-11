using UnityEngine;

namespace LastDefense.TowerDefense
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TowerStats))]
    [RequireComponent(typeof(TargetFinder))]
    [RequireComponent(typeof(ProjectileSpawner))]
    [RequireComponent(typeof(TowerUpgradeController))]
    [RequireComponent(typeof(TowerAbilityController))]
    public class TowerController : MonoBehaviour
    {
        static readonly int AttackTrigger = Animator.StringToHash("Attack");
        static readonly int UpgradeTrigger = Animator.StringToHash("Upgrade");
        static readonly int AbilityCastTrigger = Animator.StringToHash("AbilityCast");

        [SerializeField] Transform turret;
        [SerializeField] Transform firePoint;
        [SerializeField] Transform rangeIndicator;
        [SerializeField] Transform upgradeAnchor;
        [SerializeField] Transform abilityAnchor;
        [SerializeField] SpriteRenderer baseRenderer;
        [SerializeField] SpriteRenderer turretRenderer;
        [SerializeField] Animator animator;

        TowerStats stats;
        TargetFinder targetFinder;
        ProjectileSpawner projectileSpawner;
        float fireCooldown;

        public Transform Turret => turret;
        public Transform FirePoint => firePoint;
        public Transform RangeIndicator => rangeIndicator;
        public Transform UpgradeAnchor => upgradeAnchor;
        public Transform AbilityAnchor => abilityAnchor;

        void Awake()
        {
            stats = GetComponent<TowerStats>();
            targetFinder = GetComponent<TargetFinder>();
            projectileSpawner = GetComponent<ProjectileSpawner>();
        }

        void Start()
        {
            SetRangeIndicatorVisible(false);
        }

        public void Configure(
            TowerData data,
            Transform turretTransform,
            Transform firePointTransform,
            Transform rangeIndicatorTransform,
            Transform upgradeAnchorTransform,
            Transform abilityAnchorTransform,
            SpriteRenderer baseSpriteRenderer,
            SpriteRenderer turretSpriteRenderer,
            Animator towerAnimator)
        {
            stats ??= GetComponent<TowerStats>();
            targetFinder ??= GetComponent<TargetFinder>();
            projectileSpawner ??= GetComponent<ProjectileSpawner>();

            turret = turretTransform;
            firePoint = firePointTransform;
            rangeIndicator = rangeIndicatorTransform;
            upgradeAnchor = upgradeAnchorTransform;
            abilityAnchor = abilityAnchorTransform;
            baseRenderer = baseSpriteRenderer;
            turretRenderer = turretSpriteRenderer;
            animator = towerAnimator;

            if (data == null || stats == null)
            {
                return;
            }

            stats.Initialize(data);
            projectileSpawner?.SetFirePoint(firePoint);
            targetFinder?.Configure(data.range);

            if (baseRenderer != null && data.baseSprite != null)
            {
                baseRenderer.sprite = data.baseSprite;
            }

            if (turretRenderer != null && data.turretSprite != null)
            {
                turretRenderer.sprite = data.turretSprite;
            }

            UpdateRangeIndicator(data.range);
            SetRangeIndicatorVisible(false);
        }

        void Update()
        {
            if (stats?.Data == null)
            {
                return;
            }

            var target = targetFinder.CurrentTarget;
            if (target != null && turret != null)
            {
                var direction = target.position - turret.position;
                var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
                turret.rotation = Quaternion.Euler(0f, 0f, angle);
            }

            fireCooldown -= Time.deltaTime;
            if (target != null && fireCooldown <= 0f)
            {
                fireCooldown = stats.FireRate > 0f ? 1f / stats.FireRate : 1f;
                projectileSpawner.FireAt(target);
                PlayAttackAnimation();
            }
        }

        void UpdateRangeIndicator(float range)
        {
            if (rangeIndicator == null)
            {
                return;
            }

            rangeIndicator.localScale = Vector3.one * (range * 2f);

            var renderer = rangeIndicator.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                TowerVisuals.EnsureRangeRing(renderer);
            }
        }

        public void SetRangeIndicatorVisible(bool visible)
        {
            if (rangeIndicator == null)
            {
                return;
            }

            var renderer = rangeIndicator.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                return;
            }

            TowerVisuals.EnsureRangeRing(renderer);
            renderer.enabled = visible;
        }

        public void PlayAttackAnimation()
        {
            TryPlayTrigger(AttackTrigger, "Attack");
        }

        public void PlayUpgradeAnimation()
        {
            TryPlayTrigger(UpgradeTrigger, "Upgrade");
        }

        public void PlayAbilityCastAnimation()
        {
            TryPlayTrigger(AbilityCastTrigger, "AbilityCast");
        }

        void TryPlayTrigger(int triggerHash, string stateName)
        {
            if (animator == null)
            {
                return;
            }

            if (HasTriggerParameter(triggerHash))
            {
                animator.SetTrigger(triggerHash);
                return;
            }

            if (animator.HasState(0, Animator.StringToHash(stateName)))
            {
                animator.CrossFade(stateName, 0.05f, 0, 0f);
            }
        }

        bool HasTriggerParameter(int triggerHash)
        {
            if (animator.parameters == null)
            {
                return false;
            }

            foreach (var parameter in animator.parameters)
            {
                if (parameter.nameHash == triggerHash &&
                    parameter.type == AnimatorControllerParameterType.Trigger)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
