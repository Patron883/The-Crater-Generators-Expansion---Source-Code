using CraterGeneratorsMod.Data;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Crafting;
using Nautilus.Utility;
using CraterGeneratorsMod.Extensions;
using UnityEngine;
using CraterGeneratorsMod.MaterialModifiers;
using CraterGeneratorsMod.Mono.Util;
using Nautilus.Utility.MaterialModifiers;

namespace CraterGeneratorsMod.Content.Items.Placeable;

public class Toy
{
    private PrefabInfo Info { get; }
    private string PrefabName { get; }
    public bool IsBigoted { private get; init; }
    public bool Radiate { private get; init; }

    public Toy(string classId, string prefabName, string iconName, bool radiate)
    {
        Info = PrefabInfo.WithTechType(classId)
            .WithFolderPath(CgmPrefabFolders.Placables);
        if (!string.IsNullOrEmpty(iconName))
            Info.WithIcon(Plugin.AssetBundle.LoadAsset<Sprite>(iconName));
        PrefabName = prefabName;
        Radiate = radiate;
    }

    public void Register()
    {
        var customPrefab = new CustomPrefab(Info);

        customPrefab.SetGameObject(GetGameObject);
        customPrefab.SetEquipment(EquipmentType.Hand);
        customPrefab.Register();
    }

    protected virtual void ApplyMaterials(GameObject prefab) =>
        MaterialUtils.ApplySNShaders(prefab, 6f, 1f, 2f);

    protected virtual void AddVFXFabricating(GameObject prefab) =>
        PrefabUtils.AddVFXFabricating(prefab, PathToWorldModel, -0.01f, 0.3f, default, 0.4f);

    protected virtual string PathToWorldModel => "worldmodel";
    protected virtual string PathToViewModel => "fpmodel";

    private GameObject GetGameObject()
    {
        var prefab = Object.Instantiate(Plugin.AssetBundle.LoadAsset<GameObject>(PrefabName));
        prefab.SetActive(false);
        PrefabUtils.AddBasicComponents(prefab, Info.ClassID, Info.TechType, LargeWorldEntity.CellLevel.Near);
        ApplyMaterials(prefab);
        var rb = prefab.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
        var wf = prefab.AddComponent<WorldForces>();
        wf.useRigidbody = rb;
        wf.underwaterGravity = 0;
        MaterialUtils.ApplySNShaders(prefab, 6f, 1f, 2f, new DSModifier());
        prefab.AddComponent<Pickupable>();
        var placeTool = prefab.AddComponent<PlaceTool>();
        placeTool.allowedOutside = true;
        placeTool.rotationEnabled = true;
        placeTool.hasAnimations = false;
        var fpModel = prefab.AddComponent<FPModel>();
        fpModel.propModel = prefab.transform.Find(PathToWorldModel).gameObject;
        fpModel.viewModel = prefab.transform.Find(PathToViewModel).gameObject;
        var bounds = prefab.AddComponent<ConstructableBounds>();
        bounds.bounds = new OrientedBounds(new Vector3(0, 0.1f, 0), Quaternion.identity, new Vector3(0.1f, 0.1f, 0.1f));
        AddVFXFabricating(prefab);
        if (Radiate)
        {
            var tracker = prefab.EnsureComponent<PlayerDistanceTracker>();
            tracker.maxDistance = 50f;

            var damage = prefab.AddComponent<DamagePlayerInRadius>();
            damage.damageType = DamageType.Radiation;
            damage.damageRadius = 50f;
            damage.damageAmount = 2f;

            var radiation = prefab.AddComponent<CGMRadiationSource>();
            radiation.radius = 50f;
            radiation.intensity = 1f;
        }
        return prefab;
    }
}