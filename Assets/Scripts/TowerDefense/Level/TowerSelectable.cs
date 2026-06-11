using UnityEngine;

namespace LastDefense.TowerDefense
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TowerController))]
    public class TowerSelectable : MonoBehaviour
    {
        [SerializeField] SpriteRenderer selectionRing;
        TowerController tower;

        public TowerController Tower => tower;

        void Awake()
        {
            tower = GetComponent<TowerController>();
            EnsureSelectionRing();
        }

        void EnsureSelectionRing()
        {
            if (selectionRing != null)
            {
                return;
            }

            var ringObject = new GameObject("SelectionRing");
            ringObject.transform.SetParent(transform, false);
            ringObject.transform.localPosition = Vector3.zero;

            selectionRing = ringObject.AddComponent<SpriteRenderer>();
            selectionRing.sprite = CreateRingSprite();
            selectionRing.color = new Color(1f, 0.92f, 0.2f, 0.55f);
            selectionRing.sortingLayerName = GameLayers.TowerSorting;
            selectionRing.sortingOrder = 50;
            selectionRing.enabled = false;
        }

        public void SetSelected(bool selected)
        {
            EnsureSelectionRing();
            if (selectionRing != null)
            {
                selectionRing.enabled = selected;
            }

            if (tower != null)
            {
                tower.SetRangeIndicatorVisible(selected);
            }
        }

        static Sprite CreateRingSprite()
        {
            return TowerVisuals.CreateRingSprite(Color.white);
        }
    }
}
