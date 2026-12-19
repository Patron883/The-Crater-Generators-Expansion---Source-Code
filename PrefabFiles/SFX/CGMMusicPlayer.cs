using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using CraterGeneratorsMod.Mono.SFX;
using Nautilus.Assets;
using Nautilus.Utility;
using System;
using UnityEngine;

namespace CraterGeneratorsMod.PrefabFiles.SFX;

public class CgmMusicPlayer
{
    private PrefabInfo Info { get; }
    private LargeWorldEntity.CellLevel CellLevel { get; }
    private string EventName { get; }
    private float StartDistance { get; }
    private float EndDistance { get; }
    public Action<GameObject> ModifyPrefab { get; init; }

    public CgmMusicPlayer(string classId, LargeWorldEntity.CellLevel cellLevel, string eventName, float startDistance, float endDistance)
    {
        Info = PrefabInfo.WithTechType(classId).WithFolderPath(CgmPrefabFolders.Sfx.Music);
        CellLevel = cellLevel;
        EventName = eventName;
        StartDistance = startDistance;
        EndDistance = endDistance;
        if (StartDistance > EndDistance)
        {
            Plugin.Logger.LogWarning($"CGMMusicPlayer: StartDistance greater than EndDistance for {classId}");
        }
    }

    public void Register()
    {
        var prefab = new CustomPrefab(Info);
        prefab.SetGameObject(GetPrefab);
        prefab.Register();
    }

    private GameObject GetPrefab()
    {
        var obj = new GameObject(Info.ClassID);
        obj.SetActive(false);
        PrefabUtils.AddBasicComponents(obj, Info.ClassID, Info.TechType, CellLevel);
        var emitter = obj.AddComponent<FMOD_CustomLoopingEmitter>();
        emitter.SetAsset(AudioUtils.GetFmodAsset(EventName));
        emitter.followParent = false;
        emitter.restartOnPlay = false;
        emitter.playOnAwake = false;
        var player = obj.AddComponent<GenericMusicPlayer>();
        player.startRange = StartDistance;
        player.endRange = EndDistance;
        player.emitter = emitter;
        ModifyPrefab?.Invoke(obj);
        return obj;
    }
}