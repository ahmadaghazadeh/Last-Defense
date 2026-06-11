using System.Linq;
using UnityEngine;

namespace LastDefense.TowerDefense
{
    [DisallowMultipleComponent]
    public class TowerAbilityController : MonoBehaviour
    {
        [SerializeField] AbilityData abilityData;
        IAbility ability;

        public AbilityData AbilityData => abilityData;
        public IAbility Ability => ability;

        public void SetAbilityData(AbilityData data)
        {
            abilityData = data;
        }

        void Awake()
        {
            if (ability == null && abilityData != null)
            {
                Initialize(abilityData);
            }
        }

        public void Initialize(AbilityData data)
        {
            abilityData = data;
            if (data == null || string.IsNullOrWhiteSpace(data.implementationType))
            {
                return;
            }

            var type = System.Type.GetType(data.implementationType);
            if (type == null)
            {
                var typeName = data.implementationType.Split(',')[0];
                type = System.AppDomain.CurrentDomain.GetAssemblies()
                    .SelectMany(assembly => assembly.GetTypes())
                    .FirstOrDefault(candidate => candidate.FullName == typeName || candidate.Name == typeName);
            }

            ability = gameObject.AddComponent(type) as IAbility;
            ability?.Initialize(GetComponent<TowerController>(), data);
        }

        void Update()
        {
            ability?.Tick(Time.deltaTime);
        }

        public bool TryActivateAbility()
        {
            return ability != null && ability.TryActivate();
        }
    }
}
