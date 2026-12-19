using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using CraterGeneratorsMod.Mono.Util;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Utility;
using System.Collections;
using UnityEngine;

namespace CraterGeneratorsMod.PrefabFiles.Optimization;

public static class LowQualityGeneratorsSpherePrefab
{
    public static PrefabInfo Info { get; } = PrefabInfo.WithTechType("LowQualityGeneratorsSphere").WithFolderPath(CgmPrefabFolders.Optimization);

    public static void Register()
    {
        var lowQualityGeneratorsSphereModel = new CustomPrefab(Info);
        lowQualityGeneratorsSphereModel.SetGameObject(GetLowQualityGeneratorsSphereModelPrefab);
        lowQualityGeneratorsSphereModel.Register();
    }
    
    private static IEnumerator GetLowQualityGeneratorsSphereModelPrefab(IOut<GameObject> prefab)
    {
        var obj = Object.Instantiate(Plugin.AssetBundle.LoadAsset<GameObject>("LowQualityGeneratorsSphere"));
        obj.SetActive(false);
        MaterialUtils.ApplySNShaders(obj);
        PrefabUtils.AddBasicComponents(obj, Info.ClassID, Info.TechType,
            LargeWorldEntity.CellLevel.Global);
        var unloadInDistance = obj.AddComponent<UnloadInDistance>();
        unloadInDistance.renderDistance = 305;
        yield return null;
        prefab.Set(obj);
    }
}