using UnityEngine;

namespace viniHNS.MaxwellCat
{
    // Maxwell's spot on the shooting range bench, for each level of the area. Positions are local to
    // the area's root object, whose rotation is the identity in the game's scene.
    internal static class MaxwellPlacement
    {
        private struct Spot
        {
            public Vector3 Local;
            public float Yaw;

            public Spot(float x, float y, float z, float yaw)
            {
                Local = new Vector3(x, y, z);
                Yaw = yaw;
            }
        }

        // Index = area level. Level 0 has no bench yet. Each spot is near the front edge of the bench,
        // within reach from where the player stands, and clear of the target controls.
        private static readonly Spot?[] Spots =
        {
            null,
            new Spot(-1.060f, 0.891f, -4.100f, 180f), // metal_table2 (3)
            new Spot(-2.770f, 0.779f, -4.393f, 180f), // folding_table (1)
            new Spot(-2.970f, 0.742f, -4.320f, 180f), // module_07 (1)
        };

        // HighPolyCollider: the colliders that follow the visible shape of the furniture.
        private static readonly int BenchMask = 1 << 12;
        // Small on purpose, so loose shells on the bench do not lift him.
        private const float SnapRange = 0.015f;

        public static bool TryGet(Transform areaRoot, int level, out Vector3 position, out float yaw)
        {
            position = default;
            yaw = 0f;
            if (areaRoot == null || level < 0 || level >= Spots.Length || !Spots[level].HasValue)
            {
                return false;
            }

            Spot spot = Spots[level].Value;
            position = areaRoot.TransformPoint(spot.Local);
            yaw = areaRoot.eulerAngles.y + spot.Yaw;

            // Settle on the actual bench top, in case it sits a little higher or lower than expected.
            var origin = position + Vector3.up * SnapRange;
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, SnapRange * 2f, BenchMask, QueryTriggerInteraction.Ignore))
            {
                position.y = hit.point.y;
            }

            return true;
        }
    }
}
