
using Nautilus.Assets;
using System;
using System.Collections;
using UnityEngine;

namespace CraterGeneratorsMod.Mono.CinematicEvents
{
    public class DisableGeneratorsCinematic : MonoBehaviour
    {
        private static bool isRunning;

        public static bool IsRunning => isRunning;

        public static void PlayCinematic()
        {
            if (isRunning)
                return;

            isRunning = true;

            var cinematic = new GameObject("DisableGeneratorsCinematic").AddComponent<DisableGeneratorsCinematic>();
        }

        private IEnumerator Start()
        {
            yield return null;

            DisableObjects();
            DisableCraterGenerator1Animations();
            ModifyCraterGenerators2();

            yield return SpawnAmbient();

            isRunning = false;
            Destroy(gameObject);
        }

        private void DisableObjects()
        {
            int removed = 0;

            foreach (PrefabIdentifier identifier in
                     Resources.FindObjectsOfTypeAll<PrefabIdentifier>())
            {
                if (identifier == null)
                    continue;

                if (!identifier.gameObject.scene.IsValid() ||
                    !identifier.gameObject.scene.isLoaded)
                    continue;

                string classId = identifier.ClassId;

                if (classId == "Elec1-GLOBAL" ||
                    classId == "Elec2-GLOBAL" ||
                    classId == "GeneratorsAmbienceSound(HL2EP1Citadel)Updated-GLOBAL" ||
                    classId == "GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)2Looped-GLOBAL" ||
                    classId == "GeneratorsTopAmbience-GLOBAL")
                {
                    Destroy(identifier.gameObject);
                    removed++;
                }
            }
        }

        private void DisableCraterGenerator1Animations()
        {
            int modified = 0;

            foreach (PrefabIdentifier identifier in
                     Resources.FindObjectsOfTypeAll<PrefabIdentifier>())
            {
                if (identifier == null ||
                    !identifier.gameObject.scene.IsValid() ||
                    !identifier.gameObject.scene.isLoaded)
                    continue;

                if (identifier.ClassId != "CraterGenerator1-GLOBAL")
                    continue;

                Transform root = identifier.transform;

                DisableChildAnimator(root, "ShieldGenerator_OuterRotator_ShieldGenerator_0");

                DisableChildAnimator(root, "ShieldGenerator_ShieldPlates_ShieldGenerator_0");

                DisableChildAnimator(root, "ShieldGenerator_InnerRotator_ShieldGenerator_0");

                modified++;
            }
        }

        private void DisableChildAnimator(Transform root, string childName)
        {
            Transform target = FindChildRecursive(root, childName);

            Animator[] animators = target.GetComponentsInChildren<Animator>(true);

            foreach (Animator animator in animators)
            {
                animator.enabled = false;
            }
        }

        private Transform FindChildRecursive(Transform parent, string name)
        {
            foreach (Transform child in parent)
            {
                if (child.name == name)
                    return child;

                Transform result = FindChildRecursive(child, name);

                if (result != null)
                    return result;
            }

            return null;
        }

        private void ModifyCraterGenerators2()
        {
            int modified = 0;

            foreach (PrefabIdentifier identifier in
                     Resources.FindObjectsOfTypeAll<PrefabIdentifier>())
            {
                if (identifier == null ||
                    !identifier.gameObject.scene.IsValid() ||
                    !identifier.gameObject.scene.isLoaded)
                    continue;

                if (identifier.ClassId != "CraterGenerators2-GLOBAL")
                    continue;

                Transform root = identifier.transform;

                Transform firstChild = root.GetChild(0);
                Transform secondChild = root.GetChild(1);
                Transform thirdChild = root.GetChild(2);

                Renderer[] renderers = firstChild.GetComponentsInChildren<Renderer>(true);

                foreach (Renderer renderer in renderers)
                {
                    Material[] materials = renderer.sharedMaterials;

                    if (materials.Length == 4)
                    {
                        renderer.sharedMaterials = new Material[]
                        {
                            materials[0],
                            materials[1],
                            materials[2]
                        };
                    }
                }

                Destroy(secondChild.gameObject);
                Destroy(thirdChild.gameObject);

                modified++;
            }
        }
        private IEnumerator SpawnAmbient()
        {
            const string classId = "TriageAtDawnCopyright250M";

            foreach (PrefabIdentifier identifier in Resources.FindObjectsOfTypeAll<PrefabIdentifier>())
            {
                if (identifier != null &&
                    identifier.gameObject.scene.IsValid() &&
                    identifier.gameObject.scene.isLoaded &&
                    identifier.ClassId == classId)
                    yield break;
            }

            var request = UWE.PrefabDatabase.GetPrefabAsync(classId);
            yield return request;

            if (!request.TryGetPrefab(out GameObject prefab))
                yield break;

            Instantiate(prefab, new Vector3(-1627.2f, 924.4f, -1902.1f), Quaternion.identity);
        }
    }
}