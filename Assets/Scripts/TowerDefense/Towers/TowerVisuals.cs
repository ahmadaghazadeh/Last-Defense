using UnityEngine;

namespace LastDefense.TowerDefense
{
    public static class TowerVisuals
    {
        public static Sprite CreateRingSprite(Color color, int size = 64, float outerRadius = 0.48f, float innerRadius = 0.38f)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var center = new Vector2(size * 0.5f, size * 0.5f);
            var outer = size * outerRadius;
            var inner = size * innerRadius;

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var distance = Vector2.Distance(new Vector2(x, y), center);
                    var inRing = distance <= outer && distance >= inner;
                    texture.SetPixel(x, y, inRing ? color : Color.clear);
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        public static void EnsureRangeRing(SpriteRenderer renderer, float alpha = 0.15f)
        {
            if (renderer == null)
            {
                return;
            }

            if (renderer.sprite == null)
            {
                renderer.sprite = CreateRingSprite(Color.white, 64, 0.48f, 0.42f);
            }

            renderer.color = new Color(0.2f, 0.8f, 1f, alpha);
        }
    }
}
