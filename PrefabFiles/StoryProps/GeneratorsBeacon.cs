using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using CraterGeneratorsMod.Mono.Util;
using UnityEngine;

namespace CraterGeneratorsMod.PrefabFiles.StoryProps;

public static class GeneratorsBeacon
{
    public static PrefabInfo Info { get; } = PrefabInfo.WithTechType("CraterGenerators");

    public static void Register()
    {
        var prefab = new CustomPrefab(Info);
        var template = new CloneTemplate(Info, TechType.Beacon)
        {
            ModifyPrefab = ModifyPrefab
        };
        prefab.SetGameObject(template);
        prefab.Register();
    }

    private static void ModifyPrefab(GameObject prefab)
    {
        var ping = prefab.GetComponent<PingInstance>();
        Object.DestroyImmediate(prefab.GetComponent<Beacon>());
        prefab.AddComponent<SetBeaconColor>().colorIndex = 2;
        var beaconComp = prefab.GetComponent<Beacon>();
        if (beaconComp != null)
        {
            beaconComp.label = "Generators Region";
            beaconComp.enabled = true;
        }
        var pickup = prefab.GetComponent<Pickupable>();
        if (pickup != null)
            pickup.isPickupable = false;
    }
}