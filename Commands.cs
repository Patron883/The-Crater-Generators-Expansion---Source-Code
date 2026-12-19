using CraterGeneratorsMod.Mono.CinematicEvents;
using CraterGeneratorsMod.Registration.RegisterStory;
using Nautilus.Commands;
using Nautilus.Handlers;
using Nautilus.Utility;
using Newtonsoft.Json;
using Story;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace CraterGeneratorsMod;

public static class Commands
{
    public static void RegisterTeleportCommands()
    {
        ConsoleCommandsHandler.AddBiomeTeleportPosition("sarcophagus", new Vector3(224.4f, 61.6f, -1917.1f));
        ConsoleCommandsHandler.AddBiomeTeleportPosition("unit3", new Vector3(336.2f, 16.5f, -1892.7f));
        ConsoleCommandsHandler.AddBiomeTeleportPosition("unit2", new Vector3(603, 20.1f, -1829));
        ConsoleCommandsHandler.AddBiomeTeleportPosition("unit1", new Vector3(779.7f, 20.5f, -1780.6f));
        ConsoleCommandsHandler.AddBiomeTeleportPosition("colonelbase", new Vector3(-1314.9f, -315.1f, -598.9f));
        ConsoleCommandsHandler.AddBiomeTeleportPosition("limansk", new Vector3(1731.2f, 235.3f, -923.9f));
    }

    [ConsoleCommand("disablegenerators")]
    public static void DisableGenerators()
    {
        StoryUtils.DisableGensForceField.Trigger();
        StoryUtils.DisableGeneratorsLog.Trigger();
        DisableGeneratorsCinematic.PlayCinematic();
    }
}
