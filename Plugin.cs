using BepInEx;
using CraterGeneratorsMod.Mono.CinematicEvents;
using CraterGeneratorsMod.Mono.Drones;
using CraterGeneratorsMod.Registration;
using CraterGeneratorsMod.Registration.Audio;
using CraterGeneratorsMod.Registration.Prefabs;
using CraterGeneratorsMod.Registration.RegisterStory;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Utility;
using Story;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CraterGeneratorsMod
{
    [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    [BepInDependency("com.snmodding.nautilus", "1.0.0.53")]
    [BepInDependency("Esper89.TerrainPatcher", "1.2.5")]
    [BepInDependency("com.lee23.kalliesproppack", "1.3.15")]
    [BepInDependency("com.lee23.epicweather", BepInDependency.DependencyFlags.SoftDependency)]

    public class Plugin : BaseUnityPlugin
    {

        public static AssetBundle AudioBundle { get; private set; }

        internal static Assembly Assembly { get; } = Assembly.GetExecutingAssembly();

        private static Plugin _pluginInstance;

        public static AssetBundle titleAssetBundle { get; } =
            AssetBundleLoadingUtils.LoadFromAssetsFolder(Assembly, "generatorstitle");
        private static readonly Stopwatch Stopwatch = new();

        internal static bool GeneratorsLoaded { get; private set; }

        private static string _previousLoadingTask;

        private const float LongTimeForSoundThresholdSeconds = 15;
        private const float AudioRefreshStatusDelay = 0.7f;

        public static AssetBundle AssetBundle = null!;

        public static new BepInEx.Logging.ManualLogSource Logger => BepInEx.Logging.Logger.CreateLogSource("Crater Generators Mod");

        private void Awake()
        {
            _pluginInstance = this;

            Harmony.CreateAndPatchAll(Assembly, $"{PluginInfo.PLUGIN_GUID}");

            SceneManager.sceneLoaded += OnSceneLoaded;
            LoadStartupAssets();

            WaitScreenHandler.RegisterEarlyAsyncLoadTask(PluginInfo.PLUGIN_NAME, LoadGeneratorsAsync,
            "Loading Crater Generators Mod");
            WaitScreenHandler.RegisterLateAsyncLoadTask(PluginInfo.PLUGIN_NAME, RestoreGeneratorsAsync,
            "Restoring generator state");

            Logger.LogInfo($"Plugin {PluginInfo.PLUGIN_GUID} is loaded!");
        }

        private void LoadStartupAssets()
        {
            CgmTitleScreen.RegisterTitleScreenCompatibility(this);
            LanguageHandler.RegisterLocalizationFolder("Localization");
            ModAudio.RegisterMainMenuAudio();
        }

        private IEnumerator LoadGeneratorsAsync(WaitScreenHandler.WaitScreenTask task)
        {
            if (_pluginInstance == null)
            {
                ErrorMessage.AddMessage("<color=#FF0000>Crater Generators Mod has failed to load. Try updating the BepInEx pack.</color>");
                yield break;
            }

            yield return LogProcess(task, "Main Bundle");
            var generatorsBundle = AssetBundle.LoadFromFileAsync(GetAssetBundlePath("generators"));
            yield return generatorsBundle;
            AssetBundle = generatorsBundle.assetBundle;

            yield return LogProcess(task, "Audio bundle");
            var bundle = AssetBundle.LoadFromFileAsync(GetAssetBundlePath("generatorsaudio"));
            yield return bundle;
            AudioBundle = bundle.assetBundle;

            yield return LogProcess(task, "Audio");
            StartCoroutine(ModAudio.RegisterAudioAsync(task));
            var longTimeThreshold = Time.realtimeSinceStartup + LongTimeForSoundThresholdSeconds;
            while (!ModAudio.AudioFinishedLoading)
            {
                yield return new WaitForSecondsRealtime(AudioRefreshStatusDelay);
                if (Time.realtimeSinceStartup > longTimeThreshold)
                {
                    task.Status = "Loading audio";
                }
            }

            yield return LogProcess(task, "Registering Story");
            StoryUtils.RegisterStory();

            yield return LogProcess(task, "Registering Prefabs");
            ModPrefabs.RegisterEVERYTHING();

            /*Logger.LogInfo("========================================");
            Logger.LogInfo("✅ Drones loaded! (Thank You Pazvanti:3)");
            Logger.LogInfo("========================================");*/

            yield return LogProcess(task, "commands");
            ConsoleCommandsHandler.RegisterConsoleCommands(typeof(Commands));
            Commands.RegisterTeleportCommands();

            yield return LogProcess(task, "Registering Structures");
            StructureLoading.RegisterStructures();

            yield return LogProcess(task, "Generators Activated!");

            GeneratorsLoaded = true;
        }
        private IEnumerator RestoreGeneratorsAsync(WaitScreenHandler.WaitScreenTask task)
        {
            yield return LogProcess(task, "Checking Generators State...");
            
            if (StoryGoalManager.main.IsGoalComplete("DisableGenerators"))
            {
                task.Status = "Restoring disabled generators";

                DisableGeneratorsCinematic.PlayCinematic();

                yield return new WaitUntil(() => !DisableGeneratorsCinematic.IsRunning);
            }
        }

        /*[HarmonyPatch(typeof(LiveMixin), nameof(LiveMixin.TakeDamage))]
        public static class DroneInvinciblePatch
        {
            [HarmonyPrefix]
            public static bool Prefix(LiveMixin __instance)
            {
                if (__instance.GetComponent<GeneratorsDroneHover>() != null)
                    return false;
                return true;
            }
        }*/

        //Main menu things, thanks Pazvatii!
        public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            bool isMenu = scene.name.Contains("Menu")
                       || scene.name == "MenuEnvironment"
                       || scene.name == "XMenu";

            if (isMenu)
                StartCoroutine(InitMenuWhenReady());
        }
        private IEnumerator InitMenuWhenReady()
        {
            GameObject originalLogo = null;
            float timeout = 15f;
            while (originalLogo == null && timeout > 0f)
            {
                originalLogo = GameObject.Find("subnautica_logo(Clone)");
                timeout -= Time.deltaTime;
                yield return null;
            }

            if (originalLogo == null)
            {
                Logger.LogWarning("subnautica_logo(Clone) Not found after 15 seconds!");
                yield break;
            }

            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();

            Logger.LogInfo("[Init] Scene ready — everything is being set up now.");

            ApplyDawnLighting();
            AddCustomTitleObjects();
        }
        internal void ApplyDawnLighting()
        {
            // ── CHANGE HERE ──────────────────────────────────────────────────

            float timeline = 0f;                          // Time of day: 0=midnight | 6=Morning | 12=Midday | 18=Evening
            Color sunColor = new Color(1f, 0.55f, 0.25f, 1f); // Sun color (R, G, B)
            float sunIntensity = 0.4f;                           // brightness (0.0=dark | 1.0=very bright)
            Color fogColor = new Color(0.6f, 0.35f, 0.25f, 1f); // Fog color (R, G, B)
            float fogDensity = 0.002f;                         // Fog density (0.001=few | 0.05=very close)

            // ─────────────────────────────────────────────────────────────────

            var skyManager = FindObjectOfType<uSkyManager>();
            if (skyManager != null)
            {
                skyManager.Timeline = timeline;
                Logger.LogInfo($"[Lighting] Timeline: {timeline}");
            }
            else Logger.LogWarning("[Lighting] uSkyManager not found.");

            var dayNight = FindObjectOfType<DayNightCycle>();
            if (dayNight != null)
                dayNight.SetDayNightTime(timeline / 24f * 1200f);

            foreach (var light in FindObjectsOfType<Light>())
                if (light.type == LightType.Directional)
                {
                    light.color = sunColor;
                    light.intensity = sunIntensity;
                }

            RenderSettings.fogColor = fogColor;
            RenderSettings.fogDensity = fogDensity;

            Logger.LogInfo("[Lighting] Beleuchtung gesetzt.");
        }
        // ── Objects ───────────────────────────────────────────────────────────

        internal void AddCustomTitleObjects()
        {
            if (titleAssetBundle == null)
            {
                Logger.LogError("[Objects] AssetBundle is null!");
                return;
            }

            // ── CHANGE HERE ──────────────────────────────────────────────────

            SpawnObjectsAsset("titlegen1", "TitleGen01",
                position: new Vector3(427f, 10f, 834f),
                rotation: Quaternion.Euler(-0.06f, -170.943f, -28.296f),
                scale: new Vector3(1f, 1f, 1f));
            SpawnObjectsAsset("titlecnpp1", "TitleCNPP01",
                position: new Vector3(-60.4f, -5f, 700.5f),
                rotation: Quaternion.Euler(0f, 0f, 0f),
                scale: new Vector3(1f, 1f, 1f));

            // ─────────────────────────────────────────────────────────────────

            Logger.LogInfo("[Objects] All assets placed.");
        }

        internal void SpawnObjectsAsset(string assetName, string instanceName,
                                       Vector3 position, Quaternion rotation, Vector3 scale)
        {
            GameObject prefab = titleAssetBundle.LoadAsset<GameObject>(assetName);
            if (prefab == null)
            {
                Logger.LogError($"[Objects] '{assetName}' not found in the bundle!");
                return;
            }

            GameObject instance = Instantiate(prefab);
            instance.name = instanceName;
            instance.transform.position = position;
            instance.transform.rotation = rotation;
            instance.transform.localScale = scale;

            Logger.LogInfo($"[Terrain] {assetName} placed at {position}");
        }

        private static IEnumerator LogProcess(WaitScreenHandler.WaitScreenTask task, string upcomingTask)
        {
            if (!string.IsNullOrEmpty(_previousLoadingTask))
            {
                Logger.LogInfo($"Finished task '{_previousLoadingTask}' ({Stopwatch.ElapsedMilliseconds}ms)");
            }

            _previousLoadingTask = upcomingTask;
            task.Status = $"Loading {upcomingTask}";
            yield return null;
            Stopwatch.Restart();
        }
        private static string GetAssetBundlePath(string assetBundleFileName)
        {
            return Path.Combine(Path.GetDirectoryName(Assembly.Location), "Assets", assetBundleFileName);
        }
    }
}