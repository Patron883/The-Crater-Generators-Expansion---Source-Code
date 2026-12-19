using HarmonyLib;
using UnityEngine;

[HarmonyPatch(typeof(TechData), nameof(TechData.GetItemSize))]
public static class WhiteTabletPatch
{
    public static void Postfix(TechType techType, ref Vector2int __result)
    {
        if (techType == TechType.PrecursorKey_White)
        {
            __result = new Vector2int(1, 1);
        }
    }
}