using System;
using System.Collections;
using Nautilus.Assets;
using Nautilus.Utility;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CraterGeneratorsMod.Utilities;

public static class CgmPrefabUtils
{
    public static GameObject CreateLootCubePrefab(PrefabInfo info)
    {
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.SetActive(false);
        PrefabUtils.AddBasicComponents(cube, info.ClassID, info.TechType, LargeWorldEntity.CellLevel.Near);
        PrefabUtils.AddWorldForces(cube, 5);
        cube.AddComponent<Pickupable>();
        return cube;
    }

    private static void SpawnVolumesInPlaceOfChildren(Transform root, Transform parent, GameObject volumePrefab)
    {
        foreach (Transform child in parent)
        {
            var volume = Object.Instantiate(volumePrefab, root);
            Object.DestroyImmediate(volume.GetComponent<LargeWorldEntity>());
            Object.DestroyImmediate(volume.GetComponent<PrefabIdentifier>());
            volume.transform.position = child.position;
            volume.transform.rotation = child.rotation;
            volume.transform.localScale = child.localScale;
        }
    }

    public static IEnumerator AddChildPrefab(GameObject parentObject, string classId, IOut<GameObject> result = null, bool stripComponents = true, bool stripSkyAppliers = true)
    {
        var task = UWE.PrefabDatabase.GetPrefabAsync(classId);
        yield return task;

        if (!task.TryGetPrefab(out var prefab) || prefab == null)
        {
            Plugin.Logger.LogError(
                $"Could not load prefab by ClassId '{classId}' to add to parent '{parentObject}'");
            result?.Set(null);
            yield break;
        }

        AddPrefabAsChildInternal(parentObject, prefab, result, stripComponents, stripSkyAppliers);
    }
    public static IEnumerator AddChildPrefabByFileName(GameObject parentObject, string fileName, IOut<GameObject> result = null, bool stripComponents = true, bool stripSkyAppliers = true)
    {
        var task = UWE.PrefabDatabase.GetPrefabForFilenameAsync(fileName);
        yield return task;

        if (!task.TryGetPrefab(out var prefab) || prefab == null)
        {
            Plugin.Logger.LogError(
                $"Could not load prefab by file name '{fileName}' to add to parent '{parentObject}'");
            result?.Set(null);
            yield break;
        }

        AddPrefabAsChildInternal(parentObject, prefab, result, stripComponents, stripSkyAppliers);
    }
    public static IEnumerator AddChildPrefab(GameObject parentObject, TechType techType, IOut<GameObject> result = null, bool stripComponents = true, bool stripSkyAppliers = true)
    {
        var task = CraftData.GetPrefabForTechTypeAsync(techType);
        yield return task;
        var prefab = task.GetResult();
        
        if (prefab == null)
        {
            Plugin.Logger.LogError(
                $"Could not load prefab by TechType '{techType}' to add to parent '{parentObject}'");
            result?.Set(null);
            yield break;
        }

        AddPrefabAsChildInternal(parentObject, prefab, result, stripComponents, stripSkyAppliers);
    }

    private static void AddPrefabAsChildInternal(GameObject parentObject, GameObject prefab, IOut<GameObject> result, bool stripComponents, bool stripSkyAppliers)
    {
        if (parentObject == null)
        {
            Plugin.Logger.LogError($"Failed to instantiate '{prefab}'; parent is null");
            return;
        }

        var child = UWE.Utils.InstantiateDeactivated(prefab);
        var childTransform = child.transform;

        childTransform.SetParent(parentObject.transform);
        childTransform.localPosition = Vector3.zero;
        childTransform.localRotation = Quaternion.identity;

        if (stripComponents)
        {
            Object.DestroyImmediate(child.GetComponent<LargeWorldEntity>());
            Object.DestroyImmediate(child.GetComponent<TechTag>());
            Object.DestroyImmediate(child.GetComponent<PrefabIdentifier>());
            Object.DestroyImmediate(child.GetComponent<WorldForces>());
            Object.DestroyImmediate(child.GetComponent<Rigidbody>());
            Object.DestroyImmediate(child.GetComponent<Pickupable>());
        }

        if (stripSkyAppliers)
        {
            foreach (var skyApplier in child.GetComponentsInChildren<SkyApplier>(true))
            {
                Object.DestroyImmediate(skyApplier);
            }
        }

        child.SetActive(true);
        
        result?.Set(child);
    }
}