using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using CraterGeneratorsMod.Mono.Util;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Utility;
using System.Collections;
using UnityEngine;

namespace CraterGeneratorsMod.PrefabFiles.Optimization;

public static class LowQualityCNPPIsland
{
    public static PrefabInfo Info { get; } = PrefabInfo.WithTechType("LowQualityCNPPIsland").WithFolderPath(CgmPrefabFolders.Optimization);

    public static void Register()
    {
        var lowQualityCNPPModel = new CustomPrefab(Info);
        lowQualityCNPPModel.SetGameObject(GetLowQualityCNPPModelPrefab);
        lowQualityCNPPModel.Register();
    }
    
    private static IEnumerator GetLowQualityCNPPModelPrefab(IOut<GameObject> prefab)
    {
        var obj = Object.Instantiate(Plugin.AssetBundle.LoadAsset<GameObject>("LowQualityCNPPIsland"));
        obj.SetActive(false);
        MaterialUtils.ApplySNShaders(obj);
        PrefabUtils.AddBasicComponents(obj, Info.ClassID, Info.TechType,
            LargeWorldEntity.CellLevel.Global);
        var unloadInDistance = obj.AddComponent<UnloadInDistance>();
        unloadInDistance.renderDistance = 1420;
        yield return null;
        prefab.Set(obj);
    }
}