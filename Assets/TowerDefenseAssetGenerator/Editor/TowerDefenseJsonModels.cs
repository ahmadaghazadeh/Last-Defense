using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LastDefense.TowerDefense.Editor
{
    [Serializable]
    public class PrefabDefinitionJson
    {
        public string prefabName;
        public string towerName;
        public int tier;
        public string tierName;
        public PrefabComponentsJson components;
        public PrefabAssetSlotsJson assetSlots;
    }

    [Serializable]
    public class PrefabComponentsJson
    {
        public PrefabBaseObjectJson baseObject;
        public PrefabTurretJson rotatingTurret;
        public PrefabPointJson attackPoint;
        public PrefabSpawnPointJson projectileSpawnPoint;
        public PrefabStatsJson towerStatsComponent;
        public PrefabUpgradeJson upgradeComponent;
        public PrefabAbilityJson abilityComponent;
    }

    [Serializable]
    public class PrefabBaseObjectJson
    {
        public string name;
        public string type;
        public float radius;
    }

    [Serializable]
    public class PrefabTurretJson
    {
        public string name;
        public bool rotatesTowardTarget;
    }

    [Serializable]
    public class PrefabPointJson
    {
        public string name;
        public float[] localPosition;
    }

    [Serializable]
    public class PrefabSpawnPointJson
    {
        public string name;
        public float[] localPosition;
        public string projectile;
    }

    [Serializable]
    public class PrefabStatsJson
    {
        public string role;
        public string attackType;
        public float damage;
        public float range;
        public float attackSpeed;
    }

    [Serializable]
    public class PrefabUpgradeJson
    {
        public int level;
        public int maxLevel;
        public string nextUpgrade;
        public string upgradePath;
    }

    [Serializable]
    public class PrefabAbilityJson
    {
        public string ability;
        public float cooldown;
        public string effect;
    }

    [Serializable]
    public class PrefabAssetSlotsJson
    {
        public string baseSprite;
        public string turretSprite;
        public string projectilePrefab;
        public string vfxDefinition;
    }

    [Serializable]
    public class UpgradeFileJson
    {
        public string tower;
        public string upgradeRule;
        public UpgradeLevelJson[] levels;
    }

    [Serializable]
    public class UpgradeLevelJson
    {
        public int level;
        public float powerMultiplier;
        public string visualChanges;
        public string projectileChanges;
        public string effectChanges;
        public string abilityImprovement;
    }

    [Serializable]
    public class VfxFileJson
    {
        public string tower;
        public VfxPromptJson projectile;
        public VfxPromptJson hitEffect;
        public VfxPromptJson upgradeEffect;
        public VfxPromptJson abilityEffect;
    }

    [Serializable]
    public class VfxPromptJson
    {
        public string prompt;
    }

    [Serializable]
    public class AbilityDefinitionJson
    {
        public string towerId;
        public string abilityName;
        public float cooldown;
        public float radius;
        public float damage;
        public string description;
        public string effect;
        public string implementationType;
    }

    [Serializable]
    public class BuildReportJson
    {
        public string generatedAtUtc;
        public string sourceRoot;
        public int towerCount;
        public int prefabCount;
        public int scriptableObjectCount;
        public int projectilePrefabCount;
        public int vfxPrefabCount;
        public int animationControllerCount;
        public int videoReferenceCount;
        public string[] warnings = Array.Empty<string>();
        public string[] errors = Array.Empty<string>();
        public string[] missingImages = Array.Empty<string>();
        public string[] missingPrompts = Array.Empty<string>();
        public string[] missingAbilities = Array.Empty<string>();
        public string[] missingUpgrades = Array.Empty<string>();
        public string[] missingVfx = Array.Empty<string>();
    }

    public static class BuildReportWriter
    {
        public static void AddWarning(BuildReportJson report, string message)
        {
            report.warnings = Append(report.warnings, message);
        }

        public static void AddError(BuildReportJson report, string message)
        {
            report.errors = Append(report.errors, message);
        }

        public static void AddMissingImage(BuildReportJson report, string message)
        {
            report.missingImages = Append(report.missingImages, message);
        }

        public static void AddMissingPrompt(BuildReportJson report, string message)
        {
            report.missingPrompts = Append(report.missingPrompts, message);
        }

        public static void AddMissingAbility(BuildReportJson report, string message)
        {
            report.missingAbilities = Append(report.missingAbilities, message);
        }

        public static void AddMissingUpgrade(BuildReportJson report, string message)
        {
            report.missingUpgrades = Append(report.missingUpgrades, message);
        }

        public static void AddMissingVfx(BuildReportJson report, string message)
        {
            report.missingVfx = Append(report.missingVfx, message);
        }

        static string[] Append(string[] source, string value)
        {
            var next = new string[source.Length + 1];
            Array.Copy(source, next, source.Length);
            next[^1] = value;
            return next;
        }
    }

    public static class TowerDefenseJsonUtility
    {
        public static T FromJson<T>(string json) where T : class
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            return JsonUtility.FromJson<T>(json);
        }

        public static string ToJson(object value, bool prettyPrint = true)
        {
            return JsonUtility.ToJson(value, prettyPrint);
        }
    }
}
