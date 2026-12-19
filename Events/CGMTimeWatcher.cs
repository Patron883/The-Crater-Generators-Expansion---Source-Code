using BepInEx;
using Nautilus.Handlers;
using Story;
using System.Collections;
using CraterGeneratorsMod.Data;
using UnityEngine;
using UnityEngine.Audio;
using UWE;

namespace CraterGeneratorsMod.Events
{
    public class CGMTimeWatcher : MonoBehaviour
    {
        private const float SecondsPerDay = 1200f;

        private const string GlobalElecVFXPrefabName1 = "Elec1-GLOBAL";
        private GameObject _elecFx1;

        private const string GlobalElecVFXPrefabName2 = "Elec2-GLOBAL";
        private GameObject _elecFx2;


        private const float SecondsForLog = 80f;

        private void Start()
        {
            Plugin.Logger.LogInfo("[CGM] Time Watcher started");
        }

        private void Update()
        {
            if (DayNightCycle.main == null || DataSaver.SaveData == null)
                return;

            float timePassed = DayNightCycle.main.timePassedAsFloat;
            int currentDay = Mathf.FloorToInt(timePassed / SecondsPerDay);

            if (currentDay != DataSaver.SaveData.lastCheckedDay)
                DataSaver.SaveData.lastCheckedDay = currentDay;
        }
    }
}
