using System;
using System.Collections;
using UnityEngine;
namespace LastDefense.TowerDefense
{
	[DefaultExecutionOrder(-100)]
	[DisallowMultipleComponent]
	public class ForestPathLevelController : MonoBehaviour
	{
		[SerializeField] LevelDefinition levelDefinition;
		[SerializeField] TowerDefenseRuntime runtime;
		[SerializeField] Transform pathRoot;
		[SerializeField] Transform buildSlotsRoot;
		[SerializeField] Transform enemiesRoot;
		[SerializeField] GameObject enemyPrefab;
		[SerializeField] GameObject bossEnemyPrefab;
		[SerializeField] float levelCompleteDelay = 2.5f;
		[SerializeField] float enemyClearCheckInterval = 0.25f;

		int currentGold;
		int currentLives;
		Transform[] pathWaypoints;
		int currentWaveIndex;
		bool levelCompleted;
		bool gameOver;
		Coroutine wavesRoutine;

		public LevelDefinition Definition => levelDefinition;
		public int CurrentGold => currentGold;
		public int CurrentLives => currentLives;
		public int CurrentWaveNumber => currentWaveIndex + 1;
		public int TotalWaves => levelDefinition != null ? levelDefinition.TotalWaveCount : 0;
		public bool IsLevelCompleted => levelCompleted;
		public bool IsGameOver => gameOver;
		public event Action<int> GoldChanged;
		public event Action<int> LivesChanged;
		public event Action<int, int> WaveChanged;
		public event Action LevelCompleted;
		public event Action GameOver;

		void Awake()
		{
			Time.timeScale = 1f;

			if (runtime == null)
			{
				runtime = FindAnyObjectByType<TowerDefenseRuntime>();
			}

			levelDefinition?.InvalidateWaveCache();

			if (GetComponent<LevelGoldHud>() == null)
			{
				gameObject.AddComponent<LevelGoldHud>();
			}

			if (GetComponent<LevelCompletionHud>() == null)
			{
				gameObject.AddComponent<LevelCompletionHud>();
			}

			if (GetComponent<LevelSoundPlayer>() == null)
			{
				gameObject.AddComponent<LevelSoundPlayer>();
			}

			if (GetComponent<LevelMusicPlayer>() == null)
			{
				gameObject.AddComponent<LevelMusicPlayer>();
			}

			ApplyLevelBackground();
			InitializeEconomy();
			PrimeHudState();
		}

		public void Configure(
				LevelDefinition definition,
				TowerDefenseRuntime towerRuntime,
				Transform path,
				Transform buildSlots,
				Transform enemies,
				GameObject enemyTemplate,
				GameObject bossTemplate = null)
		{
			levelDefinition = definition;
			runtime = towerRuntime;
			pathRoot = path;
			buildSlotsRoot = buildSlots;
			enemiesRoot = enemies;
			enemyPrefab = enemyTemplate;
			bossEnemyPrefab = bossTemplate != null ? bossTemplate : enemyTemplate;
			InitializeEconomy();
		}

		void Start()
		{
			ApplyLevelBackground();
			InitializeEconomy();
			CachePathWaypoints();
			wavesRoutine = StartCoroutine(RunWaves());
		}

		void ApplyLevelBackground()
		{
			if (levelDefinition == null || levelDefinition.backgroundSprite == null)
			{
				return;
			}

			var background = GameObject.Find("Background");
			if (background == null)
			{
				return;
			}

			background.layer = GameLayers.Background;

			if (background.TryGetComponent<SpriteRenderer>(out var renderer))
			{
				renderer.sprite = levelDefinition.backgroundSprite;
			}
		}

		void InitializeEconomy()
		{
			if (levelDefinition == null)
			{
				Debug.LogWarning("ForestPathLevelController is missing a LevelDefinition reference.");
				return;
			}

			currentGold = levelDefinition.startingGold;
			currentLives = levelDefinition.startingLives;
			GoldChanged?.Invoke(currentGold);
			LivesChanged?.Invoke(currentLives);
		}

