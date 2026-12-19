using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using CraterGeneratorsMod.Mono;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Utility;
using System;
using System.Diagnostics;
using UnityEngine;

namespace CraterGeneratorsMod.PrefabFiles;

public class DeadlyRadiation
{
    public DeadlyRadiation(string classID, float radiateDistance, float radiationDamage, LargeWorldEntity.CellLevel cellLevel)
    {
        this.prefabInfo = PrefabInfo.WithTechType(classID, false, null).WithFolderPath(CgmPrefabFolders.Radiation);
        this.radiateDistance = radiateDistance;
        this.radiationDamage = radiationDamage;
        this.celllevel = cellLevel;
    }

    public void Register()
    {
        this.prefab = new CustomPrefab(this.prefabInfo);
        this.prefab.SetGameObject(delegate ()
        {
            GameObject gameObject = new GameObject("DeadlyRadiationTrigger");
            PrefabUtils.AddBasicComponents(gameObject, this.prefabInfo.ClassID, this.prefabInfo.TechType, this.celllevel);
            gameObject.EnsureComponent<PlayerDistanceTracker>();
            var rad = gameObject.AddComponent<DamagePlayerInRadius>();
            rad.damageType = DamageType.Undefined;
            rad.damageRadius = this.radiateDistance;
            rad.damageAmount = this.radiationDamage;
            var rad3 = gameObject.GetComponent<PlayerDistanceTracker>();
            rad3.maxDistance = this.radiateDistance;
            float distanceToPlayer = rad3.distanceToPlayer;

            return gameObject;
        });
        this.prefab.Register();
    }

    public CustomPrefab prefab;

    public PrefabInfo prefabInfo;

    public LargeWorldEntity.CellLevel celllevel;

    public float radiateDistance { get; private set; }

    public float radiationDamage { get; private set; }

}