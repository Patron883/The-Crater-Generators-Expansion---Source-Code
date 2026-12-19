using CraterGeneratorsMod;
using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using CraterGeneratorsMod.MaterialModifiers;
using Nautilus.Assets;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CraterGeneratorsMod.PrefabFiles.StoryContent;

public static class ChaesLowDetailP
{
    public static PrefabInfo Info { get; } = PrefabInfo.WithTechType("CHAESRBNK1000(LDM)-GLOBAL").WithFolderPath(CgmPrefabFolders.StoryThings).WithFolderPath(CgmPrefabFolders.StoryThings);

    public static void Register()
    {
        var Chaes = new CustomPrefab(Info);
        Chaes.SetGameObject(GetPrefab);
        Chaes.Register();
        Chaes.RemoveFromCache();
    }

    private static IEnumerator GetPrefab(IOut<GameObject> prefab)
    {
        var obj = Object.Instantiate(Plugin.AssetBundle.LoadAsset<GameObject>("CHAES(LDM)"));
        obj.SetActive(false);

        MaterialUtils.ApplySNShaders(obj, 7, 1f, 1f, new DSModifier());

        PrefabUtils.AddBasicComponents(obj, Info.ClassID, Info.TechType,
            LargeWorldEntity.CellLevel.Global);


        yield return new WaitUntil(() => LightmappedPrefabs.main);

        prefab.Set(obj);
    }
}
