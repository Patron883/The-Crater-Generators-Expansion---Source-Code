using CraterGeneratorsMod;
using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using CraterGeneratorsMod.MaterialModifiers;
using CraterGeneratorsMod.Mono.Util;
using CraterGeneratorsMod.Mono.VFX;
using Nautilus.Assets;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using System.Collections;
using UnityEngine;

namespace CraterGeneratorsMod.PrefabFiles.StoryContent;

public static class CraterGenerator1Global
{
    public static PrefabInfo Info { get; } = PrefabInfo.WithTechType("CraterGenerator1-GLOBAL").WithFolderPath(CgmPrefabFolders.StoryThings);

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

        MaterialUtils.ApplySNShaders(obj, 7, 1f, 1f, new DSModifier());

        PrefabUtils.AddBasicComponents(obj, Info.ClassID, Info.TechType,
            LargeWorldEntity.CellLevel.Global);

        yield return null;
        var colliders = obj.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        var farPlaneAdjust = obj.AddComponent<AdjustFarPlaneFORGEN>();

        farPlaneAdjust.newFarClipPlane = 3600;
        farPlaneAdjust.transitionDuration = 10;
        farPlaneAdjust.maxDepthToApply = 15;

        farPlaneAdjust.requiredAltitudeStart = 800;
        farPlaneAdjust.requiredAltitudeEnd = 820;
        farPlaneAdjust.highAltitudeFarClipPlane = 7000;

        var lod = obj.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 3640f;


        prefab.Set(obj);
    }
}
