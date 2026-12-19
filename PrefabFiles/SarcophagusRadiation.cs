using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Utility;
using System;
using UnityEngine;
using CraterGeneratorsMod.Mono.Util;

namespace CraterGeneratorsMod.PrefabFiles;

public class SarcophagusRadiation
{
    public SarcophagusRadiation(string classID, float radiateDistance, float radiationDamage, LargeWorldEntity.CellLevel cellLevel, string goName)
    {
        this.prefabInfo = PrefabInfo.WithTechType(classID, false, null).WithFolderPath(CgmPrefabFolders.Radiation);
        this.radiateDistance = radiateDistance;
        this.radiationDamage = radiationDamage;
        this.celllevel = cellLevel;
        this.gOName = goName;
    }

    public void Register()
    {
        this.prefab = new CustomPrefab(this.prefabInfo);
        this.prefab.SetGameObject(delegate ()
        {
            GameObject gameObject = new GameObject(this.gOName);
            PrefabUtils.AddBasicComponents(gameObject, this.prefabInfo.ClassID, this.prefabInfo.TechType, this.celllevel);
            gameObject.EnsureComponent<PlayerDistanceTracker>();
            var rad = gameObject.AddComponent<DamagePlayerInRadius>();
            rad.damageType = DamageType.Radiation;
            rad.damageRadius = this.radiateDistance;
            rad.damageAmount = this.radiationDamage;
            var rad2 = gameObject.AddComponent<CGMRadiationSource>();
            rad2.radius = this.radiateDistance;
            rad2.intensity = 1f;
            var rad3 = gameObject.GetComponent<PlayerDistanceTracker>();
            rad3.maxDistance = this.radiateDistance + 5f;
            gameObject.AddComponent<RadiationDebug>();

            return gameObject;
        });
        this.prefab.Register();
    }

    public CustomPrefab prefab;

    public float radiateDistance { get; private set; }

    public string gOName;

    public PrefabInfo prefabInfo;

    public LargeWorldEntity.CellLevel celllevel;

    public float radiationDamage { get; private set; }

}