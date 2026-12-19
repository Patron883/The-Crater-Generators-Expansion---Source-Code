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

public static class ExplodedChaesP
{
    public static PrefabInfo Info { get; } = PrefabInfo.WithTechType("ExplodedCHAESRBNK1000-GLOBAL").WithFolderPath(CgmPrefabFolders.StoryThings);

    public static void Register()
    {
        var Chaes = new CustomPrefab(Info);
        Chaes.SetGameObject(GetPrefab);
        Chaes.Register();
        Chaes.RemoveFromCache();
    }

    private static IEnumerator GetPrefab(IOut<GameObject> prefab)
    {
        var obj = Object.Instantiate(Plugin.AssetBundle.LoadAsset<GameObject>("CHAES(DETAILED)Exploded"));
        obj.SetActive(false);

        MaterialUtils.ApplySNShaders(obj, 7, 1f, 1f, new DSModifier());

        PrefabUtils.AddBasicComponents(obj, Info.ClassID, Info.TechType,
            LargeWorldEntity.CellLevel.Global);

        yield return null;

        prefab.Set(obj);
    }
}
