using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using CraterGeneratorsMod.Mono.Util;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Utility;
using System.Collections;
using UnityEngine;

namespace CraterGeneratorsMod.PrefabFiles.Optimization;

public static class LowQualityVT2TubePrefab
{
    public static PrefabInfo Info { get; } = PrefabInfo.WithTechType("LowQualityCHAESTube").WithFolderPath(CgmPrefabFolders.Optimization);

    public static void Register()
    {
        var lowQualityVT2TubeModel = new CustomPrefab(Info);
        lowQualityVT2TubeModel.SetGameObject(GetLowQualityVT2TubeModelPrefab);
        lowQualityVT2TubeModel.Register();
    }
    
    private static IEnumerator GetLowQualityVT2TubeModelPrefab(IOut<GameObject> prefab)
    {
        var obj = Object.Instantiate(Plugin.AssetBundle.LoadAsset<GameObject>("LowQualityCHAESTube"));
        obj.SetActive(false);
        MaterialUtils.ApplySNShaders(obj);
        PrefabUtils.AddBasicComponents(obj, Info.ClassID, Info.TechType,
            LargeWorldEntity.CellLevel.Global);
        var unloadInDistance = obj.AddComponent<UnloadInDistance>();
        unloadInDistance.renderDistance = 900;
        yield return null;
        prefab.Set(obj);
    }
}