using CraterGeneratorsMod;
using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using CraterGeneratorsMod.MaterialModifiers;
using CraterGeneratorsMod.Mono.VFX;
using Nautilus.Assets;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using System.Collections;
using UnityEngine;

namespace CraterGeneratorsMod.PrefabFiles.StoryContent;

public static class CraterGenerator1VeryFar
{
    public static PrefabInfo Info { get; } = PrefabInfo.WithTechType("CraterGenerator1-FAR").WithFolderPath(CgmPrefabFolders.StoryThings);

    public static void Register()
    {
        var Generator = new CustomPrefab(Info);
        Generator.SetGameObject(GetPrefab);
        Generator.Register();
        Generator.RemoveFromCache();
    }

    private static IEnumerator GetPrefab(IOut<GameObject> prefab)
    {
        var obj = Object.Instantiate(Plugin.AssetBundle.LoadAsset<GameObject>("PrecursorCraterGenerators"));
        obj.SetActive(false);
        var colliders = obj.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }

        MaterialUtils.ApplySNShaders(obj, 7, 1f, 1f, new DSModifier());

        PrefabUtils.AddBasicComponents(obj, Info.ClassID, Info.TechType,
            LargeWorldEntity.CellLevel.VeryFar);

        yield return null;

        prefab.Set(obj);
    }
}
