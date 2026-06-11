using UnityEngine;

namespace LastDefense.TowerDefense
{
    public static class LevelHudIcons
    {
        public static Sprite LoadCoinIcon() => LoadIcon("dollar");
        public static Sprite LoadLifeIcon() => LoadIcon("heart");
        public static Sprite LoadWaveIcon() => LoadIcon("star");

        static Sprite LoadIcon(string iconName)
        {
            var resourcePath = $"HudIcons/{iconName}";
            var sprite = Resources.Load<Sprite>(resourcePath);
            if (sprite != null)
            {
                return sprite;
            }

            var sprites = Resources.LoadAll<Sprite>(resourcePath);
            return sprites != null && sprites.Length > 0 ? sprites[0] : null;
        }
    }
}
