using UnityEngine;

namespace LastDefense.TowerDefense
{
    [CreateAssetMenu(fileName = "VfxDefinition", menuName = "Tower Defense/VFX Definition")]
    public class VfxDefinitionData : ScriptableObject
    {
        public string towerId;
        public GameObject projectileVfxPrefab;
        public GameObject impactVfxPrefab;
        public GameObject abilityVfxPrefab;
        public GameObject upgradeVfxPrefab;
    }
}
