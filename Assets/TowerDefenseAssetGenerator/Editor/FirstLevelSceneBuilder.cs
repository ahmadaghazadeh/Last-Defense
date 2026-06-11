using System.IO;
using LastDefense.TowerDefense;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastDefense.TowerDefense.Editor
{
    public static class FirstLevelSceneBuilder
    {
        const string ScenePath = "Assets/Scenes/Level01_ForestPath.unity";
        const string LevelDefinitionPath = "Assets/ScriptableObjects/Levels/Level01_ForestPath.asset";
        const string LevelWaveConfigSourcePath = "Assets/TowerDefenseAssetGenerator/Generated/Levels/Level01_ForestPath_Waves.json";
        const string LevelWaveConfigResourcePath = "Assets/Resources/Levels/Level01_Waves.json";
        const string Level01BackgroundSpritePath = "Assets/Art/Backgrounds/Level1.png";
        const string Level02ScenePath = "Assets/Scenes/Level02_ForestPath.unity";
        const string Level02DefinitionPath = "Assets/ScriptableObjects/Levels/Level02_ForestPath.asset";
        const string Level02BackgroundSpritePath = "Assets/Art/Backgrounds/Level2.png";
        const string BackgroundSpritePath = "Assets/Art/Backgrounds/Level1.png";
        const string BackgroundSourcePath = "Assets/TowerDefenseAssetGenerator/Generated/References/Fantasy forest Context.png";
        const string EnemyPrefabPath = "Assets/Prefabs/Enemies/BasicEnemy.prefab";
        const string BossEnemyPrefabPath = "Assets/Prefabs/Enemies/BossEnemy.prefab";

        const int DefaultStarterTowerCost = 176;

        static readonly Vector2[] PathWaypoints = LevelLayoutConstants.Level01PathWaypoints;
        static readonly Vector2[] BuildSlots = LevelLayoutConstants.Level01BuildSlots;

        static int CalculateLevel01StartingGold()
        {
            return LevelEconomy.RecommendStartingGold(BuildSlots.Length, DefaultStarterTowerCost);
        }
        [MenuItem("Tower Defense/Create Level 01 Scene")]
        public static void CreateLevel01Scene()
        {
            EnsureFolder("Assets/Scenes");
            EnsureFolder("Assets/ScriptableObjects/Levels");
            EnsureFolder("Assets/Art/Backgrounds");
            EnsureFolder("Assets/Prefabs/Enemies");

            EnsureProjectLayers();
            var backgroundSprite = EnsureBackgroundSprite(Level01BackgroundSpritePath);
            var levelDefinition = CreateOrUpdateLevelDefinition(backgroundSprite);
            var enemyPrefab = CreateEnemyPrefab();
            var bossEnemyPrefab = CreateBossEnemyPrefab();
            var catalog = Resources.Load<TowerCatalog>("TowerCatalog");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateCamera(levelDefinition);
            CreateGlobalLight();
            CreateBackground(levelDefinition, backgroundSprite);

            var systems = new GameObject("LevelSystems");
            var controller = systems.AddComponent<ForestPathLevelController>();
            var runtime = systems.AddComponent<TowerDefenseRuntime>();
            systems.AddComponent<LevelInputController>();
            systems.AddComponent<LevelGoldHud>();
            systems.AddComponent<LevelCompletionHud>();
            systems.AddComponent<LevelSoundPlayer>();
            systems.AddComponent<LevelMusicPlayer>();

            var pathRoot = new GameObject("EnemyPath").transform;
            pathRoot.SetParent(systems.transform, false);
            CreatePathWaypoints(pathRoot, levelDefinition);

            var buildSlotsRoot = new GameObject("BuildSlots").transform;
            buildSlotsRoot.SetParent(systems.transform, false);
            CreateBuildSlots(buildSlotsRoot, controller, levelDefinition);

            var enemiesRoot = new GameObject("Enemies").transform;
            enemiesRoot.SetParent(systems.transform, false);

            controller.Configure(levelDefinition, runtime, pathRoot, buildSlotsRoot, enemiesRoot, enemyPrefab, bossEnemyPrefab);
            runtime.Configure(catalog);
            EditorUtility.SetDirty(controller);
            EditorUtility.SetDirty(runtime);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"Level 01 scene created at {ScenePath}. Press Play and click build pads to place Ranger towers.");
        }

        static void CreateCamera(LevelDefinition levelDefinition)
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<AudioListener>();

            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = levelDefinition.mapHeight * 0.5f + levelDefinition.cameraPadding;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.12f, 0.18f, 0.14f, 1f);
            camera.transform.position = new Vector3(0f, 0f, -10f);

            if (cameraObject.TryGetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(out _) == false)
            {
                cameraObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            }
        }

        static void CreateGlobalLight()
        {
            var lightObject = new GameObject("Global Light 2D");
            var light = lightObject.AddComponent<UnityEngine.Rendering.Universal.Light2D>();
            light.lightType = UnityEngine.Rendering.Universal.Light2D.LightType.Global;
            light.intensity = 1f;
        }

        [MenuItem("Tower Defense/Update Level 01 Build Slots")]
        public static void UpdateLevel01BuildSlots()
        {
            EnsureProjectLayers();
            var levelDefinition = AssetDatabase.LoadAssetAtPath<LevelDefinition>(LevelDefinitionPath);
            if (levelDefinition == null)
            {
                Debug.LogError("Level definition not found. Run Create Level 01 Scene first.");
                return;
            }

            levelDefinition.buildSlotPositionsNormalized = BuildSlots;
            levelDefinition.pathWaypointsNormalized = PathWaypoints;
            levelDefinition.mapWidth = LevelLayoutConstants.MapWidth;
            levelDefinition.mapHeight = LevelLayoutConstants.MapHeight;
            levelDefinition.startingGold = CalculateLevel01StartingGold();
            EditorUtility.SetDirty(levelDefinition);

            if (!System.IO.File.Exists(ScenePath))
            {
                AssetDatabase.SaveAssets();
                Debug.Log("Updated Level01_ForestPath.asset positions. Scene file not found — run Create Level 01 Scene.");
                return;
            }

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            ApplyLayoutToOpenScene(levelDefinition);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("Updated build slot and path positions in Level01_ForestPath.");
        }

        static void ApplyLayoutToOpenScene(LevelDefinition levelDefinition)
        {
            EnsureLevelInputController();
            EnsureLevelGoldHud();

            var buildSlotsRoot = GameObject.Find("LevelSystems/BuildSlots")?.transform;
            if (buildSlotsRoot == null)
            {
                Debug.LogWarning("BuildSlots root not found in scene.");
                return;
            }

            for (var i = 0; i < levelDefinition.buildSlotPositionsNormalized.Length; i++)
            {
                var slotTransform = buildSlotsRoot.Find($"BuildSlot_{i + 1:00}");
                if (slotTransform == null && i < buildSlotsRoot.childCount)
                {
                    slotTransform = buildSlotsRoot.GetChild(i);
                }

                if (slotTransform == null)
                {
                    continue;
                }

                slotTransform.position = levelDefinition.ToWorld3(levelDefinition.buildSlotPositionsNormalized[i], -0.05f);
                slotTransform.gameObject.layer = LayerMask.NameToLayer(GameLayers.BuildSlotName);

                var collider = slotTransform.GetComponent<CircleCollider2D>();
                if (collider != null)
                {
                    collider.isTrigger = false;
                    collider.radius = levelDefinition.buildSlotRadius;
                }

                var highlight = slotTransform.GetComponent<SpriteRenderer>();
                if (highlight != null)
                {
                    highlight.sortingLayerName = GameLayers.BuildSlotSorting;
                    highlight.sortingOrder = 10;
                }
            }

            var pathRoot = GameObject.Find("LevelSystems/EnemyPath")?.transform;
            if (pathRoot != null)
            {
                for (var i = 0; i < levelDefinition.pathWaypointsNormalized.Length; i++)
                {
                    if (i >= pathRoot.childCount)
                    {
                        break;
                    }

                    pathRoot.GetChild(i).position = levelDefinition.ToWorld3(levelDefinition.pathWaypointsNormalized[i], -0.1f);
                }
            }

            var background = GameObject.Find("Background");
            if (background != null)
            {
                background.layer = LayerMask.NameToLayer(GameLayers.BackgroundName);
                if (background.TryGetComponent<SpriteRenderer>(out var backgroundRenderer))
                {
                    backgroundRenderer.sortingLayerName = GameLayers.BackgroundSorting;
                }
            }
        }

        static void EnsureLevelGoldHud()
        {
            var systems = GameObject.Find("LevelSystems");
            if (systems == null)
            {
                return;
            }

            if (systems.GetComponent<LevelGoldHud>() == null)
            {
                systems.AddComponent<LevelGoldHud>();
            }

            if (systems.GetComponent<LevelCompletionHud>() == null)
            {
                systems.AddComponent<LevelCompletionHud>();
            }

            if (systems.GetComponent<LevelSoundPlayer>() == null)
            {
                systems.AddComponent<LevelSoundPlayer>();
            }

            if (systems.GetComponent<LevelMusicPlayer>() == null)
            {
                systems.AddComponent<LevelMusicPlayer>();
            }

            EditorUtility.SetDirty(systems);
        }

        static void EnsureLevelInputController()
        {
            var systems = GameObject.Find("LevelSystems");
            if (systems == null)
            {
                return;
            }

            if (systems.GetComponent<LevelInputController>() == null)
            {
                systems.AddComponent<LevelInputController>();
                EditorUtility.SetDirty(systems);
            }
        }

        static void CreateBackground(LevelDefinition levelDefinition, Sprite backgroundSprite)
        {
            var background = new GameObject("Background");
            background.layer = LayerMask.NameToLayer(GameLayers.BackgroundName);
            var renderer = background.AddComponent<SpriteRenderer>();
            renderer.sprite = backgroundSprite;
            renderer.sortingLayerName = GameLayers.BackgroundSorting;
            renderer.sortingOrder = 0;
            background.transform.position = Vector3.zero;
        }

        static void CreatePathWaypoints(Transform pathRoot, LevelDefinition levelDefinition)
        {
            for (var i = 0; i < levelDefinition.pathWaypointsNormalized.Length; i++)
            {
                var waypoint = new GameObject($"Waypoint_{i + 1:00}");
                waypoint.transform.SetParent(pathRoot, false);
                waypoint.transform.position = levelDefinition.ToWorld3(levelDefinition.pathWaypointsNormalized[i], -0.1f);
            }
        }

        static void CreateBuildSlots(Transform buildSlotsRoot, ForestPathLevelController controller, LevelDefinition levelDefinition)
        {
            for (var i = 0; i < levelDefinition.buildSlotPositionsNormalized.Length; i++)
            {
                var slotObject = new GameObject($"BuildSlot_{i + 1:00}");
                slotObject.transform.SetParent(buildSlotsRoot, false);
                slotObject.layer = LayerMask.NameToLayer(GameLayers.BuildSlotName);
                slotObject.transform.position = levelDefinition.ToWorld3(levelDefinition.buildSlotPositionsNormalized[i], -0.05f);

                var highlight = slotObject.AddComponent<SpriteRenderer>();
                highlight.sprite = CreateDiscSprite(new Color(0.3f, 0.85f, 1f, 0.22f));
                highlight.sortingLayerName = GameLayers.BuildSlotSorting;
                highlight.sortingOrder = 10;

                var slot = slotObject.AddComponent<TowerBuildSlot>();
                slot.Configure(controller, highlight, levelDefinition.buildSlotRadius);
            }
        }

        static LevelDefinition CreateOrUpdateLevelDefinition(Sprite backgroundSprite)
        {
            var level = AssetDatabase.LoadAssetAtPath<LevelDefinition>(LevelDefinitionPath);
            if (level == null)
            {
                level = ScriptableObject.CreateInstance<LevelDefinition>();
                AssetDatabase.CreateAsset(level, LevelDefinitionPath);
            }

            level.levelId = "Level01";
            level.displayName = "Forest Path";
            level.nextLevelScene = "Level02_ForestPath";
            level.backgroundSprite = backgroundSprite;
            level.mapWidth = LevelLayoutConstants.MapWidth;
            level.mapHeight = LevelLayoutConstants.MapHeight;
            level.cameraPadding = 0.25f;
            level.spawnPointNormalized = PathWaypoints[0];
            level.exitPointNormalized = PathWaypoints[^1];
            level.pathWaypointsNormalized = PathWaypoints;
            level.buildSlotPositionsNormalized = BuildSlots;
            level.buildSlotRadius = 0.34f;
            level.startingGold = CalculateLevel01StartingGold();
            level.startingLives = 10;
            level.AssignWaveConfig(EnsureLevelWaveConfigAsset());

            level.name = "Level01_ForestPath";
            EditorUtility.SetDirty(level);
            return level;
        }

        static TextAsset EnsureLevelWaveConfigAsset()
        {
            EnsureFolder("Assets/TowerDefenseAssetGenerator/Generated/Levels");
            EnsureFolder("Assets/Resources/Levels");

            if (!File.Exists(LevelWaveConfigSourcePath))
            {
                File.WriteAllText(
                    LevelWaveConfigSourcePath,
                    TowerDefenseJsonUtility.ToJson(CreateDefaultLevel01Waves()));
            }

            File.Copy(LevelWaveConfigSourcePath, LevelWaveConfigResourcePath, true);
            AssetDatabase.ImportAsset(LevelWaveConfigSourcePath);
            AssetDatabase.ImportAsset(LevelWaveConfigResourcePath);

            return AssetDatabase.LoadAssetAtPath<TextAsset>(LevelWaveConfigResourcePath);
        }

        [MenuItem("Tower Defense/Update Level 02 Background")]
        public static void UpdateLevel02Background()
        {
            var backgroundSprite = EnsureBackgroundSprite(Level02BackgroundSpritePath);
            var levelDefinition = AssetDatabase.LoadAssetAtPath<LevelDefinition>(Level02DefinitionPath);
            if (levelDefinition == null)
            {
                Debug.LogError($"Level definition not found at {Level02DefinitionPath}");
                return;
            }

            levelDefinition.backgroundSprite = backgroundSprite;
            EditorUtility.SetDirty(levelDefinition);

            if (File.Exists(Level02ScenePath))
            {
                var scene = EditorSceneManager.OpenScene(Level02ScenePath, OpenSceneMode.Single);
                ApplyBackgroundToOpenScene(backgroundSprite);
                EditorSceneManager.SaveScene(scene);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("Level 02 background updated to Assets/Art/Backgrounds/Level2.png");
        }

        static Sprite EnsureBackgroundSprite(string spritePath)
        {
            if (!File.Exists(spritePath))
            {
                if (spritePath == Level01BackgroundSpritePath && File.Exists(BackgroundSourcePath))
                {
                    File.Copy(BackgroundSourcePath, spritePath, true);
                }
                else
                {
                    throw new FileNotFoundException($"Background sprite not found at {spritePath}");
                }
            }

            AssetDatabase.ImportAsset(spritePath, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(spritePath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.spritePixelsPerUnit = 100f;
                importer.spritePivot = new Vector2(0.5f, 0.5f);
                importer.SaveAndReimport();
            }

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            if (sprite == null)
            {
                var subAssets = AssetDatabase.LoadAllAssetsAtPath(spritePath);
                foreach (var asset in subAssets)
                {
                    if (asset is Sprite loadedSprite)
                    {
                        sprite = loadedSprite;
                        break;
                    }
                }
            }

            return sprite;
        }

        static void ApplyBackgroundToOpenScene(Sprite backgroundSprite)
        {
            var background = GameObject.Find("Background");
            if (background == null)
            {
                Debug.LogWarning("Background object not found in open scene.");
                return;
            }

            background.layer = LayerMask.NameToLayer(GameLayers.BackgroundName);
            if (background.TryGetComponent<SpriteRenderer>(out var renderer))
            {
                renderer.sprite = backgroundSprite;
                renderer.sortingLayerName = GameLayers.BackgroundSorting;
            }
        }

        static LevelWaveConfigData CreateDefaultLevel01Waves()
        {
            var waves = new WaveRecordData[11];

            for (var i = 0; i < 10; i++)
            {
                var enemyHealth = 28 + (12 * i);
                waves[i] = new WaveRecordData
                {
                    waveNumber = i + 1,
                    enemyCount = 6 + (2 * i),
                    spawnInterval = Mathf.Max(0.2f, 0.9f - (0.07f * i)),
                    enemyHealth = enemyHealth,
                    enemySpeed = 1.2f + (0.15f * i),
                    enemyType = "normal",
                    killBounty = LevelEconomy.RecommendKillBounty(enemyHealth, false)
                };
            }

            waves[10] = new WaveRecordData
            {
                waveNumber = 11,
                enemyCount = 1,
                spawnInterval = 0f,
                enemyHealth = 500f,
                enemySpeed = 0.8f,
                enemyType = "boss",
                killBounty = LevelEconomy.RecommendKillBounty(500f, true)
            };

            return new LevelWaveConfigData
            {
                levelId = "Level01",
                waves = waves
            };
        }

        static GameObject CreateEnemyPrefab()
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabPath);
            if (existing != null)
            {
                return existing;
            }

            var enemy = new GameObject("BasicEnemy");
            enemy.layer = LayerMask.NameToLayer("Enemy");

            var renderer = enemy.AddComponent<SpriteRenderer>();
            renderer.sprite = CreateDiscSprite(new Color(0.85f, 0.2f, 0.2f, 1f));
            renderer.sortingLayerName = "Enemies";
            renderer.sortingOrder = 5;

            var collider = enemy.AddComponent<CircleCollider2D>();
            collider.radius = 0.18f;

            enemy.AddComponent<EnemyUnit>();
            enemy.AddComponent<PathFollower>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(enemy, EnemyPrefabPath);
            Object.DestroyImmediate(enemy);
            return prefab;
        }

        static GameObject CreateBossEnemyPrefab()
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(BossEnemyPrefabPath);
            if (existing != null)
            {
                return existing;
            }

            var boss = new GameObject("BossEnemy");
            boss.layer = LayerMask.NameToLayer("Enemy");
            boss.transform.localScale = new Vector3(2.2f, 2.2f, 1f);

            var renderer = boss.AddComponent<SpriteRenderer>();
            renderer.sprite = CreateDiscSprite(new Color(0.55f, 0.1f, 0.75f, 1f));
            renderer.sortingLayerName = "Enemies";
            renderer.sortingOrder = 6;

            var collider = boss.AddComponent<CircleCollider2D>();
            collider.radius = 0.22f;

            boss.AddComponent<EnemyUnit>();
            boss.AddComponent<PathFollower>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(boss, BossEnemyPrefabPath);
            Object.DestroyImmediate(boss);
            return prefab;
        }

        static Sprite CreateDiscSprite(Color color)
        {
            const int size = 32;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var center = new Vector2(size * 0.5f, size * 0.5f);
            var radius = size * 0.45f;

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var distance = Vector2.Distance(new Vector2(x, y), center);
                    texture.SetPixel(x, y, distance <= radius ? color : Color.clear);
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        static void EnsureProjectLayers()
        {
            EnsureTagManagerLayer(GameLayers.EnemyName, 8);
            EnsureTagManagerLayer(GameLayers.BuildSlotName, 9);
            EnsureTagManagerLayer(GameLayers.TowerName, 10);
            EnsureTagManagerLayer(GameLayers.BackgroundName, 11);
            EnsureSortingLayer(GameLayers.BackgroundSorting, 100);
            EnsureSortingLayer(GameLayers.BuildSlotSorting, 200);
            EnsureSortingLayer(GameLayers.TowerSorting, 300);
            EnsureSortingLayer(GameLayers.EnemySorting, 400);
        }

        static void EnsureTagManagerLayer(string layerName, int userLayer)
        {
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tagManager.FindProperty("layers");
            if (layers.GetArrayElementAtIndex(userLayer).stringValue != layerName)
            {
                layers.GetArrayElementAtIndex(userLayer).stringValue = layerName;
                tagManager.ApplyModifiedProperties();
            }
        }

        static void EnsureSortingLayer(string layerName, int uniqueId)
        {
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var sortingLayers = tagManager.FindProperty("m_SortingLayers");

            for (var i = 0; i < sortingLayers.arraySize; i++)
            {
                var layer = sortingLayers.GetArrayElementAtIndex(i);
                if (layer.FindPropertyRelative("name").stringValue == layerName)
                {
                    layer.FindPropertyRelative("uniqueID").intValue = uniqueId;
                    tagManager.ApplyModifiedProperties();
                    return;
                }
            }

            sortingLayers.InsertArrayElementAtIndex(sortingLayers.arraySize);
            var newLayer = sortingLayers.GetArrayElementAtIndex(sortingLayers.arraySize - 1);
            newLayer.FindPropertyRelative("name").stringValue = layerName;
            newLayer.FindPropertyRelative("uniqueID").intValue = uniqueId;
            newLayer.FindPropertyRelative("locked").boolValue = false;
            tagManager.ApplyModifiedProperties();
        }

        static void AddSceneToBuildSettings(string scenePath)
        {
            var scenes = EditorBuildSettings.scenes;
            foreach (var scene in scenes)
            {
                if (scene.path == scenePath)
                {
                    return;
                }
            }

            var updated = new EditorBuildSettingsScene[scenes.Length + 1];
            scenes.CopyTo(updated, 0);
            updated[^1] = new EditorBuildSettingsScene(scenePath, true);
            EditorBuildSettings.scenes = updated;
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var parts = path.Split('/');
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
    }
}
