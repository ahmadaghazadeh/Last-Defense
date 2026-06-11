using UnityEngine;

namespace LastDefense.TowerDefense
{
    public static class GameLayers
    {
        public const string BackgroundName = "Background";
        public const string BuildSlotName = "BuildSlot";
        public const string TowerName = "Tower";
        public const string EnemyName = "Enemy";

        public const string BackgroundSorting = "Background";
        public const string BuildSlotSorting = "BuildSlots";
        public const string TowerSorting = "Towers";
        public const string EnemySorting = "Enemies";

        public static int Background => LayerMask.NameToLayer(BackgroundName);
        public static int BuildSlot => LayerMask.NameToLayer(BuildSlotName);
        public static int Tower => LayerMask.NameToLayer(TowerName);
        public static int Enemy => LayerMask.NameToLayer(EnemyName);

        public static int BuildSlotMask => 1 << BuildSlot;
        public static int TowerMask => 1 << Tower;
        public static int EnemyMask => 1 << Enemy;
        public static int SelectableMask => BuildSlotMask | TowerMask;
    }
}
