using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace LastDefense.TowerDefense
{
    [DefaultExecutionOrder(100)]
    [DisallowMultipleComponent]
    public class LevelGoldHud : MonoBehaviour
    {
        sealed class StatBlock
        {
            public Text ValueLabel;
            public RectTransform IconRect;
            public Coroutine PulseRoutine;
        }

        [SerializeField] ForestPathLevelController levelController;

        StatBlock coinStat;
        StatBlock lifeStat;
        StatBlock waveStat;

        int lastGold;
        int lastLives;
        int lastWaveNumber;
        int lastTotalWaves;
        bool suppressAnimations;

        void Awake()
        {
            if (levelController == null)
            {
                levelController = GetComponent<ForestPathLevelController>()
                    ?? FindAnyObjectByType<ForestPathLevelController>();
            }

            EnsureUi();
        }

        void Start()
        {
            StartCoroutine(RefreshWhenReady());
        }

        IEnumerator RefreshWhenReady()
        {
            for (var i = 0; i < 3; i++)
            {
                suppressAnimations = true;
                Refresh();
                suppressAnimations = false;

                if (levelController != null && levelController.TotalWaves > 0)
                {
                    yield break;
                }

                yield return null;
            }
        }

        void OnEnable()
        {
            if (levelController != null)
            {
                levelController.GoldChanged += HandleGoldChanged;
                levelController.LivesChanged += HandleLivesChanged;
                levelController.WaveChanged += HandleWaveChanged;
            }

            suppressAnimations = true;
            Refresh();
            suppressAnimations = false;
        }

        void OnDisable()
        {
            if (levelController != null)
            {
                levelController.GoldChanged -= HandleGoldChanged;
                levelController.LivesChanged -= HandleLivesChanged;
                levelController.WaveChanged -= HandleWaveChanged;
            }
        }

        void HandleGoldChanged(int gold)
        {
            if (coinStat?.ValueLabel != null)
            {
                coinStat.ValueLabel.text = gold.ToString();
            }

            if (!suppressAnimations && gold != lastGold)
            {
                PulseStat(coinStat);
            }

            lastGold = gold;
        }

        void HandleLivesChanged(int lives)
        {
            if (lifeStat?.ValueLabel != null)
            {
                lifeStat.ValueLabel.text = lives.ToString();
            }

            if (!suppressAnimations && lives < lastLives)
            {
                PulseStat(lifeStat);
            }

            lastLives = lives;
        }

        void HandleWaveChanged(int currentWave, int totalWaves)
        {
            if (waveStat?.ValueLabel != null)
            {
                waveStat.ValueLabel.text = $"{currentWave}/{totalWaves}";
            }

            if (!suppressAnimations && (currentWave != lastWaveNumber || totalWaves != lastTotalWaves))
            {
                PulseStat(waveStat);
            }

            lastWaveNumber = currentWave;
            lastTotalWaves = totalWaves;
        }

        void Refresh()
        {
            if (levelController == null)
            {
                HandleGoldChanged(0);
                HandleLivesChanged(0);
                return;
            }

            HandleGoldChanged(levelController.CurrentGold);
            HandleLivesChanged(levelController.CurrentLives);

            var totalWaves = levelController.TotalWaves;
            if (totalWaves > 0)
            {
                HandleWaveChanged(levelController.CurrentWaveNumber, totalWaves);
            }
            else if (waveStat?.ValueLabel != null)
            {
                waveStat.ValueLabel.text = "--/--";
            }
        }

        void PulseStat(StatBlock stat)
        {
            if (stat?.IconRect == null)
            {
                return;
            }

            if (stat.PulseRoutine != null)
            {
                StopCoroutine(stat.PulseRoutine);
            }

            stat.PulseRoutine = StartCoroutine(RunPulse(stat));
        }

        IEnumerator RunPulse(StatBlock stat)
        {
            yield return HudStatPulse.Play(stat.IconRect);
            stat.PulseRoutine = null;
        }

        void EnsureUi()
        {
            if (coinStat != null && lifeStat != null && waveStat != null)
            {
                return;
            }

            var coinIcon = LevelHudIcons.LoadCoinIcon();
            var lifeIcon = LevelHudIcons.LoadLifeIcon();
            var waveIcon = LevelHudIcons.LoadWaveIcon();

            var canvasObject = new GameObject("LevelHudCanvas");
            canvasObject.transform.SetParent(transform, false);

            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasObject.AddComponent<GraphicRaycaster>();

            var hudRoot = new GameObject("HudStatsRoot");
            hudRoot.transform.SetParent(canvasObject.transform, false);

            var hudRect = hudRoot.AddComponent<RectTransform>();
            hudRect.anchorMin = new Vector2(1f, 1f);
            hudRect.anchorMax = new Vector2(1f, 1f);
            hudRect.pivot = new Vector2(1f, 1f);
            hudRect.anchoredPosition = new Vector2(-20f, -20f);
            hudRect.sizeDelta = new Vector2(420f, 110f);

            var layout = hudRoot.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 10f;
            layout.childAlignment = TextAnchor.UpperRight;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            coinStat = CreateStatBlock(hudRoot.transform, coinIcon, "0");
            lifeStat = CreateStatBlock(hudRoot.transform, lifeIcon, "0");
            waveStat = CreateStatBlock(hudRoot.transform, waveIcon, "--/--");
        }

        static StatBlock CreateStatBlock(Transform parent, Sprite icon, string initialValue)
        {
            var stat = new StatBlock();

            var block = new GameObject("StatBlock");
            block.transform.SetParent(parent, false);

            var blockRect = block.AddComponent<RectTransform>();
            blockRect.sizeDelta = new Vector2(128f, 104f);

            var layoutElement = block.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = 128f;
            layoutElement.preferredHeight = 104f;

            var background = block.AddComponent<Image>();
            background.color = new Color(0.04f, 0.06f, 0.1f, 0.72f);

            var largeIconObject = new GameObject("LargeIcon");
            largeIconObject.transform.SetParent(block.transform, false);

            stat.IconRect = largeIconObject.AddComponent<RectTransform>();
            stat.IconRect.anchorMin = new Vector2(0.5f, 1f);
            stat.IconRect.anchorMax = new Vector2(0.5f, 1f);
            stat.IconRect.pivot = new Vector2(0.5f, 1f);
            stat.IconRect.anchoredPosition = new Vector2(0f, -8f);
            stat.IconRect.sizeDelta = new Vector2(72f, 72f);

            var largeIconImage = largeIconObject.AddComponent<Image>();
            largeIconImage.sprite = icon;
            largeIconImage.preserveAspect = true;
            largeIconImage.raycastTarget = false;

            var textObject = new GameObject("ValueLabel");
            textObject.transform.SetParent(block.transform, false);

            var textRect = textObject.AddComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0f, 0f);
            textRect.anchorMax = new Vector2(1f, 0f);
            textRect.pivot = new Vector2(0.5f, 0f);
            textRect.anchoredPosition = new Vector2(0f, 6f);
            textRect.sizeDelta = new Vector2(-8f, 28f);

            stat.ValueLabel = textObject.AddComponent<Text>();
            stat.ValueLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            stat.ValueLabel.fontSize = 22;
            stat.ValueLabel.fontStyle = FontStyle.Bold;
            stat.ValueLabel.alignment = TextAnchor.LowerCenter;
            stat.ValueLabel.color = Color.white;
            stat.ValueLabel.text = initialValue;
            stat.ValueLabel.raycastTarget = false;

            return stat;
        }
    }
}
