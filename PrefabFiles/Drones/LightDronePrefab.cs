using CraterGeneratorsMod.Mono.Drones;
using Nautilus.Assets;
using Nautilus.Utility;
using UnityEngine;

namespace CraterGeneratorsMod.PrefabFiles.Drones
{
    public static class LightDronePrefab
    {/*
        public static PrefabInfo Info { get; } = PrefabInfo
            .WithTechType("LightDrone", "Light Drone", "A passive illumination drone.");

        public static void Register()
        {
            var prefab = new CustomPrefab(Info);
            prefab.SetGameObject(GetDroneGameObject);
            prefab.Register();
        }

        private static GameObject GetDroneGameObject()
        {
            GameObject original = Plugin.AssetBundle.LoadAsset<GameObject>("GeneratorsDrone");

            GameObject drone = UnityEngine.Object.Instantiate(original);
            drone.name = "LightDrone";
            drone.SetActive(false);

            var prefabId = drone.EnsureComponent<PrefabIdentifier>();
            prefabId.ClassId = Info.ClassID;
            drone.EnsureComponent<TechTag>().type = Info.TechType;
            var lwe = drone.EnsureComponent<LargeWorldEntity>();
            lwe.cellLevel = LargeWorldEntity.CellLevel.Far;

            var rb = drone.EnsureComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity  = false;

            SphereCollider physCol = drone.GetComponent<SphereCollider>();
            if (physCol == null) { physCol = drone.AddComponent<SphereCollider>(); physCol.radius = 0.5f; }
            physCol.isTrigger = false;

            AudioClip hoverClip = Plugin.AudioBundle.LoadAsset<AudioClip>("DroneSound");
            var audio = drone.EnsureComponent<AudioSource>();
            audio.clip = hoverClip; audio.loop = true; audio.spatialBlend = 1f;
            audio.minDistance = 3f; audio.maxDistance = 30f;
            audio.rolloffMode = AudioRolloffMode.Linear; audio.playOnAwake = true;

            LiveMixinData lmData = ScriptableObject.CreateInstance<LiveMixinData>();
            lmData.maxHealth = 50f; lmData.weldable = false;
            lmData.canResurrect = false; lmData.destroyOnDeath = true;
            var lm = drone.EnsureComponent<LiveMixin>();
            lm.data = lmData; lm.health = 50f; lm.invincible = false;

            GameObject lightGo = new GameObject("DroneLight");
            lightGo.transform.SetParent(drone.transform, false);
            lightGo.transform.localPosition = Vector3.zero;
            Light light = lightGo.AddComponent<Light>();
            light.type      = LightType.Point;
            light.color     = new Color(1f, 1f, 0.95f);
            light.intensity = 0f;
            light.range     = 12f;
            light.shadows   = LightShadows.None;

            drone.EnsureComponent<LightDroneEyeBlink>();
            drone.EnsureComponent<GeneratorsDroneHover>();
            drone.EnsureComponent<LightDroneAI>();

            drone.SetActive(true);
            return drone;
        }*/
    }
}
