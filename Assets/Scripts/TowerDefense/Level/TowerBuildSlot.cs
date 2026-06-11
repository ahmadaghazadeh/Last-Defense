using UnityEngine;

namespace LastDefense.TowerDefense
{
    [DisallowMultipleComponent]
    public class TowerBuildSlot : MonoBehaviour
    {
        [SerializeField] ForestPathLevelController levelController;
        [SerializeField] string defaultTowerId = "RangerTower";
        [SerializeField] int defaultTier = 1;
        [SerializeField] SpriteRenderer highlightRenderer;

        GameObject placedTower;

        public bool IsOccupied => placedTower != null;

        public void Configure(ForestPathLevelController controller, SpriteRenderer highlight, float radius)
        {
            levelController = controller;
            highlightRenderer = highlight;

            gameObject.layer = GameLayers.BuildSlot;

            var slotCollider = GetComponent<CircleCollider2D>();
            if (slotCollider == null)
            {
                slotCollider = gameObject.AddComponent<CircleCollider2D>();
            }

            slotCollider.isTrigger = false;
            slotCollider.radius = radius;

            if (highlightRenderer != null)
            {
                highlightRenderer.sortingLayerName = GameLayers.BuildSlotSorting;
                highlightRenderer.sortingOrder = 10;
            }
        }

        public void HandleClick()
        {
            if (IsOccupied || levelController == null)
            {
                return;
            }

            placedTower = levelController.TryPlaceTower(defaultTowerId, defaultTier, transform.position);
            if (placedTower != null && highlightRenderer != null)
            {
                highlightRenderer.enabled = false;
            }
        }

        public void SetDefaultTower(string towerId, int tier)
        {
            defaultTowerId = towerId;
            defaultTier = tier;
        }
    }
}
