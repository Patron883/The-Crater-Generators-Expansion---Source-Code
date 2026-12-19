using UnityEngine;
using Nautilus.Handlers;
using System.Collections;
using CraterGeneratorsMod;
using CraterGeneratorsMod.Events;

namespace CraterGeneratorsMod.Data
{
    public static class DataSaver
    {
        public static SaveData SaveData;
        private static bool initialized;

        public static void Patch()
        {
            Plugin.Logger.LogInfo("[CGM] DataSaver Patch");

            SaveData = SaveDataHandler.RegisterSaveDataCache<SaveData>();

            UWE.CoroutineHost.StartCoroutine(WaitForWorld());
        }

        private static IEnumerator WaitForWorld()
        {
            while (Player.main == null || DayNightCycle.main == null)
                yield return null;

            if (initialized)
                yield break;

            initialized = true;

            Plugin.Logger.LogInfo("[CGM] World loaded, creating TimeWatcher");

            var go = new GameObject("CGM_TimeWatcher");
            Object.DontDestroyOnLoad(go);
            go.AddComponent<CGMTimeWatcher>();
        }
    }
}
