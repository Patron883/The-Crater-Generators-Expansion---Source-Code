using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using CraterGeneratorsMod.Mono.Util;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Utility;
using System.Collections;
using UnityEngine;

namespace CraterGeneratorsMod.PrefabFiles.Optimization;

public static class LowQualityUSSRDefaultHouse
{
    public static PrefabInfo Info { get; } = PrefabInfo.WithTechType("LowQualityUSSRDefaultHouse").WithFolderPath(CgmPrefabFolders.Optimization);

    public static void Register()
    {
        var LowQualityUSSRDefaultHouseModel = new CustomPrefab(Info);
        LowQualityUSSRDefaultHouseModel.SetGameObject(GetLowQualityUSSRDefaultHouseModelPrefab);
        LowQualityUSSRDefaultHouseModel.Register();
    }
    
    private static IEnumerator GetLowQualityUSSRDefaultHouseModelPrefab(IOut<GameObject> prefab)
    {
        var obj = Object.Instantiate(Plugin.AssetBundle.LoadAsset<GameObject>("LowQualityUSSRDefaultHouse"));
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