using UnityEngine;

namespace LastDefense.TowerDefense
{
    [CreateAssetMenu(fileName = "AbilityData", menuName = "Tower Defense/Ability Data")]
    public class AbilityData : ScriptableObject
    {
        public string abilityId;
        public string displayName;
        public float cooldown = 20f;
        public float radius = 3f;
        public float damage = 25f;
        [TextArea(2, 4)]
        public string description;
        public GameObject vfxPrefab;
        public string implementationType;
    }
}