		void PrimeHudState()
		{
			if (levelDefinition == null)
			{
				return;
			}

			var totalWaves = TotalWaves;
			if (totalWaves > 0)
			{
				WaveChanged?.Invoke(1, totalWaves);
			}
			else
			{
				Debug.LogWarning($"No waves loaded for level '{levelDefinition.levelId}'.");
			}
		}

		void CachePathWaypoints()
		{
			if (pathRoot == null)
			{
				return;
			}

			pathWaypoints = new Transform[pathRoot.childCount];
			for (var i = 0; i < pathRoot.childCount; i++)
			{
				pathWaypoints[i] = pathRoot.GetChild(i);
			}
		}

		public void AddGold(int amount)
		{
			if (amount <= 0)
			{
				return;
			}

			currentGold += amount;
			GoldChanged?.Invoke(currentGold);
		}

		public GameObject TryPlaceTower(string towerId, int tier, Vector3 position)
		{
			if (gameOver || levelCompleted)
			{
				return null;
			}

			if (runtime == null)
			{
				return null;
			}

			var data = runtime.GetTowerData(towerId, tier);
			if (data == null)
			{
				Debug.LogWarning($"Tower data not found for {towerId} tier {tier}. Run Tower Defense / Build All Generated Assets.");
				return null;
			}

			if (currentGold < data.cost)
			{
				Debug.Log($"Not enough gold to place {data.displayName}. Cost: {data.cost}, Gold: {currentGold}");
				return null;
			}

			var spawnPosition = position;
			spawnPosition.z = 0f;

			var tower = runtime.SpawnTower(towerId, tier, spawnPosition);
			if (tower == null)
			{
				Debug.LogWarning($"Tower prefab missing for {towerId} tier {tier}. Run Tower Defense / Build All Generated Assets.");
				return null;
			}

			currentGold -= data.cost;
			GoldChanged?.Invoke(currentGold);
			ConfigurePlacedTower(tower);
			return tower;
		}

		static void ConfigurePlacedTower(GameObject tower)
		{
			tower.layer = GameLayers.Tower;

			foreach (var renderer in tower.GetComponentsInChildren<SpriteRenderer>(true))
			{
				renderer.sortingLayerName = GameLayers.TowerSorting;
			}

			if (tower.GetComponent<TowerSelectable>() == null)
			{
				tower.AddComponent<TowerSelectable>();
			}

			if (tower.TryGetComponent<TowerController>(out var towerController))
			{
				towerController.SetRangeIndicatorVisible(false);
			}

			var collider = tower.GetComponent<CircleCollider2D>();
			if (collider != null)
			{
				collider.isTrigger = false;
			}
		}

		IEnumerator RunWaves()
		{
			if (levelDefinition == null || levelDefinition.TotalWaveCount == 0)
			{
				yield break;
			}

			WaveChanged?.Invoke(1, levelDefinition.TotalWaveCount);
			yield return new WaitForSeconds(1.5f);

			for (currentWaveIndex = 0; currentWaveIndex < levelDefinition.TotalWaveCount; currentWaveIndex++)
			{
				if (gameOver)
				{
					yield break;
				}

				WaveChanged?.Invoke(CurrentWaveNumber, levelDefinition.TotalWaveCount);
				yield return StartCoroutine(SpawnWave(levelDefinition.GetWave(currentWaveIndex)));

				if (gameOver)
				{
					yield break;
				}

				yield return new WaitForSeconds(4f);
			}

			if (gameOver)
			{
				yield break;
			}

			yield return WaitUntilAllEnemiesCleared();

			if (gameOver)
			{
				yield break;
			}

			yield return CompleteLevel();
		}

		IEnumerator WaitUntilAllEnemiesCleared()
		{
			while (!gameOver && GetActiveEnemyCount() > 0)
			{
				yield return new WaitForSeconds(Mathf.Max(0.1f, enemyClearCheckInterval));
			}
		}

