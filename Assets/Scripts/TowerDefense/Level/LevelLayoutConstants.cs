using UnityEngine;

namespace LastDefense.TowerDefense
{
    /// <summary>
    /// Normalized build-pad positions (0–1, bottom-left origin) mapped to the fantasy forest reference art (1672×941).
    /// </summary>
    public static class LevelLayoutConstants
    {
        public const float MapWidth = 16.72f;
        public const float MapHeight = 9.41f;

        public static readonly Vector2[] Level01BuildSlots =
        {
            new(0.230f, 0.880f), // 01 – above path, right of gate
            new(0.140f, 0.780f), // 02 – below path near gate
            new(0.110f, 0.630f), // 03 – far left outside first curve
            new(0.170f, 0.480f), // 04 – inside first U-turn
            new(0.360f, 0.650f), // 05 – above path between bridges
            new(0.350f, 0.470f), // 06 – below path before second bridge
            new(0.470f, 0.860f), // 07 – top edge after first bridge
            new(0.490f, 0.190f), // 08 – bottom edge after third bridge
            new(0.650f, 0.910f), // 09 – top inside high U-turn
            new(0.560f, 0.660f), // 10 – above path mid-right
            new(0.560f, 0.450f), // 11 – below path near fourth bridge
            new(0.690f, 0.180f), // 12 – bottom-right curve
            new(0.930f, 0.220f), // 13 – far bottom-right corner
            new(0.780f, 0.780f), // 14 – below path before portal
            new(0.850f, 0.480f)  // 15 – inside final U-turn before portal
        };

        public static readonly Vector2[] Level01PathWaypoints =
        {
            new(0.080f, 0.900f), new(0.120f, 0.880f), new(0.180f, 0.820f), new(0.220f, 0.720f),
            new(0.200f, 0.620f), new(0.240f, 0.520f), new(0.320f, 0.460f), new(0.420f, 0.480f),
            new(0.500f, 0.560f), new(0.520f, 0.660f), new(0.480f, 0.760f), new(0.540f, 0.820f),
            new(0.620f, 0.780f), new(0.680f, 0.680f), new(0.660f, 0.560f), new(0.720f, 0.460f),
            new(0.780f, 0.520f), new(0.820f, 0.640f), new(0.860f, 0.780f), new(0.880f, 0.880f)
        };

        public static Vector2 PixelToNormalized(float pixelX, float pixelY, float textureWidth = 1672f, float textureHeight = 941f)
        {
            return new Vector2(pixelX / textureWidth, 1f - (pixelY / textureHeight));
        }
    }
}
