using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using CraterGeneratorsMod.Mono.Util;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Utility;
using System.Collections;
using UnityEngine;

namespace CraterGeneratorsMod.PrefabFiles.Optimization;

public static class LowQualityPripyatPrefab
{
    public static PrefabInfo Info { get; } = PrefabInfo.WithTechType("LowQualityPripyatFerrisWheal").WithFolderPath(CgmPrefabFolders.Optimization);

    public static void Register()
    {
        var lowQualityPripyatModel = new CustomPrefab(Info);
        lowQualityPripyatModel.SetGameObject(GetLowQualityPripyatModelPrefab);
        lowQualityPripyatModel.Register();
    }
    
    private static IEnumerator GetLowQualityPripyatModelPrefab(IOut<GameObject> prefab)
    {
        var obj = Object.Instantiate(Plugin.AssetBundle.LoadAsset<GameObject>("LowQualityPripyatFerrisWheal 1"));
        obj.SetActive(false);
        MaterialUtils.ApplySNShaders(obj);
        PrefabUtils.AddBasicComponents(obj, Info.ClassID, Info.TechType,
            LargeWorldEntity.CellLevel.Global);
        var unloadInDistance = obj.AddComponent<UnloadInDistance>();
        unloadInDistance.renderDistance = 390;
        yield return null;
        prefab.Set(obj);
    }
}