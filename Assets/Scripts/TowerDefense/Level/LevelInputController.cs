using UnityEngine;
using UnityEngine.InputSystem;

namespace LastDefense.TowerDefense
{
    [DisallowMultipleComponent]
    public class LevelInputController : MonoBehaviour
    {
        [SerializeField] Camera inputCamera;
        [SerializeField] ForestPathLevelController levelController;
        TowerSelectable selectedTower;

        void Awake()
        {
            if (levelController == null)
            {
                levelController = GetComponent<ForestPathLevelController>()
                    ?? FindAnyObjectByType<ForestPathLevelController>();
            }

            if (inputCamera == null)
            {
                inputCamera = Camera.main;
            }
        }

        void Update()
        {
            if (levelController != null && levelController.IsGameOver)
            {
                return;
            }

            if (inputCamera == null || !TryGetPointerPressPosition(out var screenPoint))
            {
                return;
            }

            screenPoint.z = -inputCamera.transform.position.z;
            var worldPoint = inputCamera.ScreenToWorldPoint(screenPoint);

            var hits = Physics2D.OverlapPointAll(worldPoint, GameLayers.SelectableMask);
            if (hits == null || hits.Length == 0)
            {
                ClearSelection();
                return;
            }

            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<TowerSelectable>(out var tower))
                {
                    SelectTower(tower);
                    return;
                }
            }

            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<TowerBuildSlot>(out var buildSlot))
                {
                    buildSlot.HandleClick();
                    return;
                }
            }

            ClearSelection();
        }

        static bool TryGetPointerPressPosition(out Vector3 screenPoint)
        {
            screenPoint = default;

            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                var position = Mouse.current.position.ReadValue();
                screenPoint = new Vector3(position.x, position.y, 0f);
                return true;
            }

            if (Touchscreen.current != null)
            {
                var touch = Touchscreen.current.primaryTouch;
                if (touch.press.wasPressedThisFrame)
                {
                    var position = touch.position.ReadValue();
                    screenPoint = new Vector3(position.x, position.y, 0f);
                    return true;
                }
            }

            return false;
        }

        void SelectTower(TowerSelectable tower)
        {
            if (selectedTower == tower)
            {
                return;
            }

            ClearSelection();
            selectedTower = tower;
            selectedTower.SetSelected(true);
        }

        void ClearSelection()
        {
            if (selectedTower != null)
            {
                selectedTower.SetSelected(false);
                selectedTower = null;
            }
        }
    }
}
