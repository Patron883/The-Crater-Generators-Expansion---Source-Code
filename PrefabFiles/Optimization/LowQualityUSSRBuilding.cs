using System.Collections;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Utility;
using CraterGeneratorsMod.Mono.Util;
using UnityEngine;
using CraterGeneratorsMod.Extensions;
using CraterGeneratorsMod.Data;

namespace CraterGeneratorsMod.PrefabFiles.Optimization;

public static class LowQualityUSSRBuilding
{
    public static PrefabInfo Info { get; } = PrefabInfo.WithTechType("LowQualityUSSRResBuild").WithFolderPath(CgmPrefabFolders.Optimization);

    public static void Register()
    {
        var lowQualityUSSRBuildingModel = new CustomPrefab(Info);
        lowQualityUSSRBuildingModel.SetGameObject(GetlowQualityUSSRBuildingModelPrefab);
        lowQualityUSSRBuildingModel.Register();
    }
    
    private static IEnumerator GetlowQualityUSSRBuildingModelPrefab(IOut<GameObject> prefab)
    {
        var obj = Object.Instantiate(Plugin.AssetBundle.LoadAsset<GameObject>("LowQualityUSSRResBuild"));
        obj.SetActive(false);
        MaterialUtils.ApplySNShaders(obj);
        PrefabUtils.AddBasicComponents(obj, Info.ClassID, Info.TechType,
            LargeWorldEntity.CellLevel.Global);
        var unloadInDistance = obj.AddComponent<UnloadInDistance>();
        unloadInDistance.renderDistance = 550;
        yield return null;
        prefab.Set(obj);
    }
}