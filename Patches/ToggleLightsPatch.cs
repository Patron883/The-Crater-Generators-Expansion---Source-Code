using HarmonyLib;
using System.Reflection;
using UnityEngine;

namespace CraterGeneratorsMod.Patches
{
    [HarmonyPatch(typeof(ToggleLights))]
    public static class ToggleLightsPatch
    {
        private static bool IsInsideNoLightZone()
        {
            if (Player.main == null)
                return false;

            Vector3 position = Player.main.transform.position;

            return position.x >= -1730.7f &&
                   position.x <= -1516.7f &&
                   position.z >= -2075.3f &&
                   position.z <= -1788.3f &&
                   position.y >= -1145.2f &&
                   position.y <= -1026.8f;
        }

        [HarmonyPatch(nameof(ToggleLights.CheckLightToggle))]
        [HarmonyPrefix]
        private static bool CheckLightTogglePrefix(ToggleLights __instance)
        {
            if (!IsInsideNoLightZone())
                return true;

            if (__instance.GetLightsActive())
                __instance.SetLightsActive(false);

            return false;
        }

        [HarmonyPatch]
        private static class ToggleLightsUpdatePatch
        {
            private static MethodBase TargetMethod()
            {
                return AccessTools.Method(typeof(ToggleLights), "Update");
            }

            [HarmonyPrefix]
            private static void Prefix(ToggleLights __instance)
            {
                if (IsInsideNoLightZone() && __instance.GetLightsActive())
                {
                    __instance.SetLightsActive(false);
                }
            }
        }
    }
}