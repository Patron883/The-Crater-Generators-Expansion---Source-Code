using System;
using CraterGeneratorsMod.Mono.StoryContent;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using UnityEngine;

namespace CraterGeneratorsMod.Prefabs.StoryProps
{
    public class GeneratorsWaypoint
    {
        public Vector3 spawnPos { get; private set; }

        public GeneratorsWaypoint(string classID, string waypointLabel)
        {
            this.prefabInfo = PrefabInfo.WithTechType(classID, false, null);
            this.waypointLabel = waypointLabel;
        }

        public void Register()
        {
            this.prefab = new CustomPrefab(this.prefabInfo);
            this.prefab.SetGameObject(new CloneTemplate(this.prefabInfo, TechType.Beacon)
            {
                ModifyPrefab = delegate (GameObject beaconPrefab)
                {
                    beaconPrefab.EnsureComponent<GeneratorsWaypointSetter>().beaconLabel = this.waypointLabel;
                    beaconPrefab.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
                }
            });
            this.prefab.Register();
        }

        public CustomPrefab prefab;

        public PrefabInfo prefabInfo;

        public string waypointLabel;
    }
}
