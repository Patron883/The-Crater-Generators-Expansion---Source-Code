using HarmonyLib;
using UnityEngine;

namespace CraterGeneratorsMod.Patches
{
    [HarmonyPatch(typeof(Player), "OnLand")]
    public static class PlayerOnLandPatch
    {
        private static readonly Vector3 SafeZoneCenter = new Vector3(-1650.2f, 876.2f, -1869f);
        private static readonly Vector3 SafeZoneCenter2 = new Vector3(-1549.7f, 870.4f, -1910f);

        private const float SafeZoneRadius = 50f;
        private const float SafeZoneRadius2 = 30f;

        private static void Prefix(ref MovementCollisionData __0)
        {
            if (Vector3.Distance(
                Player.main.transform.position,
                SafeZoneCenter) <= SafeZoneRadius)
            {
                __0.impactVelocity.y = 0f;
            }

            if (Vector3.Distance(
                Player.main.transform.position,
                SafeZoneCenter2) <= SafeZoneRadius2)
            {
                __0.impactVelocity.y = 0f;
            }
        }
    }
}