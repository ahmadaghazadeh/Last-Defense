using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LastDefense.TowerDefense;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Video;

namespace LastDefense.TowerDefense.Editor
{
    public static class TowerDefenseAssetBuilder
    {
        const string GeneratorRoot = "Assets/TowerDefenseAssetGenerator";
        const string LegacyGeneratedRoot = "Assets/Generated/TowerDefenseAssetGenerator";

        static readonly string[] RequiredFolders =
        {
            "Assets/Art/Towers",
            "Assets/Art/VFX",
            "Assets/Art/Materials",
            "Assets/Art/Sprites",
            "Assets/Art/Videos",
            "Assets/Prefabs/Towers",
            "Assets/Prefabs/Projectiles",
            "Assets/Prefabs/VFX",
            "Assets/ScriptableObjects/Towers",
            "Assets/ScriptableObjects/Upgrades",
            "Assets/ScriptableObjects/Abilities",
            "Assets/Animations",
            "Assets/Resources",
            "Assets/Editor"
        };

        [MenuItem("Tower Defense/Build All Generated Assets")]
        public static void BuildAllMenu()
        {
            BuildAll();
        }

        [MenuItem("Tower Defense/Fix Tower Animators")]
        public static void FixTowerAnimatorsMenu()
        {
            foreach (var tower in TowerDefinitions.All)
            {
                var controllerPath = $"Assets/Animations/{tower.Key}_Animator.controller";
                var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
                if (controller == null)
                {
                    continue;
                }

                EnsureAnimatorTriggers(controller);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("Tower animator triggers and transitions updated.");
        }

        public static void BuildAll()
        {
            var report = new BuildReportJson
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o")
            };

            try
            {
                EnsureFolderStructure();
                var generatedRoot = ResolveGeneratedRoot(report);
                report.sourceRoot = generatedRoot;

                AssetDatabase.StartAssetEditing();

                var context = new BuildContext(report, generatedRoot);
                ValidatePrompts(context);
                ImportTowerSprites(context);
                CreateSharedMaterials(context);
                CreateVfxPrefabs(context);
                CreateProjectilePrefabs(context);
                CreateAbilityDefinitions(context);
                CreateAnimatorControllers(context);
                CreateUpgradeDefinitions(context);
                LinkUpgradeVisualReferences(context);
                CreateTowerPrefabs(context);
                CreateVideoReferences(context);
                CreateTowerCatalog(context);

                report.towerCount = TowerDefinitions.All.Count;
                report.prefabCount = context.CreatedTowerPrefabs;
                report.scriptableObjectCount = context.CreatedScriptableObjects;
                report.projectilePrefabCount = context.CreatedProjectilePrefabs;
                report.vfxPrefabCount = context.CreatedVfxPrefabs;
                report.animationControllerCount = context.CreatedAnimatorControllers;
                report.videoReferenceCount = context.CreatedVideoReferences;
            }
            catch (Exception exception)
            {
                BuildReportWriter.AddError(report, exception.ToString());
                Debug.LogException(exception);
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }

            WriteBuildReport(report);
            Debug.Log($"Tower Defense asset build finished. Prefabs: {report.prefabCount}, Warnings: {report.warnings.Length}, Errors: {report.errors.Length}");
        }

        static string ResolveGeneratedRoot(BuildReportJson report)
        {
            var primary = $"{GeneratorRoot}/Generated";
            if (Directory.Exists(ToAbsolute(primary)))
            {
                return primary;
            }

            if (Directory.Exists(ToAbsolute(LegacyGeneratedRoot)))
            {
                BuildReportWriter.AddWarning(report, $"Using legacy generated root at {LegacyGeneratedRoot}.");
                return LegacyGeneratedRoot;
            }

            throw new DirectoryNotFoundException("Could not find generated content under TowerDefenseAssetGenerator/Generated or legacy Generated/TowerDefenseAssetGenerator.");
        }

        static void EnsureFolderStructure()
        {
            foreach (var folder in RequiredFolders)
            {
                EnsureFolder(folder);
            }

            foreach (var tower in TowerDefinitions.All)
            {
                EnsureFolder($"Assets/Art/Towers/{tower.FolderName}");
            }

            EnsureFolder($"{GeneratorRoot}/Generated/Abilities");
            EnsureFolder($"{GeneratorRoot}/Generated/Images");
        }

        static void ImportTowerSprites(BuildContext context)
        {
            foreach (var tower in TowerDefinitions.All)
            {
                for (var tier = 1; tier <= 4; tier++)
                {
                    var artFolder = $"Assets/Art/Towers/{tower.FolderName}/Tier{tier}";
                    EnsureFolder(artFolder);

                    var basePath = FindTowerImage(context, tower, tier, "base");
                    var turretPath = FindTowerImage(context, tower, tier, "turret");

                    context.SetSprite(tower.Key, tier, "base", ImportOrCreateSprite(basePath, $"{artFolder}/{tower.FolderName}_Tier{tier}_Base.png", context.Report));
                    context.SetSprite(tower.Key, tier, "turret", ImportOrCreateSprite(turretPath, $"{artFolder}/{tower.FolderName}_Tier{tier}_Turret.png", context.Report));
                }
            }
        }