		int GetActiveEnemyCount()
		{
			return enemiesRoot != null ? enemiesRoot.childCount : 0;
		}

		IEnumerator CompleteLevel()
		{
			if (levelCompleted)
			{
				yield break;
			}

			levelCompleted = true;
			LevelCompleted?.Invoke();

			if (levelCompleteDelay > 0f)
			{
				yield return new WaitForSeconds(levelCompleteDelay);
			}

			if (!LevelProgression.TryLoadNextLevel(levelDefinition))
			{
				Debug.Log($"Level '{levelDefinition.displayName}' complete. No next level configured.");
			}
		}

		IEnumerator SpawnWave(WaveDefinition wave)
		{
			for (var i = 0; i < wave.enemyCount; i++)
			{
				if (gameOver)
				{
					yield break;
				}

				SpawnEnemy(wave);
				if (i < wave.enemyCount - 1)
				{
					yield return new WaitForSeconds(Mathf.Max(0.2f, wave.spawnInterval));
				}
			}
		}

		void SpawnEnemy(WaveDefinition wave)
		{
			if (gameOver)
			{
				return;
			}

			var prefab = wave.IsBoss ? bossEnemyPrefab : enemyPrefab;
			if (prefab == null || pathWaypoints == null || pathWaypoints.Length == 0)
			{
				return;
			}

			var spawnPosition = pathWaypoints[0] != null
					? pathWaypoints[0].position
					: levelDefinition.ToWorld3(levelDefinition.spawnPointNormalized);

			var enemyObject = Instantiate(prefab, spawnPosition, Quaternion.identity, enemiesRoot);
			if (enemyObject.TryGetComponent<EnemyUnit>(out var enemyUnit))
			{
				enemyUnit.Initialize(wave.enemyHealth, wave.killBounty);
				enemyUnit.Killed += HandleEnemyKilled;
			}

			if (enemyObject.TryGetComponent<PathFollower>(out var pathFollower))
			{
				var lateralSpread = wave.IsBoss ? 0.2f : 0.45f;
				pathFollower.SetPath(pathWaypoints, lateralSpread);
				pathFollower.SetMoveSpeed(wave.enemySpeed);
				enemyObject.transform.position = pathFollower.StartPosition;
				pathFollower.Leaked += HandleEnemyLeaked;
			}
		}

		void HandleEnemyKilled(int bounty)
		{
			AddGold(bounty);
		}

		void HandleEnemyLeaked()
		{
			if (levelCompleted || gameOver || currentLives <= 0)
			{
				return;
			}

			currentLives = Mathf.Max(0, currentLives - 1);
			LivesChanged?.Invoke(currentLives);

			if (currentLives <= 0)
			{
				TriggerGameOver();
			}
		}

		void TriggerGameOver()
		{
			if (gameOver || levelCompleted)
			{
				return;
			}

			gameOver = true;

			if (wavesRoutine != null)
			{
				StopCoroutine(wavesRoutine);
				wavesRoutine = null;
			}

			StopAllLevelGameplay();
			GameOver?.Invoke();
		}

		void StopAllLevelGameplay()
		{
			Time.timeScale = 0f;

			if (TryGetComponent<LevelInputController>(out var input))
			{
				input.enabled = false;
			}

			FreezeActiveEnemies();
			StopActiveTowers();
		}

		void FreezeActiveEnemies()
		{
			if (enemiesRoot == null)
			{
				return;
			}

			for (var i = 0; i < enemiesRoot.childCount; i++)
			{
				var enemy = enemiesRoot.GetChild(i);
				if (enemy.TryGetComponent<PathFollower>(out var pathFollower))
				{
					pathFollower.enabled = false;
				}
			}
		}

		void StopActiveTowers()
		{
			var towers = FindObjectsByType<TowerController>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			for (var i = 0; i < towers.Length; i++)
			{
				towers[i].enabled = false;
			}
		}

		void OnDestroy()
		{
			Time.timeScale = 1f;
		}
	}
}
