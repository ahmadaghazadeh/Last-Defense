using UnityEngine;
using UnityEngine.UI;

namespace LastDefense.TowerDefense
{
    [DisallowMultipleComponent]
    public class LevelCompletionHud : MonoBehaviour
    {
        [SerializeField] ForestPathLevelController levelController;
        [SerializeField] GameObject panelRoot;
        [SerializeField] Text messageLabel;

        void Awake()
        {
            if (levelController == null)
            {
                levelController = GetComponent<ForestPathLevelController>()
                    ?? FindAnyObjectByType<ForestPathLevelController>();
            }

            EnsureUi();
            HidePanel();
        }

        void OnEnable()
        {
            if (levelController != null)
            {
                levelController.LevelCompleted += HandleLevelCompleted;
                levelController.GameOver += HandleGameOver;
            }
        }

        void OnDisable()
        {
            if (levelController != null)
            {
                levelController.LevelCompleted -= HandleLevelCompleted;
                levelController.GameOver -= HandleGameOver;
            }
        }

        void HandleLevelCompleted()
        {
            if (messageLabel == null || levelController?.Definition == null)
            {
                return;
            }

            var hasNextLevel = !string.IsNullOrWhiteSpace(levelController.Definition.nextLevelScene);
            messageLabel.color = new Color(0.95f, 0.92f, 0.55f, 1f);
            messageLabel.text = hasNextLevel
                    ? $"Level Complete!\n{levelController.Definition.displayName}\n\nLoading next level..."
                    : $"Level Complete!\n{levelController.Definition.displayName}";

            ShowPanel();
        }

        void HandleGameOver()
        {
            if (messageLabel == null)
            {
                return;
            }

            var levelName = levelController?.Definition != null
                    ? levelController.Definition.displayName
                    : "Level";

            messageLabel.color = new Color(1f, 0.45f, 0.45f, 1f);
            messageLabel.text = $"Game Over\n{levelName}\n\nAll lives lost.";
            ShowPanel();
        }

        void ShowPanel()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }
        }

        void HidePanel()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        void EnsureUi()
        {
            if (panelRoot != null && messageLabel != null)
            {
                return;
            }

            var canvas = FindAnyObjectByType<Canvas>();
            if (canvas == null)
            {
                var canvasObject = new GameObject("LevelCompletionCanvas");
                canvasObject.transform.SetParent(transform, false);
                canvas = canvasObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 200;
                canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                canvasObject.AddComponent<GraphicRaycaster>();
            }

            panelRoot = new GameObject("LevelCompletePanel");
            panelRoot.transform.SetParent(canvas.transform, false);

            var panelRect = panelRoot.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            var panelImage = panelRoot.AddComponent<Image>();
            panelImage.color = new Color(0.02f, 0.05f, 0.08f, 0.78f);

            var textObject = new GameObject("LevelCompleteLabel");
            textObject.transform.SetParent(panelRoot.transform, false);

            var textRect = textObject.AddComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0.5f, 0.5f);
            textRect.anchorMax = new Vector2(0.5f, 0.5f);
            textRect.pivot = new Vector2(0.5f, 0.5f);
            textRect.sizeDelta = new Vector2(560f, 220f);

            messageLabel = textObject.AddComponent<Text>();
            messageLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            messageLabel.fontSize = 30;
            messageLabel.fontStyle = FontStyle.Bold;
            messageLabel.alignment = TextAnchor.MiddleCenter;
            messageLabel.color = new Color(0.95f, 0.92f, 0.55f, 1f);
            messageLabel.text = "Level Complete!";
        }
    }
}