        static string FindTowerImage(BuildContext context, TowerDefinition tower, int tier, string slot)
        {
            var imageRoot = $"{context.GeneratedRoot}/Images/{tower.FolderName}";
            var candidates = new[]
            {
                $"{imageRoot}/{tower.FolderName}_Tier{tier}_{slot}.png",
                $"{imageRoot}/{tower.Key}_Tier{tier}_{slot}.png",
                $"{imageRoot}/{tower.FolderName}_Tier{tier}.png",
                $"{imageRoot}/{tower.Key}_Tier{tier}.png",
                $"{context.GeneratedRoot}/Images/{tower.Key}/{tower.Key}_Tier{tier}.png",
                $"{context.GeneratedRoot}/Images/{tower.Key}/{tower.FolderName}_Tier{tier}.png"
            };

            foreach (var candidate in candidates)
            {
                if (File.Exists(ToAbsolute(candidate)))
                {
                    return candidate;
                }
            }

            BuildReportWriter.AddMissingImage(context.Report, $"{tower.Key} Tier{tier} {slot}");
            return null;
        }

        static Sprite ImportOrCreateSprite(string sourceAssetPath, string targetAssetPath, BuildReportJson report)
        {
            if (!string.IsNullOrEmpty(sourceAssetPath) && File.Exists(ToAbsolute(sourceAssetPath)))
            {
                if (!sourceAssetPath.Equals(targetAssetPath, StringComparison.OrdinalIgnoreCase))
                {
                    File.Copy(ToAbsolute(sourceAssetPath), ToAbsolute(targetAssetPath), true);
                    AssetDatabase.ImportAsset(targetAssetPath, ImportAssetOptions.ForceUpdate);
                }

                ConfigureSpriteImporter(targetAssetPath);
                return AssetDatabase.LoadAssetAtPath<Sprite>(targetAssetPath);
            }

            CreatePlaceholderTexture(targetAssetPath);
            ConfigureSpriteImporter(targetAssetPath);
            BuildReportWriter.AddWarning(report, $"Created placeholder sprite at {targetAssetPath}");
            return AssetDatabase.LoadAssetAtPath<Sprite>(targetAssetPath);
        }

        static void ConfigureSpriteImporter(string assetPath)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.spritePixelsPerUnit = 100;
            importer.SaveAndReimport();
        }

