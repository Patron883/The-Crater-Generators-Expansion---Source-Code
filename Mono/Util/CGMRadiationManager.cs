using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;

namespace CraterGeneratorsMod.Mono.Util;

public class CGMRadiationManager : MonoBehaviour
{
    private static readonly HashSet<CGMRadiationSource> sources = new();
    private static CGMRadiationManager instance;

    private static float vanillaRadiation;
    private static float customRadiation;

    private static bool applyingCustom;

    private float nextUpdate;

    public static void Register(CGMRadiationSource source)
    {
        sources.Add(source);

        if (instance == null && Player.main != null)
            instance = Player.main.gameObject.AddComponent<CGMRadiationManager>();
    }

    public static void Unregister(CGMRadiationSource source)
    {
        sources.Remove(source);
    }

    private void Update()
    {
        if (Time.time < nextUpdate)
            return;

        nextUpdate = Time.time + 0.2f;

        if (Player.main == null)
            return;

        float strongestRadiation = 0f;
        Vector3 playerPosition = Player.main.transform.position;

        foreach (var source in sources)
        {
            if (source == null || !source.isActiveAndEnabled)
                continue;

            float distance = Vector3.Distance(
                playerPosition,
                source.transform.position
            );

            if (distance > source.radius || source.radius <= 0f)
                continue;

            float influence = Mathf.Clamp01(1f - distance / source.radius);
            influence *= source.intensity;

            strongestRadiation = Mathf.Max(strongestRadiation, influence);
        }

        float originalInfluence = strongestRadiation;

        if (Inventory.main.equipment.GetCount(TechType.RadiationSuit) > 0)
            strongestRadiation -= originalInfluence * 0.5f;

        if (Inventory.main.equipment.GetCount(TechType.RadiationHelmet) > 0)
            strongestRadiation -= originalInfluence * 0.23f * 2f;

        if (Inventory.main.equipment.GetCount(TechType.RadiationGloves) > 0)
            strongestRadiation -= originalInfluence * 0.23f;

        customRadiation = Mathf.Clamp01(strongestRadiation);

        applyingCustom = true;
        Player.main.SetRadiationAmount(0f);
        applyingCustom = false;
    }

    public static void ModifyRadiation(ref float amount)
    {
        if (applyingCustom)
        {
            amount = Mathf.Max(vanillaRadiation, customRadiation);
        }
        else
        {
            vanillaRadiation = amount;
            amount = Mathf.Max(amount, customRadiation);
        }
    }
}