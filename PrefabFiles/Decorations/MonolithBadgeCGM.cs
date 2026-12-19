using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;

namespace CraterGeneratorsMod.PrefabFiles.Decorations;

public class MonolithBadgeCGM
{
    public static PrefabInfo Info { get; } = PrefabInfo.WithTechType("MonolithBadgeCGM");

    public void Register()
    {
        var prefab = new CustomPrefab(Info);
        prefab.SetGameObject(GetPrefab);
        prefab.Register();
    }

    protected virtual string PathToWorldModel => "worldmodel";
    protected virtual string PathToViewModel => "fpmodel";

    private GameObject GetPrefab()
    {
        var prefab = Object.Instantiate(Plugin.AssetBundle.LoadAsset<GameObject>("MonolithBadgeCGM"));
        prefab.SetActive(false);
        PrefabUtils.AddBasicComponents(prefab, Info.ClassID, Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(prefab, 6f, 1f, 2f);
        var rb = prefab.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
        var wf = prefab.AddComponent<WorldForces>();
        wf.useRigidbody = rb;
        wf.underwaterGravity = 0;
        prefab.AddComponent<Pickupable>();
        var placeTool = prefab.AddComponent<PlaceTool>();
        placeTool.allowedOutside = true;
        placeTool.rotationEnabled = true;
        placeTool.hasAnimations = false;
        var fpModel = prefab.AddComponent<FPModel>();
        fpModel.propModel = prefab.transform.Find(PathToWorldModel).gameObject;
        fpModel.viewModel = prefab.transform.Find(PathToViewModel).gameObject;
        return prefab;
    }
}