        static void CreatePlaceholderTexture(string assetPath)
        {
            EnsureFolder(Path.GetDirectoryName(assetPath)?.Replace("\\", "/"));
            var texture = new Texture2D(128, 128, TextureFormat.RGBA32, false);
            var fill = assetPath.Contains("Turret") ? new Color(0.85f, 0.75f, 0.35f, 1f) : new Color(0.35f, 0.55f, 0.85f, 1f);
            var pixels = Enumerable.Repeat(fill, 128 * 128).ToArray();
            texture.SetPixels(pixels);
            texture.Apply();
            File.WriteAllBytes(ToAbsolute(assetPath), texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
        }

        static void CreateSharedMaterials(BuildContext context)
        {
            var materialPath = "Assets/Art/Materials/TowerSprite.mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(materialPath) != null)
            {
                return;
            }

            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default") ?? Shader.Find("Sprites/Default");
            var material = new Material(shader);
            AssetDatabase.CreateAsset(material, materialPath);
            context.CreatedScriptableObjects++;
        }

        static void CreateVfxPrefabs(BuildContext context)
        {
            foreach (var tower in TowerDefinitions.All)
            {
                var vfxJsonPath = $"{context.GeneratedRoot}/VFX/{tower.Key}_VFX.json";
                if (!File.Exists(ToAbsolute(vfxJsonPath)))
                {
                    BuildReportWriter.AddMissingVfx(context.Report, vfxJsonPath);
                    continue;
                }

                var vfxJson = TowerDefenseJsonUtility.FromJson<VfxFileJson>(File.ReadAllText(ToAbsolute(vfxJsonPath)));
                var vfxDefinition = ScriptableObject.CreateInstance<VfxDefinitionData>();
                vfxDefinition.towerId = tower.Key;
                vfxDefinition.projectileVfxPrefab = CreateParticlePrefab(context, tower, "Projectile", new Color(0.9f, 0.8f, 0.2f, 1f), vfxJson?.projectile?.prompt);
                vfxDefinition.impactVfxPrefab = CreateParticlePrefab(context, tower, "Impact", new Color(1f, 0.5f, 0.2f, 1f), vfxJson?.hitEffect?.prompt);
                vfxDefinition.upgradeVfxPrefab = CreateParticlePrefab(context, tower, "Upgrade", new Color(0.4f, 0.9f, 0.5f, 1f), vfxJson?.upgradeEffect?.prompt);
                vfxDefinition.abilityVfxPrefab = CreateParticlePrefab(context, tower, "Ability", new Color(0.5f, 0.7f, 1f, 1f), vfxJson?.abilityEffect?.prompt);

                var definitionPath = $"Assets/Art/VFX/{tower.Key}_VfxDefinition.asset";
                var savedDefinition = SaveAsset(vfxDefinition, definitionPath, context) as VfxDefinitionData;
                context.SetVfxDefinition(tower.Key, savedDefinition);
            }
        }

        static GameObject CreateParticlePrefab(BuildContext context, TowerDefinition tower, string kind, Color color, string prompt)
        {
            var root = new GameObject($"{tower.FolderName}_{kind}Vfx");
            var particleObject = root.AddComponent<ParticleSystem>();
            var main = particleObject.main;
            main.startColor = color;
            main.startLifetime = 0.6f;
            main.startSpeed = 1.2f;
            main.maxParticles = 32;
            main.loop = false;
            main.playOnAwake = true;
            main.stopAction = ParticleSystemStopAction.Destroy;

            var emission = particleObject.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 12) });

            var renderer = root.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;

            var prefabPath = $"Assets/Prefabs/VFX/{tower.FolderName}_{kind}Vfx.prefab";
            SavePrefab(root, prefabPath, context);
            context.CreatedVfxPrefabs++;
            UnityEngine.Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        }

        static void CreateProjectilePrefabs(BuildContext context)
        {
            foreach (var tower in TowerDefinitions.All)
            {
                var root = new GameObject(tower.ProjectileName);
                var spriteRenderer = root.AddComponent<SpriteRenderer>();
                spriteRenderer.sprite = CreateRuntimePlaceholderSprite(new Color(0.95f, 0.85f, 0.2f, 1f));
                spriteRenderer.sortingOrder = 20;
                root.AddComponent<Projectile>();

                var collider = root.AddComponent<CircleCollider2D>();
                collider.isTrigger = true;
                collider.radius = 0.08f;

                var prefabPath = $"Assets/Prefabs/Projectiles/{tower.ProjectileName}.prefab";
                SavePrefab(root, prefabPath, context);
                context.SetProjectile(tower.Key, AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath));
                context.CreatedProjectilePrefabs++;
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        static void CreateAbilityDefinitions(BuildContext context)
        {
            foreach (var tower in TowerDefinitions.All)
            {
                var prefabPath = $"{context.GeneratedRoot}/Prefabs/{tower.Key}_Tier1.prefab.json";
                if (!File.Exists(ToAbsolute(prefabPath)))
                {
                    BuildReportWriter.AddMissingAbility(context.Report, tower.Key);
                    continue;
                }

                var prefabJson = TowerDefenseJsonUtility.FromJson<PrefabDefinitionJson>(File.ReadAllText(ToAbsolute(prefabPath)));
                var abilityComponent = prefabJson?.components?.abilityComponent;
                var stats = prefabJson?.components?.towerStatsComponent;
                if (abilityComponent == null)
                {
                    BuildReportWriter.AddMissingAbility(context.Report, tower.Key);
                    continue;
                }

                var ability = ScriptableObject.CreateInstance<AbilityData>();
                ability.abilityId = tower.Key;
                ability.displayName = abilityComponent.ability;
                ability.cooldown = abilityComponent.cooldown;
                ability.radius = stats != null ? stats.range * 0.55f : 3f;
                ability.damage = stats != null ? stats.damage * 2f : 20f;
                ability.description = abilityComponent.effect;
                ability.implementationType = tower.AbilityType.AssemblyQualifiedName;
                ability.vfxPrefab = context.GetVfxDefinition(tower.Key)?.abilityVfxPrefab;

                var abilityAssetPath = $"Assets/ScriptableObjects/Abilities/{tower.Key}_Ability.asset";
                var savedAbility = SaveAsset(ability, abilityAssetPath, context) as AbilityData;
                context.SetAbility(tower.Key, savedAbility);

                var abilityJson = new AbilityDefinitionJson
                {
                    towerId = tower.Key,
                    abilityName = ability.displayName,
                    cooldown = ability.cooldown,
                    radius = ability.radius,
                    damage = ability.damage,
                    description = ability.description,
                    effect = abilityComponent.effect,
                    implementationType = ability.implementationType
                };
                File.WriteAllText(ToAbsolute($"{GeneratorRoot}/Generated/Abilities/{tower.Key}_Ability.json"), TowerDefenseJsonUtility.ToJson(abilityJson));
            }
        }

        static void ValidatePrompts(BuildContext context)
        {
            foreach (var tower in TowerDefinitions.All)
            {
                var masterPrompt = $"{context.GeneratedRoot}/Prompts/{tower.Key}.prompt.txt";
                if (!File.Exists(ToAbsolute(masterPrompt)))
                {
                    BuildReportWriter.AddMissingPrompt(context.Report, masterPrompt);
                }

                for (var tier = 1; tier <= 4; tier++)
                {
                    var tierPrompt = $"{context.GeneratedRoot}/Prompts/{tower.Key}_Tier{tier}.prompt.txt";
                    if (!File.Exists(ToAbsolute(tierPrompt)))
                    {
                        BuildReportWriter.AddMissingPrompt(context.Report, tierPrompt);
                    }
                }
            }
        }

        static void CreateUpgradeDefinitions(BuildContext context)
        {
            foreach (var tower in TowerDefinitions.All)
            {
                var upgradeJsonPath = $"{context.GeneratedRoot}/Upgrades/{tower.Key}_Upgrades.json";
                if (!File.Exists(ToAbsolute(upgradeJsonPath)))
                {
                    BuildReportWriter.AddMissingUpgrade(context.Report, upgradeJsonPath);
                    continue;
                }

                var upgradeJson = TowerDefenseJsonUtility.FromJson<UpgradeFileJson>(File.ReadAllText(ToAbsolute(upgradeJsonPath)));
                if (upgradeJson?.levels == null)
                {
                    BuildReportWriter.AddMissingUpgrade(context.Report, upgradeJsonPath);
                    continue;
                }

                foreach (var level in upgradeJson.levels.OrderBy(entry => entry.level))
                {
                    var prefabJson = LoadPrefabJson(context, tower.Key, level.level);
                    var stats = prefabJson?.components?.towerStatsComponent;
                    var baseStats = LoadPrefabJson(context, tower.Key, 1)?.components?.towerStatsComponent;

                    var upgrade = ScriptableObject.CreateInstance<UpgradeData>();
                    upgrade.towerId = tower.Key;
                    upgrade.upgradeLevel = level.level;
                    upgrade.upgradeName = prefabJson?.components?.upgradeComponent?.upgradePath ?? $"Tier {level.level}";
                    upgrade.powerMultiplier = level.powerMultiplier;
                    upgrade.visualDescription = level.visualChanges;
                    upgrade.damageIncrease = stats != null && baseStats != null ? stats.damage - baseStats.damage : 0f;
                    upgrade.rangeIncrease = stats != null && baseStats != null ? stats.range - baseStats.range : 0f;
                    upgrade.fireRateIncrease = stats != null && baseStats != null ? stats.attackSpeed - baseStats.attackSpeed : 0f;
                    upgrade.upgradeVfxPrefab = context.GetVfxDefinition(tower.Key)?.upgradeVfxPrefab;

                    var upgradeAssetPath = $"Assets/ScriptableObjects/Upgrades/{tower.Key}_Upgrade_Tier{level.level}.asset";
                    var savedUpgrade = SaveAsset(upgrade, upgradeAssetPath, context) as UpgradeData;
                    context.SetUpgrade(tower.Key, level.level, savedUpgrade);

                    CreateTowerDataAsset(context, tower, prefabJson, level.level);
                }
            }
        }

        static void LinkUpgradeVisualReferences(BuildContext context)
        {
            foreach (var tower in TowerDefinitions.All)
            {
                for (var tier = 1; tier <= 3; tier++)
                {
                    var upgrade = context.GetUpgrade(tower.Key, tier);
                    var nextTowerData = context.GetTowerData(tower.Key, tier + 1);
                    if (upgrade != null && nextTowerData != null)
                    {
                        upgrade.visualUpgradeReference = nextTowerData;
                        EditorUtility.SetDirty(upgrade);
                    }
                }

                for (var tier = 1; tier <= 4; tier++)
                {
                    var towerData = context.GetTowerData(tower.Key, tier);
                    if (towerData == null)
                    {
                        continue;
                    }

                    towerData.upgradeLevels = Enumerable.Range(1, 4)
                        .Select(level => context.GetUpgrade(tower.Key, level))
                        .Where(item => item != null)
                        .ToArray();
                    EditorUtility.SetDirty(towerData);
                }
            }
        }

        static TowerData CreateTowerDataAsset(BuildContext context, TowerDefinition tower, PrefabDefinitionJson prefabJson, int tier)
        {
            var stats = prefabJson?.components?.towerStatsComponent;
            var towerData = ScriptableObject.CreateInstance<TowerData>();
            towerData.towerId = tower.Key;
            towerData.displayName = prefabJson?.towerName ?? tower.Key;
            towerData.role = stats?.role ?? string.Empty;
            towerData.attackType = stats?.attackType ?? string.Empty;
            towerData.tier = tier;
            towerData.tierName = prefabJson?.tierName ?? $"Tier {tier}";
            towerData.damage = stats?.damage ?? 10f;
            towerData.range = stats?.range ?? 5f;
            towerData.fireRate = stats?.attackSpeed ?? 1f;
            towerData.cost = Mathf.RoundToInt(80 + tier * 60 + towerData.damage * 2f);
            towerData.ability = context.GetAbility(tower.Key);
            towerData.baseSprite = context.GetSprite(tower.Key, tier, "base");
            towerData.turretSprite = context.GetSprite(tower.Key, tier, "turret");
            towerData.projectilePrefab = context.GetProjectile(tower.Key);

            var assetPath = $"Assets/ScriptableObjects/Towers/{tower.Key}_Tier{tier}.asset";
            var savedTowerData = SaveAsset(towerData, assetPath, context) as TowerData;
            context.SetTowerData(tower.Key, tier, savedTowerData);
            return savedTowerData;
        }

        static void CreateTowerPrefabs(BuildContext context)
        {
            EnsureFolder("Assets/Prefabs/Towers");

            foreach (var tower in TowerDefinitions.All)
            {
                for (var tier = 1; tier <= 4; tier++)
                {
                    try
                    {
                        CreateSingleTowerPrefab(context, tower, tier);
                    }
                    catch (System.Exception exception)
                    {
                        BuildReportWriter.AddError(context.Report, $"{tower.Key}_Tier{tier}: {exception}");
                    }
                }
            }
        }

        static void CreateSingleTowerPrefab(BuildContext context, TowerDefinition tower, int tier)
        {
            var prefabJson = LoadPrefabJson(context, tower.Key, tier);
            if (prefabJson == null)
            {
                BuildReportWriter.AddError(context.Report, $"Missing prefab definition for {tower.Key} tier {tier}.");
                return;
            }

            var towerData = context.GetTowerData(tower.Key, tier)
                ?? AssetDatabase.LoadAssetAtPath<TowerData>($"Assets/ScriptableObjects/Towers/{tower.Key}_Tier{tier}.asset");
            if (towerData == null)
            {
                BuildReportWriter.AddError(context.Report, $"Missing tower data for {tower.Key} tier {tier}.");
                return;
            }

            var upgrade = context.GetUpgrade(tower.Key, tier)
                ?? AssetDatabase.LoadAssetAtPath<UpgradeData>($"Assets/ScriptableObjects/Upgrades/{tower.Key}_Upgrade_Tier{tier}.asset");
            var ability = context.GetAbility(tower.Key)
                ?? AssetDatabase.LoadAssetAtPath<AbilityData>($"Assets/ScriptableObjects/Abilities/{tower.Key}_Ability.asset");
            var animatorController = context.GetAnimatorController(tower.Key)
                ?? AssetDatabase.LoadAssetAtPath<AnimatorController>($"Assets/Animations/{tower.Key}_Animator.controller");

            var prefabName = string.IsNullOrWhiteSpace(prefabJson.prefabName)
                ? $"{tower.Key}_Tier{tier}"
                : prefabJson.prefabName;

            var root = new GameObject(prefabName);
            root.layer = GameLayers.Tower;

            var collider = root.AddComponent<CircleCollider2D>();
            collider.isTrigger = false;
            collider.radius = prefabJson.components?.baseObject?.radius ?? 0.72f;

            var visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);
            var baseRenderer = visual.AddComponent<SpriteRenderer>();
            baseRenderer.sortingLayerName = GameLayers.TowerSorting;
            baseRenderer.sortingOrder = 0;
            baseRenderer.sprite = towerData.baseSprite;

            var turret = new GameObject("Turret");
            turret.transform.SetParent(root.transform, false);
            var turretRenderer = turret.AddComponent<SpriteRenderer>();
            turretRenderer.sortingLayerName = GameLayers.TowerSorting;
            turretRenderer.sortingOrder = 1;
            turretRenderer.sprite = towerData.turretSprite;

            var firePoint = CreateChild(root.transform, "FirePoint", prefabJson.components?.projectileSpawnPoint?.localPosition);
            var rangeIndicator = CreateChild(root.transform, "RangeIndicator", new[] { 0f, 0f, 0f });
            var upgradeAnchor = CreateChild(root.transform, "UpgradeAnchor", new[] { 0f, 0.15f, 0f });
            var abilityAnchor = CreateChild(root.transform, "AbilityAnchor", new[] { 0f, 0.35f, 0f });

            var rangeRenderer = rangeIndicator.gameObject.AddComponent<SpriteRenderer>();
            rangeRenderer.sprite = LoadOrCreateRangeRingSprite(context);
            rangeRenderer.color = new Color(0.2f, 0.8f, 1f, 0.15f);
            rangeRenderer.sortingLayerName = GameLayers.TowerSorting;
            rangeRenderer.sortingOrder = -1;
            rangeRenderer.enabled = false;

            var animator = root.AddComponent<Animator>();
            animator.runtimeAnimatorController = animatorController;

            var stats = root.AddComponent<TowerStats>();
            root.AddComponent<TargetFinder>();
            root.AddComponent<ProjectileSpawner>();
            root.AddComponent<TowerUpgradeController>();
            root.AddComponent<TowerAbilityController>();
            root.AddComponent<TowerSelectable>();
            var controller = root.AddComponent<TowerController>();

            var upgradeController = root.GetComponent<TowerUpgradeController>();
            var abilityController = root.GetComponent<TowerAbilityController>();

            controller.Configure(
                towerData,
                turret.transform,
                firePoint,
                rangeIndicator,
                upgradeAnchor,
                abilityAnchor,
                baseRenderer,
                turretRenderer,
                animator);

            upgradeController?.Initialize(stats, upgrade, upgradeAnchor);
            abilityController?.SetAbilityData(ability);

            var prefabPath = $"Assets/Prefabs/Towers/{tower.Key}_Tier{tier}.prefab";
            SavePrefab(root, prefabPath, context);

            towerData.towerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            EditorUtility.SetDirty(towerData);

            context.CreatedTowerPrefabs++;
            UnityEngine.Object.DestroyImmediate(root);
        }

        static Transform CreateChild(Transform parent, string name, float[] localPosition)
        {
            var child = new GameObject(name).transform;
            child.SetParent(parent, false);
            if (localPosition != null && localPosition.Length >= 3)
            {
                child.localPosition = new Vector3(localPosition[0], localPosition[1], localPosition[2]);
            }

            return child;
        }

        static void CreateAnimatorControllers(BuildContext context)
        {
            foreach (var tower in TowerDefinitions.All)
            {
                var controllerPath = $"Assets/Animations/{tower.Key}_Animator.controller";
                var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
                if (controller == null)
                {
                    controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
                    context.CreatedAnimatorControllers++;
                }

                EnsureAnimationState(controller, "Idle", $"Assets/Animations/{tower.Key}_Idle.anim", context);
                EnsureAnimationState(controller, "Attack", $"Assets/Animations/{tower.Key}_Attack.anim", context);
                EnsureAnimationState(controller, "Upgrade", $"Assets/Animations/{tower.Key}_Upgrade.anim", context);
                EnsureAnimationState(controller, "AbilityCast", $"Assets/Animations/{tower.Key}_AbilityCast.anim", context);
                EnsureAnimatorTriggers(controller);
                context.SetAnimatorController(tower.Key, controller);
            }
        }

        static void EnsureAnimatorTriggers(AnimatorController controller)
        {
            AddTriggerParameterIfMissing(controller, "Attack");
            AddTriggerParameterIfMissing(controller, "Upgrade");
            AddTriggerParameterIfMissing(controller, "AbilityCast");

            var stateMachine = controller.layers[0].stateMachine;
            var idleState = FindState(stateMachine, "Idle");
            if (idleState == null)
            {
                return;
            }

            foreach (var triggerName in new[] { "Attack", "Upgrade", "AbilityCast" })
            {
                var targetState = FindState(stateMachine, triggerName);
                if (targetState == null)
                {
                    continue;
                }

                if (!HasAnyStateTransition(stateMachine, targetState, triggerName))
                {
                    var transition = stateMachine.AddAnyStateTransition(targetState);
                    transition.AddCondition(AnimatorConditionMode.If, 0, triggerName);
                    transition.hasExitTime = false;
                    transition.duration = 0.05f;
                    transition.canTransitionToSelf = true;
                }

                if (!HasTransitionToState(targetState, idleState))
                {
                    var returnTransition = targetState.AddTransition(idleState);
                    returnTransition.hasExitTime = true;
                    returnTransition.exitTime = 0.9f;
                    returnTransition.duration = 0.05f;
                }
            }

            EditorUtility.SetDirty(controller);
        }

        static void AddTriggerParameterIfMissing(AnimatorController controller, string parameterName)
        {
            foreach (var parameter in controller.parameters)
            {
                if (parameter.name == parameterName)
                {
                    return;
                }
            }

            controller.AddParameter(parameterName, AnimatorControllerParameterType.Trigger);
        }

        static AnimatorState FindState(AnimatorStateMachine stateMachine, string stateName)
        {
            foreach (var childState in stateMachine.states)
            {
                if (childState.state.name == stateName)
                {
                    return childState.state;
                }
            }

            return null;
        }

        static bool HasAnyStateTransition(AnimatorStateMachine stateMachine, AnimatorState targetState, string triggerName)
        {
            foreach (var transition in stateMachine.anyStateTransitions)
            {
                if (transition.destinationState != targetState)
                {
                    continue;
                }

                foreach (var condition in transition.conditions)
                {
                    if (condition.parameter == triggerName)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        static bool HasTransitionToState(AnimatorState sourceState, AnimatorState destinationState)
        {
            foreach (var transition in sourceState.transitions)
            {
                if (transition.destinationState == destinationState)
                {
                    return true;
                }
            }

            return false;
        }

        static void EnsureAnimationState(AnimatorController controller, string stateName, string clipPath, BuildContext context)
        {
            EnsureFolder("Assets/Animations");
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (clip == null)
            {
                clip = new AnimationClip { name = Path.GetFileNameWithoutExtension(clipPath) };
                AssetDatabase.CreateAsset(clip, clipPath);
                context.CreatedScriptableObjects++;
            }

            var rootStateMachine = controller.layers[0].stateMachine;
            foreach (var childState in rootStateMachine.states)
            {
                if (childState.state.name == stateName)
                {
                    childState.state.motion = clip;
                    return;
                }
            }

            var state = rootStateMachine.AddState(stateName);
            state.motion = clip;
            if (stateName == "Idle")
            {
                rootStateMachine.defaultState = state;
            }
        }

        static void CreateVideoReferences(BuildContext context)
        {
            var videosRoot = $"{context.GeneratedRoot}/Videos";
            if (!Directory.Exists(ToAbsolute(videosRoot)))
            {
                return;
            }

            EnsureFolder("Assets/Art/Videos");
            foreach (var tower in TowerDefinitions.All)
            {
                var promptPath = $"{videosRoot}/{tower.Key}_Ability.video.prompt.txt";
                if (!File.Exists(ToAbsolute(promptPath)))
                {
                    continue;
                }

                var videoReference = ScriptableObject.CreateInstance<VideoReferenceData>();
                videoReference.towerId = tower.Key;
                videoReference.promptFile = promptPath;
                videoReference.prompt = File.ReadAllText(ToAbsolute(promptPath));

                var copiedVideoPath = $"Assets/Art/Videos/{tower.Key}_Ability.mp4";
                if (File.Exists(ToAbsolute($"{videosRoot}/{tower.Key}_Ability.mp4")))
                {
                    File.Copy(ToAbsolute($"{videosRoot}/{tower.Key}_Ability.mp4"), ToAbsolute(copiedVideoPath), true);
                    AssetDatabase.ImportAsset(copiedVideoPath);
                    videoReference.videoClip = AssetDatabase.LoadAssetAtPath<VideoClip>(copiedVideoPath);
                }
                else
                {
                    BuildReportWriter.AddWarning(context.Report, $"Video prompt exists for {tower.Key}, but no rendered mp4 was found.");
                }

                SaveAsset(videoReference, $"Assets/Art/Videos/{tower.Key}_VideoReference.asset", context);
                context.CreatedVideoReferences++;
            }
        }

        static void CreateTowerCatalog(BuildContext context)
        {
            var catalog = AssetDatabase.LoadAssetAtPath<TowerCatalog>("Assets/Resources/TowerCatalog.asset");
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<TowerCatalog>();
                AssetDatabase.CreateAsset(catalog, "Assets/Resources/TowerCatalog.asset");
                context.CreatedScriptableObjects++;
            }

            catalog.towers = context.TowerDataByKeyAndTier.Values.OrderBy(data => data.towerId).ThenBy(data => data.tier).ToList();
            EditorUtility.SetDirty(catalog);
        }

        static PrefabDefinitionJson LoadPrefabJson(BuildContext context, string towerKey, int tier)
        {
            var path = $"{context.GeneratedRoot}/Prefabs/{towerKey}_Tier{tier}.prefab.json";
            if (!File.Exists(ToAbsolute(path)))
            {
                BuildReportWriter.AddError(context.Report, $"Missing prefab json: {path}");
                return null;
            }

            return TowerDefenseJsonUtility.FromJson<PrefabDefinitionJson>(File.ReadAllText(ToAbsolute(path)));
        }

        static void WriteBuildReport(BuildReportJson report)
        {
            EnsureFolder($"{GeneratorRoot}/Generated");
            var reportPath = $"{GeneratorRoot}/Generated/BuildReport.json";
            File.WriteAllText(ToAbsolute(reportPath), TowerDefenseJsonUtility.ToJson(report));
            AssetDatabase.ImportAsset(reportPath);
        }

        static ScriptableObject SaveAsset(ScriptableObject asset, string path, BuildContext context)
        {
            EnsureFolder(Path.GetDirectoryName(path)?.Replace("\\", "/"));
            asset.name = Path.GetFileNameWithoutExtension(path);

            var existing = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
            if (existing != null)
            {
                EditorUtility.CopySerialized(asset, existing);
                existing.name = asset.name;
                UnityEngine.Object.DestroyImmediate(asset);
                EditorUtility.SetDirty(existing);
                return existing;
            }

            AssetDatabase.CreateAsset(asset, path);
            context.CreatedScriptableObjects++;
            return asset;
        }

        static void SavePrefab(GameObject root, string path, BuildContext context)
        {
            EnsureFolder(Path.GetDirectoryName(path)?.Replace("\\", "/"));
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }

        static Sprite LoadOrCreateRangeRingSprite(BuildContext context)
        {
            const string spritePath = "Assets/Art/Sprites/TowerRangeRing.png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            if (sprite != null)
            {
                return sprite;
            }

            EnsureFolder("Assets/Art/Sprites");
            var texture = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            var center = new Vector2(32f, 32f);
            for (var y = 0; y < 64; y++)
            {
                for (var x = 0; x < 64; x++)
                {
                    var distance = Vector2.Distance(new Vector2(x, y), center);
                    var inRing = distance <= 30f && distance >= 26f;
                    texture.SetPixel(x, y, inRing ? Color.white : Color.clear);
                }
            }

            texture.Apply();
            File.WriteAllBytes(ToAbsolute(spritePath), texture.EncodeToPNG());
            AssetDatabase.ImportAsset(spritePath, ImportAssetOptions.ForceUpdate);

            var importer = AssetImporter.GetAtPath(spritePath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.spritePixelsPerUnit = 64f;
                importer.SaveAndReimport();
            }

            sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            context.CreatedScriptableObjects++;
            return sprite ?? CreateRuntimePlaceholderSprite(new Color(1f, 1f, 1f, 0.15f));
        }

        static Sprite CreateRuntimePlaceholderSprite(Color color)
        {
            var texture = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            var pixels = Enumerable.Repeat(color, 16 * 16).ToArray();
            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
        }

        static void EnsureFolder(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath))
            {
                return;
            }

            folderPath = folderPath.Replace("\\", "/");
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            var parts = folderPath.Split('/');
            var current = parts[0];
            for (var i = 1; i < parts.Length; i++)
            {
                var next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }

        static string ToAbsolute(string assetPath)
        {
            return Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), assetPath));
        }

        sealed class BuildContext
        {
            public BuildContext(BuildReportJson report, string generatedRoot)
            {
                Report = report;
                GeneratedRoot = generatedRoot;
            }

            public BuildReportJson Report { get; }
            public string GeneratedRoot { get; }
            public int CreatedTowerPrefabs;
            public int CreatedScriptableObjects;
            public int CreatedProjectilePrefabs;
            public int CreatedVfxPrefabs;
            public int CreatedAnimatorControllers;
            public int CreatedVideoReferences;
            public Dictionary<string, TowerData> TowerDataByKeyAndTier = new();

            readonly Dictionary<string, Sprite> sprites = new();
            readonly Dictionary<string, GameObject> projectiles = new();
            readonly Dictionary<string, AbilityData> abilities = new();
            readonly Dictionary<string, UpgradeData> upgrades = new();
            readonly Dictionary<string, VfxDefinitionData> vfxDefinitions = new();
            readonly Dictionary<string, AnimatorController> animators = new();

            static string SpriteKey(string towerKey, int tier, string slot) => $"{towerKey}:{tier}:{slot}";
            static string TierKey(string towerKey, int tier) => $"{towerKey}:{tier}";

            public void SetSprite(string towerKey, int tier, string slot, Sprite sprite) => sprites[SpriteKey(towerKey, tier, slot)] = sprite;
            public Sprite GetSprite(string towerKey, int tier, string slot) => sprites.TryGetValue(SpriteKey(towerKey, tier, slot), out var sprite) ? sprite : null;
            public void SetProjectile(string towerKey, GameObject prefab) => projectiles[towerKey] = prefab;
            public GameObject GetProjectile(string towerKey) => projectiles.TryGetValue(towerKey, out var prefab) ? prefab : null;
            public void SetAbility(string towerKey, AbilityData ability) => abilities[towerKey] = ability;
            public AbilityData GetAbility(string towerKey) => abilities.TryGetValue(towerKey, out var ability) ? ability : null;
            public void SetUpgrade(string towerKey, int tier, UpgradeData upgrade) => upgrades[TierKey(towerKey, tier)] = upgrade;
            public UpgradeData GetUpgrade(string towerKey, int tier) => upgrades.TryGetValue(TierKey(towerKey, tier), out var upgrade) ? upgrade : null;
            public void SetVfxDefinition(string towerKey, VfxDefinitionData definition) => vfxDefinitions[towerKey] = definition;
            public VfxDefinitionData GetVfxDefinition(string towerKey) => vfxDefinitions.TryGetValue(towerKey, out var definition) ? definition : null;
            public void SetAnimatorController(string towerKey, AnimatorController controller) => animators[towerKey] = controller;
            public AnimatorController GetAnimatorController(string towerKey) => animators.TryGetValue(towerKey, out var controller) ? controller : null;
            public void SetTowerData(string towerKey, int tier, TowerData data) => TowerDataByKeyAndTier[TierKey(towerKey, tier)] = data;
            public TowerData GetTowerData(string towerKey, int tier) => TowerDataByKeyAndTier.TryGetValue(TierKey(towerKey, tier), out var data) ? data : null;
        }
    }
}
