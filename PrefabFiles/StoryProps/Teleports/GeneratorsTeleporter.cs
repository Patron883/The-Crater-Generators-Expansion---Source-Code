using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using CraterGeneratorsMod.Mono.StoryContent.Teleports;
using Nautilus.Assets;
using Nautilus.Utility;
using UnityEngine;

namespace CraterGeneratorsMod.PrefabFiles.StoryProps.Teleports;

public class GeneratorsTeleporterPrefab
{
    public enum TeleportType
    {
        GeneratorsA,
        GeneratorsB
    }
    public GeneratorsTeleporterPrefab(string classID, Vector3 tpPos, LargeWorldEntity.CellLevel celllevel, TeleportType tpType)
    {
        this.prefabInfo = PrefabInfo.WithTechType(classID, false, null).WithFolderPath(CgmPrefabFolders.StoryThings);
        this.tpPos = tpPos;
        this.celllevel = celllevel;
        this.tpType = tpType;
    }

    public void Register()
    {
        string selectedTP = this.tpType switch
        {
            TeleportType.GeneratorsA => tpGensA,
            TeleportType.GeneratorsB => tpGensB,
            _ => tpGensA
        };

        this.prefab = new CustomPrefab(this.prefabInfo);
        this.prefab.SetGameObject(delegate ()
        {
            GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(selectedTP));
            PrefabUtils.AddBasicComponents(gameObject, this.prefabInfo.ClassID, this.prefabInfo.TechType, this.celllevel);
            MaterialUtils.ApplySNShaders(gameObject, 8, 1, 1);
            gameObject.EnsureComponent<ConstructionObstacle>();

            var colliders = gameObject.GetComponentsInChildren<Collider>();
            foreach (var collider in colliders)
            {
                collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
            }

            gameObject.transform.Find("TeleportTrigger").gameObject.AddComponent<GeneratorsTeleportTrigger>();
            var tp = gameObject.GetComponentInChildren<GeneratorsTeleportTrigger>();
            tp.targetPosition = tpPos;

            return gameObject;
        });
        this.prefab.Register();
    }

    public CustomPrefab prefab;

    public PrefabInfo prefabInfo;

    public LargeWorldEntity.CellLevel celllevel;

    public Vector3 tpPos { get; private set; }

    public TeleportType tpType;

    public string tpGensA = "PrecursorTeleport1";
    public string tpGensB = "PrecursorTeleport2(TOP)";
}