using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using CraterGeneratorsMod.Mono.Util;
using Nautilus.Assets;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using System.Collections;
using UnityEngine;
using UWE;

namespace CraterGeneratorsMod.PrefabFiles.VFX;

public class LimanskFogGlobal
{
    public static PrefabInfo Info { get; } = PrefabInfo.WithTechType("LimanskFog-GLOBAL").WithFolderPath(CgmPrefabFolders.Vfx);

    public static void Register()
    {
        var prefab = new CustomPrefab(Info);
        prefab.SetGameObject(GetPrefab);
        prefab.Register();
    }

    private static IEnumerator GetPrefab(IOut<GameObject> result)
    {
        var obj = Object.Instantiate(Plugin.AssetBundle.LoadAsset<GameObject>("LimanskFog"));
        obj.SetActive(false);
        
        PrefabUtils.AddBasicComponents(obj, Info.ClassID, Info.TechType, LargeWorldEntity.CellLevel.Global);

        var fallingRockTask = PrefabDatabase.GetPrefabAsync("e019dd4a-88e3-49c8-93a4-fe909b9b6391");
        yield return fallingRockTask;
        if (!fallingRockTask.TryGetPrefab(out var fallingRockPrefab))
        {
            Plugin.Logger.LogError("FallingRockPrefab is null");
        }

        var smokeMaterial = new Material(fallingRockPrefab.GetComponent<VFXFallingRocks>().startPrefab.transform
            .Find("HeavySmk")
            .GetComponent<ParticleSystemRenderer>().sharedMaterial);
        
        obj.GetComponent<ParticleSystemRenderer>().sharedMaterial = smokeMaterial;

        var lod = obj.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 3700f;

        result.Set(obj);
    }
}