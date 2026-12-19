using System.Collections;
using Nautilus.Assets;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using CraterGeneratorsMod.Mono.VFX;
using UnityEngine;
using UWE;
using System;
using Object = UnityEngine.Object;

namespace CraterGeneratorsMod.PrefabFiles.Decorations;

public class StaticPropPrefab
{
    public StaticPropPrefab(string info, string modelName, LargeWorldEntity.CellLevel cellLevel)
    {
        this.Info = PrefabInfo.WithTechType(info, false, null);
        this.ModelName = modelName;
        this.CellLevel = cellLevel;
    }

    public PrefabInfo Info { get; }
    public string ModelName { get; }
    public LargeWorldEntity.CellLevel CellLevel { get; set; } = LargeWorldEntity.CellLevel.Medium;

    public void Register()
    {
        var prefab = new CustomPrefab(Info);
        prefab.SetGameObject(GetPrefab);
        prefab.Register();
    }

    private IEnumerator GetPrefab(IOut<GameObject> prefab)
    {
        var go = Object.Instantiate(Plugin.AssetBundle.LoadAsset<GameObject>(ModelName));
        go.SetActive(false);
        PrefabUtils.AddBasicComponents(go, Info.ClassID, Info.TechType, CellLevel);
        MaterialUtils.ApplySNShaders(go, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        
        yield return null;
        prefab.Set(go);
    }
}