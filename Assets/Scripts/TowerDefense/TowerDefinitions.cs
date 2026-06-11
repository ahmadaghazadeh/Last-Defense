using System;
using System.Collections.Generic;

namespace LastDefense.TowerDefense
{
    public static class TowerDefinitions
    {
        public static readonly IReadOnlyList<TowerDefinition> All = new List<TowerDefinition>
        {
            new("RangerTower", "Ranger", "Rain of Arrows", typeof(Abilities.RainOfArrowsAbility), "ArrowProjectile"),
            new("CannonFortress", "Cannon", "Earthshaker Blast", typeof(Abilities.EarthquakeBlastAbility), "CannonballProjectile"),
            new("ArcaneTower", "Arcane", "Arcane Storm", typeof(Abilities.ArcaneStormAbility), "ArcaneBoltProjectile"),
            new("FrostTower", "Frost", "Frozen Domain", typeof(Abilities.FrozenDomainAbility), "IceShardProjectile"),
            new("InfernoTower", "Inferno", "Meteor Rain", typeof(Abilities.MeteorRainAbility), "FireBeamProjectile"),
            new("VenomTower", "Venom", "Toxic Cloud", typeof(Abilities.ToxicCloudAbility), "PoisonDartProjectile"),
            new("ThunderTower", "Thunder", "Storm Chain", typeof(Abilities.StormChainAbility), "LightningBoltProjectile"),
            new("SniperTower", "Sniper", "Deadeye Mode", typeof(Abilities.DeadeyeAbility), "SniperBulletProjectile")
        };

        public static bool TryGet(string towerKey, out TowerDefinition definition)
        {
            foreach (var entry in All)
            {
                if (entry.Key == towerKey)
                {
                    definition = entry;
                    return true;
                }
            }

            definition = default;
            return false;
        }
    }

    public readonly struct TowerDefinition
    {
        public TowerDefinition(string key, string folderName, string abilityName, Type abilityType, string projectileName)
        {
            Key = key;
            FolderName = folderName;
            AbilityName = abilityName;
            AbilityType = abilityType;
            ProjectileName = projectileName;
        }

        public string Key { get; }
        public string FolderName { get; }
        public string AbilityName { get; }
        public Type AbilityType { get; }
        public string ProjectileName { get; }
    }
}
