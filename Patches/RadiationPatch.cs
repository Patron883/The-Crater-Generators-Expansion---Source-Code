using HarmonyLib;
using CraterGeneratorsMod.Mono.Util;

namespace CraterGeneratorsMod.Patches;

[HarmonyPatch(typeof(Player), nameof(Player.SetRadiationAmount))]
public static class RadiationPatch
{
    [HarmonyPrefix]
    private static void Prefix(ref float __0)
    {
        CGMRadiationManager.ModifyRadiation(ref __0);
    }
}