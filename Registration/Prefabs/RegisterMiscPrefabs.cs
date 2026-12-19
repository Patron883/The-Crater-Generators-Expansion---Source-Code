using CraterGeneratorsMod.Content.Items.Placeable;
using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using CraterGeneratorsMod.Mono.StoryContent;
using CraterGeneratorsMod.Mono.StoryContent.Teleports;
using CraterGeneratorsMod.Mono.Util;
using CraterGeneratorsMod.PrefabFiles.Decorations;
using CraterGeneratorsMod.PrefabFiles.Drones;
using CraterGeneratorsMod.PrefabFiles.StoryContent;
using CraterGeneratorsMod.PrefabFiles.StoryProps;
using CraterGeneratorsMod.PrefabFiles.StoryProps.Teleports;
using CraterGeneratorsMod.PrefabFiles.StoryProps.Terminals;
using CraterGeneratorsMod.Prefabs.Precursors;
using CraterGeneratorsMod.Prefabs.StoryProps;
using CraterGeneratorsMod.Registration.RegisterStory;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Handlers;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using System;
using UnityEngine;

namespace CraterGeneratorsMod.Registration.Prefabs
{
    public static class RegisterMiscPrefabs
    {
        public static UnityEngine.Color GensBiomesColor = new UnityEngine.Color(0f, 0f, 0f);
        public static UnityEngine.Color SCLsBiomesColor = new UnityEngine.Color(1f, 0.34f, 0.32f);
        public static void RegisterAllMiscPrefabs()
        {
            RegisterCustomPrefabFiles();
            RegisterPlacablePrefabs();
            RegisterCustomStoryThings();
            RegisterBiomes();
            //RegisterDrones();
            //RegisterCustomForceFieldPrefabsGLOBAL();
            RegisterCustomForceFieldPrefabsVERYFAR();
            RegisterKeyTerminals();
            RegisterPortals();
        }
        private static void RegisterCustomPrefabFiles()
        {
            PrefabFiles.StoryProps.GeneratorsBeacon.Register();
            PrefabFiles.VFX.LimanskFogGlobal.Register();
            PrefabFiles.VFX.LimanskFogVeryFar.Register();
            PrefabFiles.StoryProps.GeneratorsBeacon.Register();
            PrefabFiles.StoryProps.Bases.SurvivorsBase1.Register();
            PrefabFiles.StoryProps.Bases.SurvivorsBase2.Register();
            PrefabFiles.StoryProps.Bases.SurvivorsBase3.Register();
            PrefabFiles.Optimization.LowQualityDugaPrefab.Register();
            PrefabFiles.Optimization.LowQualityPripyatPrefab.Register();
            PrefabFiles.Optimization.LowQualityGeneratorsSpherePrefab.Register();
            PrefabFiles.Optimization.LowQualityCNPPPrefab.Register();
            PrefabFiles.Optimization.LowQualityCNPPIsland.Register();
            PrefabFiles.Optimization.LowQualityVT2TubePrefab.Register();
            PrefabFiles.Optimization.LowQualityUSSRBuilding.Register();
            PrefabFiles.Optimization.LowQualityUSSRDefaultHouse.Register();
            ExplodedChaesP.Register();
            ExplodedChaesPrefab.Register();
            ChaesLowDetailPrefab.Register();
            ChaesLowDetailP.Register();
            CraterGenerator1Global.Register();
            CraterGenerator1VeryFar.Register();
        }
        private static void RegisterKeyTerminals()
        {
            new CustomTabletTerminalPrefab<GeneratorsKeyTerminalBehaviour>("RedKeyTerminal",
                PrecursorKeyTerminal.PrecursorKeyType.PrecursorKey_Red)
            {
                ModifyComponent = c => c.associatedStoryGoal = StoryUtils.RedTabletForceFieldGoal
            }.Register();

            new CustomForceFieldPrefab("RedKeyForceField",
                () => Plugin.AssetBundle.LoadAsset<GameObject>("CustomForceFieldPrefab"),
                StoryUtils.RedTabletForceFieldGoal).Register();



            new CustomTabletTerminalPrefab<GeneratorsKeyTerminalBehaviour>("WhiteKeyTerminal",
                PrecursorKeyTerminal.PrecursorKeyType.PrecursorKey_White)
            {
                ModifyComponent = c => c.associatedStoryGoal = StoryUtils.WhiteTabletForceFieldGoal
            }.Register();

            new CustomForceFieldPrefab("WhiteKeyForceField",
                () => Plugin.AssetBundle.LoadAsset<GameObject>("CustomForceFieldPrefab"),
                StoryUtils.WhiteTabletForceFieldGoal).Register();



            new CustomTabletTerminalPrefab<GeneratorsKeyTerminalBehaviour>("WhiteKeyTerminal2",
                PrecursorKeyTerminal.PrecursorKeyType.PrecursorKey_White)
            {
                ModifyComponent = c => c.associatedStoryGoal = StoryUtils.WhiteTabletForceFieldGoal2
            }.Register();

            new CustomForceFieldPrefab("WhiteKeyForceField2",
                () => Plugin.AssetBundle.LoadAsset<GameObject>("CustomForceFieldPrefab"),
                StoryUtils.WhiteTabletForceFieldGoal2).Register();



            new CustomTabletTerminalPrefab<GeneratorsKeyTerminalBehaviour>("WhiteKeyTerminal3",
                PrecursorKeyTerminal.PrecursorKeyType.PrecursorKey_White)
            {
                ModifyComponent = c => c.associatedStoryGoal = StoryUtils.WhiteTabletForceFieldGoal3
            }.Register();

            new CustomForceFieldPrefab("WhiteKeyForceField3",
                () => Plugin.AssetBundle.LoadAsset<GameObject>("CustomForceFieldPrefab"),
                StoryUtils.WhiteTabletForceFieldGoal3).Register();



            new CustomTabletTerminalPrefab<GeneratorsKeyTerminalBehaviour>("WhiteKeyTerminal4",
                PrecursorKeyTerminal.PrecursorKeyType.PrecursorKey_White)
            {
                ModifyComponent = c => c.associatedStoryGoal = StoryUtils.WhiteTabletForceFieldGoal4
            }.Register();

            new CustomForceFieldPrefab("WhiteKeyForceField4",
                () => Plugin.AssetBundle.LoadAsset<GameObject>("CustomForceFieldPrefab"),
                StoryUtils.WhiteTabletForceFieldGoal4).Register();



            new CustomTabletTerminalPrefab<GeneratorsKeyTerminalBehaviour>("WhiteKeyTerminal5",
                PrecursorKeyTerminal.PrecursorKeyType.PrecursorKey_White)
            {
                ModifyComponent = c => c.associatedStoryGoal = StoryUtils.WhiteTabletForceFieldGoal5
            }.Register();

            new CustomForceFieldPrefab("WhiteKeyForceField5",
                () => Plugin.AssetBundle.LoadAsset<GameObject>("CustomForceFieldPrefab"),
                StoryUtils.WhiteTabletForceFieldGoal5).Register();



            new CustomTabletTerminalPrefab<GeneratorsKeyTerminalBehaviour>("WhiteKeyTerminal6",
                PrecursorKeyTerminal.PrecursorKeyType.PrecursorKey_White)
            {
                ModifyComponent = c => c.associatedStoryGoal = StoryUtils.WhiteTabletForceFieldGoal6
            }.Register();

            new CustomForceFieldPrefab("WhiteKeyForceField6",
                () => Plugin.AssetBundle.LoadAsset<GameObject>("CustomForceFieldPrefab"),
                StoryUtils.WhiteTabletForceFieldGoal6).Register();



            new CustomTabletTerminalPrefab<GeneratorsKeyTerminalBehaviour>("RedKeyTerminal2",
                PrecursorKeyTerminal.PrecursorKeyType.PrecursorKey_Red)
            {
                ModifyComponent = c => c.associatedStoryGoal = StoryUtils.RedTabletForceFieldGoal2
            }.Register();

            new CustomForceFieldPrefab("RedKeyForceField2",
                () => Plugin.AssetBundle.LoadAsset<GameObject>("CustomForceFieldPrefab"),
                StoryUtils.RedTabletForceFieldGoal2).Register();



            new CustomTabletTerminalPrefab<GeneratorsKeyTerminalBehaviour>("RedKeyTerminal3",
                PrecursorKeyTerminal.PrecursorKeyType.PrecursorKey_Red)
            {
                ModifyComponent = c => c.associatedStoryGoal = StoryUtils.RedTabletForceFieldGoal3
            }.Register();

            new CustomForceFieldPrefab("RedKeyForceField3",
                () => Plugin.AssetBundle.LoadAsset<GameObject>("CustomForceFieldPrefab"),
                StoryUtils.RedTabletForceFieldGoal3).Register();



            new CustomTabletTerminalPrefab<GeneratorsKeyTerminalBehaviour>("RedKeyTerminal4",
                PrecursorKeyTerminal.PrecursorKeyType.PrecursorKey_Red)
            {
                ModifyComponent = c => c.associatedStoryGoal = StoryUtils.RedTabletForceFieldGoal4
            }.Register();

            new CustomForceFieldPrefab("RedKeyForceField4",
                () => Plugin.AssetBundle.LoadAsset<GameObject>("CustomForceFieldPrefab"),
                StoryUtils.RedTabletForceFieldGoal4).Register();



            new CustomTabletTerminalPrefab<GeneratorsKeyTerminalBehaviour>("RedKeyTerminal5",
                PrecursorKeyTerminal.PrecursorKeyType.PrecursorKey_Red)
            {
                ModifyComponent = c => c.associatedStoryGoal = StoryUtils.RedTabletForceFieldGoal5
            }.Register();

            new CustomForceFieldPrefab("RedKeyForceField5",
                () => Plugin.AssetBundle.LoadAsset<GameObject>("CustomForceFieldPrefab"),
                StoryUtils.RedTabletForceFieldGoal5).Register();



            new CustomTabletTerminalPrefab<GeneratorsKeyTerminalBehaviour>("BlueKeyTerminalGenerators",
                PrecursorKeyTerminal.PrecursorKeyType.PrecursorKey_Blue)
            {
                ModifyComponent = c => c.associatedStoryGoal = StoryUtils.BlueTabletForceFieldGoal
            }.Register();

            new CustomForceFieldPrefab("BlueKeyForceFieldGenerators",
                () => Plugin.AssetBundle.LoadAsset<GameObject>("CustomForceFieldPrefab"),
                StoryUtils.BlueTabletForceFieldGoal).Register();



            new CustomTabletTerminalPrefab<GeneratorsKeyTerminalBehaviour>("BlueKeyTerminalGenerators2",
                PrecursorKeyTerminal.PrecursorKeyType.PrecursorKey_Blue)
            {
                ModifyComponent = c => c.associatedStoryGoal = StoryUtils.BlueTabletForceFieldGoal2
            }.Register();

            new CustomForceFieldPrefab("BlueKeyForceFieldGenerators2",
                () => Plugin.AssetBundle.LoadAsset<GameObject>("CustomForceFieldPrefab"),
                StoryUtils.BlueTabletForceFieldGoal2).Register();



            new CustomForceFieldPrefab("DisableGensForceFieldGenerators2",
                () => Plugin.AssetBundle.LoadAsset<GameObject>("CustomForceFieldPrefab"),
                StoryUtils.DisableGensForceFieldGoal).Register();



            new CustomForceFieldPrefab("NoTabletForceField",
                () => Plugin.AssetBundle.LoadAsset<GameObject>("CustomForceFieldPrefab"),
                StoryUtils.NoTabletForceFieldGoal).Register();



            new CustomForceFieldPrefab("NoTabletForceField2",
                () => Plugin.AssetBundle.LoadAsset<GameObject>("CustomForceFieldPrefab"),
                StoryUtils.NoTabletForceFieldGoal2).Register();


        }
        private static void RegisterPlacablePrefabs()
        {
            new Toy("MonolithBadgeCGMT", "MonolithBadgeCGM", "MonolithIcon", false).Register();
            new Toy("SinBadgeCGMT", "SinBadgeCGM", "SinIcon", false).Register();
            new Toy("RadioactiveSinBadgeCGMT", "RadioactiveSinBadgeCGM", "SinIcon", true).Register();
            new Toy("RadioactiveMonolithBadgeCGMT", "RadioactiveMonolithBadgeCGM", "MonolithIcon", true).Register();
            new Toy("CitadelEP1CGMT", "CitadelEP1CGMT", "CitadelEP1Icon", false).Register();
            new Toy("BetaCitadelCGMT", "BetaCitadelCGMT", "BetaCitadelIcon", false).Register();
            new Toy("WoDCGMT", "WoDCGMT", "WoDIcon", false).Register();
            new Toy("OldPortalGun1CGMT", "OldPortalGun1CGMT", "PRevolutionPortalGunIcon", false).Register();
            new Toy("OldPortalGun2CGMT", "OldPortalGun2CGMT", "PStoriesMelPortalGunIcon", false).Register();
            new Toy("GaussCannonCGMT", "GaussCannonCGMT", "GaussCannonIcon", false).Register();
            new Toy("BEARDetectorCGMT", "BEARDetectorCGMT", "BEARDetectorIcon", false).Register();
            new Toy("CNPPCGMT", "CNPPCGMT", "CNPPIcon", false).Register();
        }
        private static void RegisterCustomStoryThings()
        {
            new StaticPropPrefab("CodePart1", "CodePart1", LargeWorldEntity.CellLevel.Near).Register();
            new StaticPropPrefab("CodePart2", "CodePart2", LargeWorldEntity.CellLevel.Near).Register();
            new StaticPropPrefab("CodePart3-1", "CodePart3-1", LargeWorldEntity.CellLevel.Near).Register();
            new StaticPropPrefab("CodePart3-2", "CodePart3-2", LargeWorldEntity.CellLevel.Near).Register();
            new StaticPropPrefab("CodePart4-1", "CodePart4-1", LargeWorldEntity.CellLevel.Near).Register();
            new StaticPropPrefab("CodePart4-2", "CodePart4-2", LargeWorldEntity.CellLevel.Near).Register();

            new KeypadDoor("ColonelBaseDoor", "1986").Register();
            new KeypadDoor("X7AnomalyWreckDoor", "7469").Register();


            new AbandonedPda("BrainBurnerLog", "BrainBurnerLog").Register();
            new AbandonedPda("AlterraSurvivorsBaseLog1", "AlterraSurvivorsBaseLog1").Register();
            new AbandonedPda("AlterraSurvivorsBaseLog2", "AlterraSurvivorsBaseLog2").Register();
            new AbandonedPda("AlterraSurvivorsBaseLog3", "AlterraSurvivorsBaseLog3").Register();
            new AbandonedPda("AntennaLog", "AntennaLog").Register();
            new AbandonedPda("CNPPSurvivorLog1", "CNPPSurvivorLog1").Register();
            new AbandonedPda("CNPPSurvivorLog2", "CNPPSurvivorLog2").Register();
            new AbandonedPda("CNPPSurvivorLog3", "CNPPSurvivorLog3").Register();
            new AbandonedPda("CNPPSurvivorLog4", "CNPPSurvivorLog4").Register();
            new AbandonedPda("Sracophag3Personnel", "SracophagReport").Register();
            new AbandonedPda("BobCorpseLog", "BobCorpseLog").Register();


            new DataTerminal("PrecursorX0Terminal", Story.GoalType.Encyclopedia, "PrecursorX0Terminal", null, null, DataTerminal.TerminalType.A, null, null).Register();
            new DataTerminal("PrecursorX1Terminal", Story.GoalType.Encyclopedia, "PrecursorX1Terminal", null, null, DataTerminal.TerminalType.C, null, null).Register();
            new DataTerminal("PrecursorX7Terminal", Story.GoalType.Encyclopedia, "PrecursorX7Terminal", null, null, DataTerminal.TerminalType.B, null, null).Register();
            new DataTerminal("PrecursorSCLOutpostTerminalLog1Part1", Story.GoalType.Encyclopedia, "PrecursorSCLOutpostTerminalLog1Part1", null, null, DataTerminal.TerminalType.C, null, null).Register();
            new DataTerminal("PrecursorSCLOutpostTerminalLog1Part2", Story.GoalType.Encyclopedia, "PrecursorSCLOutpostTerminalLog1Part2", null, null, DataTerminal.TerminalType.C, null, null).Register();
            new DataTerminal("KharaaLog", Story.GoalType.Encyclopedia, "KharaaLog", null, null, DataTerminal.TerminalType.A, null, null).Register();
            new DataTerminal("GeneratorsTopTerminal", Story.GoalType.Encyclopedia, "GeneratorsTopTerminal", null, null, DataTerminal.TerminalType.B, null, null).Register();
            new DataTerminal("GeneratorsEntranceTerminal", Story.GoalType.Encyclopedia, "GeneratorsEntranceTerminal", null, null, DataTerminal.TerminalType.A, null, null).Register();
            new DataTerminal("SektorZeroWreckTerminal", Story.GoalType.Encyclopedia, "SektorZeroWreckTerminal", null, null, DataTerminal.TerminalType.C, null, null).Register();
            new DataTerminal("DisableGeneratorsTerminal", Story.GoalType.Story, "DisableGenerators1", null, null, DataTerminal.TerminalType.B, null, null).Register();
            new DataTerminal("ServiceFloorTerminal", Story.GoalType.Encyclopedia, "ServiceFloorTerminal", null, null, DataTerminal.TerminalType.B, null, null).Register();


            new GeneratorsWaypoint("GeneratorsWaypoint1", "Generators Entrance").Register();
        }
        private static void RegisterPortals()
        {
            new GeneratorsTeleporterPrefab("GeneratorsTeleporterTOSCL", new Vector3(-145.6f, -1006.7f, -1905.9f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsA).Register();
            new GeneratorsTeleporterPrefab("GeneratorsTeleporterTOGENS", new Vector3(-1580.7f, 842.8f, -1820.4f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsB).Register();
            new GeneratorsTeleporterPrefab("TeleporterWrongPMazeTP1", new Vector3(-2161.3f, 500.2f, -962.6f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsA).Register();
            new GeneratorsTeleporterPrefab("TeleporterWrongPMazeTP2", new Vector3(-1518.7f, -512.5f, -1997.2f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsB).Register();
            new GeneratorsTeleporterPrefab("TeleporterWrongPMazeTP3", new Vector3(194.6f, 1781f, -931.2f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsA).Register();
            new GeneratorsTeleporterPrefab("TeleporterTruePMazeTP", new Vector3(-1625.9f, 11.1f, -2092.8f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsB).Register();
            new GeneratorsTeleporterPrefab("TeleporterUnknownRoomToX0", new Vector3(-1633.1f, -1140.3f, -1834f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsB).Register();
            new GeneratorsTeleporterPrefab("TeleporterWrongPMazeTP2ToAnomalinsk", new Vector3(-1601f, -1068.4f, -2043f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsA).Register();
            new GeneratorsTeleporterPrefab("TeleporterWrongPMazeTP1ToAnomalinsk1", new Vector3(-1567.3f, -1067.3f, -1831.3f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsB).Register();
            new GeneratorsTeleporterPrefab("TeleporterWrongPMazeTP1ToAnomalinsk2", new Vector3(-1601.1f, -1082.5f, -2045.1f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsB).Register();
            new GeneratorsTeleporterPrefab("TeleporterWrongPMazeTP3ToAnomalinsk", new Vector3(-1661.2f, -1085.8f, -1998.8f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsA).Register();
            new GeneratorsTeleporterPrefab("TeleporterX7ToTPMaze", new Vector3(-1613.6f, -1052.9f, -1838.9f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsA).Register();
            new GeneratorsTeleporterPrefab("TeleporterTOPToDisableGensRoom", new Vector3(-1695.6f, 43.2f, -1983f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsB).Register();
            new GeneratorsTeleporterPrefab("TeleporterDisableGensRoomToTOP", new Vector3(-1642f, 964.2f, -1885.7f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsA).Register();
            new GeneratorsTeleporterPrefab("TeleporterTOPtoTOPelevator", new Vector3(-1546f, 929.8f, -1911.1f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsA).Register();
            new GeneratorsTeleporterPrefab("TeleporterX7ToCloseToTOP", new Vector3(-1619f, 822.3f, -1914.4f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsA).Register();
            new GeneratorsTeleporterPrefab("TeleporterCloseToTOPToX7", new Vector3(-1600.6f, 63.3f, -2008.6f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsB).Register();
            new GeneratorsTeleporterPrefab("TeleporterCTTtoTAPW1", new Vector3(-1796.6f, 979f, -2108.4f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsB).Register();
            new GeneratorsTeleporterPrefab("TeleporterTAPW1toCTT", new Vector3(-1614.9f, 844.5f, -1807.3f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsA).Register();
            new GeneratorsTeleporterPrefab("TeleporterCTTtoTAPW2", new Vector3(-1907.7f, 1056.3f, -1790.3f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsA).Register();
            new GeneratorsTeleporterPrefab("TeleporterCTTtoTOPElevator", new Vector3(-1559.1f, 784.1f, -1828.2f), LargeWorldEntity.CellLevel.Medium, GeneratorsTeleporterPrefab.TeleportType.GeneratorsB).Register();
        }
        private static void RegisterBiomes()
        {
            var limanskBiomeSettings = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
                new UnityEngine.Color(1, 1, 1, 1), 0.1f, new UnityEngine.Color(0, 0.216f, 0.196f),
                0.3f, 100f, 0.4f, 0.2f, -20f);
            BiomeHandler.RegisterBiome("limansk", limanskBiomeSettings,
                new BiomeHandler.SkyReference("SkyMountains"));

            var limanskBiomePrefab = new CustomPrefab(PrefabInfo.WithTechType("LimanskBiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var limanskBiomeTemplate = new AtmosphereVolumeTemplate(limanskBiomePrefab.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "limansk", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            limanskBiomePrefab.SetGameObject(limanskBiomeTemplate);
            limanskBiomePrefab.Register();

            var unit1BiomeSettings = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
                new UnityEngine.Color(1, 1, 1, 1), 0.2f, new UnityEngine.Color(0, 0.216f, 0.196f),
                0.7f, 100f, 1f, 1f, 10f);
            BiomeHandler.RegisterBiome("unit1", unit1BiomeSettings,
                new BiomeHandler.SkyReference("SkyMountains"));

            var unit1BiomePrefab = new CustomPrefab(PrefabInfo.WithTechType("CNPPUnit1BiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var unit1BiomeTemplate = new AtmosphereVolumeTemplate(unit1BiomePrefab.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "unit1", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            unit1BiomePrefab.SetGameObject(unit1BiomeTemplate);
            unit1BiomePrefab.Register();

            var unit2BiomeSettings = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
                new UnityEngine.Color(1, 1, 1, 1), 0.2f, new UnityEngine.Color(0, 0.216f, 0.196f),
                0.7f, 100f, 1f, 1f, 10f);
            BiomeHandler.RegisterBiome("unit2", unit2BiomeSettings,
                new BiomeHandler.SkyReference("SkyMountains"));

            var unit2BiomePrefab = new CustomPrefab(PrefabInfo.WithTechType("CNPPUnit2BiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var unit2BiomeTemplate = new AtmosphereVolumeTemplate(unit2BiomePrefab.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "unit2", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            unit2BiomePrefab.SetGameObject(unit2BiomeTemplate);
            unit2BiomePrefab.Register();

            var unit3BiomeSettings = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
                new UnityEngine.Color(1, 1, 1, 1), 0.2f, new UnityEngine.Color(0, 0.216f, 0.196f),
                0.7f, 100f, 1f, 1f, 10f);
            BiomeHandler.RegisterBiome("unit3", unit3BiomeSettings,
                new BiomeHandler.SkyReference("SkyMountains"));

            var unit3BiomePrefab = new CustomPrefab(PrefabInfo.WithTechType("CNPPUnit3BiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var unit3BiomeTemplate = new AtmosphereVolumeTemplate(unit3BiomePrefab.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "unit3", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            unit3BiomePrefab.SetGameObject(unit3BiomeTemplate);
            unit3BiomePrefab.Register();

            var unit4BiomeSettings = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
                new UnityEngine.Color(1, 1, 1, 1), 0.5f, new UnityEngine.Color(0, 0.216f, 0.196f),
                0.6f, 100f, 0.63f, 0.5f, -2f);
            BiomeHandler.RegisterBiome("sarcophagus", unit4BiomeSettings,
                new BiomeHandler.SkyReference("SkyMountains"));

            var unit4BiomePrefab = new CustomPrefab(PrefabInfo.WithTechType("CNPPSarcophagusBiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var unit4BiomeTemplate = new AtmosphereVolumeTemplate(unit4BiomePrefab.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "sarcophagus", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            unit4BiomePrefab.SetGameObject(unit4BiomeTemplate);
            unit4BiomePrefab.Register();

            var cBBiomeSettings = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
                new UnityEngine.Color(1, 1, 1, 1), 0.5f, new UnityEngine.Color(0, 0.216f, 0.196f),
                0.6f, 100f, 0.8f, 0.5f, -2f);
            BiomeHandler.RegisterBiome("colonelbase", cBBiomeSettings,
                new BiomeHandler.SkyReference("SkyMountains"));

            var cBBiomePrefab = new CustomPrefab(PrefabInfo.WithTechType("CNPPColonelBaseBiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var cBBiomeTemplate = new AtmosphereVolumeTemplate(cBBiomePrefab.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "colonelbase", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            cBBiomePrefab.SetGameObject(cBBiomeTemplate);
            cBBiomePrefab.Register();

            var cFBiomeSettings = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
                new UnityEngine.Color(1, 1, 1, 1), 0.5f, new UnityEngine.Color(0, 0.6f, 0.14f),
                1f, 100f, 1f, 0.8f, 20f);
            BiomeHandler.RegisterBiome("concreteforest", cFBiomeSettings,
                new BiomeHandler.SkyReference("SkyMountains"));

            var cFBiomePrefab = new CustomPrefab(PrefabInfo.WithTechType("CNPPConcreteForestBiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var cFBiomeTemplate = new AtmosphereVolumeTemplate(cFBiomePrefab.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "concreteforest", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            cFBiomePrefab.SetGameObject(cFBiomeTemplate);
            cFBiomePrefab.Register();

            var bBBiomeSettings = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
                new UnityEngine.Color(1, 1, 1, 1), 0.5f, SCLsBiomesColor,
                1f, 100f, 0.6f, 0.7f, -12f);
            BiomeHandler.RegisterBiome("brainburner", bBBiomeSettings,
                new BiomeHandler.SkyReference("SkyMountains"));

            var bBBiomePrefab = new CustomPrefab(PrefabInfo.WithTechType("CNPPBrainBurnerBiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var bBBiomeTemplate = new AtmosphereVolumeTemplate(bBBiomePrefab.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "brainburner", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            bBBiomePrefab.SetGameObject(bBBiomeTemplate);
            bBBiomePrefab.Register();

            var kGSCLBiomeSettingsG = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
                new UnityEngine.Color(1, 1, 1, 1), 0.5f, SCLsBiomesColor,
                1f, 100f, 0.6f, 0.7f, -12f);
            BiomeHandler.RegisterBiome("gensinglecell", kGSCLBiomeSettingsG,
                new BiomeHandler.SkyReference("SkyMountains"));

            var kGSCLBiomePrefabG = new CustomPrefab(PrefabInfo.WithTechType("KalliesSCLGeneratorsVolume-GLOBAL").WithFolderPath(CgmPrefabFolders.Biomes));
            var kGSCLBiomeTemplateG = new AtmosphereVolumeTemplate(kGSCLBiomePrefabG.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "gensinglecell", 1, LargeWorldEntity.CellLevel.Global)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            kGSCLBiomePrefabG.SetGameObject(kGSCLBiomeTemplateG);
            kGSCLBiomePrefabG.Register();

            var kGSCLBiomeSettingsVF = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
                new UnityEngine.Color(1, 1, 1, 1), 0.5f, SCLsBiomesColor,
                0.04f, 40f, 0.8f, 0.9f, -15f);
            BiomeHandler.RegisterBiome("gensinglecell", kGSCLBiomeSettingsVF,
                new BiomeHandler.SkyReference("SkyMountains"));

            var kGSCLBiomePrefabVF = new CustomPrefab(PrefabInfo.WithTechType("KalliesSCLGeneratorsVolume-VERYFAR").WithFolderPath(CgmPrefabFolders.Biomes));
            var kGSCLBiomeTemplateVF = new AtmosphereVolumeTemplate(kGSCLBiomePrefabVF.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "gensinglecell", 1, LargeWorldEntity.CellLevel.VeryFar);
                BiomeHandler.AddBiomeAmbience("gensinglecell", AudioUtils.GetFmodAsset("SCL_Ambience"),
                FMODGameParams.InteriorState.Always);

            kGSCLBiomePrefabVF.SetGameObject(kGSCLBiomeTemplateVF);
            kGSCLBiomePrefabVF.Register();




            #region GensBiomes

            var GensBiomeSettings14 = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
            new UnityEngine.Color(1, 1, 1, 1), 0.5f, GensBiomesColor,
            1f, 100f, 0.6f, 0.7f, 6f);
            BiomeHandler.RegisterBiome("closetothetopgens", GensBiomeSettings14,
                new BiomeHandler.SkyReference("SkyMountains"));

            var GensBiomePrefab14 = new CustomPrefab(PrefabInfo.WithTechType("CloseToTheTopGeneratorsBiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var GensBiomeTemplate14 = new AtmosphereVolumeTemplate(GensBiomePrefab14.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "closetothetopgens", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            GensBiomePrefab14.SetGameObject(GensBiomeTemplate14);
            GensBiomePrefab14.Register();


            var GensBiomeSettings13 = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
            new UnityEngine.Color(1, 1, 1, 1), 0.5f, GensBiomesColor,
            1f, 100f, 0.6f, 0.7f, 6f);
            BiomeHandler.RegisterBiome("unknownroom", GensBiomeSettings13,
                new BiomeHandler.SkyReference("SkyMountains"));

            var GensBiomePrefab13 = new CustomPrefab(PrefabInfo.WithTechType("UnknownRoomBiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var GensBiomeTemplate13 = new AtmosphereVolumeTemplate(GensBiomePrefab13.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "unknownroom", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            GensBiomePrefab13.SetGameObject(GensBiomeTemplate13);
            GensBiomePrefab13.Register();


            var GensBiomeSettings12 = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
            new UnityEngine.Color(1, 1, 1, 1), 0.5f, GensBiomesColor,
            1f, 100f, 0.6f, 0.7f, 6f);
            BiomeHandler.RegisterBiome("generatorstop", GensBiomeSettings12,
                new BiomeHandler.SkyReference("SkyMountains"));

            var GensBiomePrefab12 = new CustomPrefab(PrefabInfo.WithTechType("GeneratorsTopBiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var GensBiomeTemplate12 = new AtmosphereVolumeTemplate(GensBiomePrefab12.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "generatorstop", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            GensBiomePrefab12.SetGameObject(GensBiomeTemplate12);
            GensBiomePrefab12.Register();


            var GensBiomeSettings11 = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
            new UnityEngine.Color(1, 1, 1, 1), 0.5f, GensBiomesColor,
            1f, 100f, 0.6f, 0.7f, 6f);
            BiomeHandler.RegisterBiome("rightportalmaze", GensBiomeSettings11,
                new BiomeHandler.SkyReference("SkyMountains"));

            var GensBiomePrefab11 = new CustomPrefab(PrefabInfo.WithTechType("RightPortalMazeBiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var GensBiomeTemplate11 = new AtmosphereVolumeTemplate(GensBiomePrefab11.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "rightportalmaze", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            GensBiomePrefab11.SetGameObject(GensBiomeTemplate11);
            GensBiomePrefab11.Register();


            var GensBiomeSettings10 = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
            new UnityEngine.Color(1, 1, 1, 1), 0.5f, GensBiomesColor,
            1f, 100f, 0.6f, 0.7f, 6f);
            BiomeHandler.RegisterBiome("portalsmaze", GensBiomeSettings10,
                new BiomeHandler.SkyReference("SkyMountains"));

            var GensBiomePrefab10 = new CustomPrefab(PrefabInfo.WithTechType("PortalsMazeBiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var GensBiomeTemplate10 = new AtmosphereVolumeTemplate(GensBiomePrefab10.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "portalsmaze", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            GensBiomePrefab10.SetGameObject(GensBiomeTemplate10);
            GensBiomePrefab10.Register();


            var GensBiomeSettings9 = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
            new UnityEngine.Color(1, 1, 1, 1), 0.5f, GensBiomesColor,
            1f, 100f, 0.6f, 0.7f, 6f);
            BiomeHandler.RegisterBiome("genstosclportal", GensBiomeSettings9,
                new BiomeHandler.SkyReference("SkyMountains"));

            var GensBiomePrefab9 = new CustomPrefab(PrefabInfo.WithTechType("GeneratorsToSCLPortalBiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var GensBiomeTemplate9 = new AtmosphereVolumeTemplate(GensBiomePrefab9.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "genstosclportal", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            GensBiomePrefab9.SetGameObject(GensBiomeTemplate9);
            GensBiomePrefab9.Register();


            var GensBiomeSettings8 = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
            new UnityEngine.Color(1, 1, 1, 1), 0.5f, GensBiomesColor,
            1f, 100f, 0.6f, 0.7f, 6f);
            BiomeHandler.RegisterBiome("wrongpmazetp3", GensBiomeSettings8,
                new BiomeHandler.SkyReference("SkyMountains"));

            var GensBiomePrefab8 = new CustomPrefab(PrefabInfo.WithTechType("WrongPortalMazeTeleport3BiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var GensBiomeTemplate8 = new AtmosphereVolumeTemplate(GensBiomePrefab8.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "wrongpmazetp3", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            GensBiomePrefab8.SetGameObject(GensBiomeTemplate8);
            GensBiomePrefab8.Register();


            var GensBiomeSettings6 = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
            new UnityEngine.Color(1, 1, 1, 1), 0.5f, GensBiomesColor,
            1f, 100f, 0.6f, 0.7f, 6f);
            BiomeHandler.RegisterBiome("wrongpmazetp2", GensBiomeSettings6,
                new BiomeHandler.SkyReference("SkyMountains"));

            var GensBiomePrefab6 = new CustomPrefab(PrefabInfo.WithTechType("WrongPortalMazeTeleport2BiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var GensBiomeTemplate6 = new AtmosphereVolumeTemplate(GensBiomePrefab6.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "wrongpmazetp2", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            GensBiomePrefab6.SetGameObject(GensBiomeTemplate6);
            GensBiomePrefab6.Register();


            var GensBiomeSettings5 = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
            new UnityEngine.Color(1, 1, 1, 1), 0.5f, GensBiomesColor,
            1f, 100f, 0.6f, 0.7f, 6f);
            BiomeHandler.RegisterBiome("wrongpmazetp1", GensBiomeSettings5,
                new BiomeHandler.SkyReference("SkyMountains"));

            var GensBiomePrefab5 = new CustomPrefab(PrefabInfo.WithTechType("WrongPortalMazeTeleport1BiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var GensBiomeTemplate5 = new AtmosphereVolumeTemplate(GensBiomePrefab5.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "wrongpmazetp1", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            GensBiomePrefab5.SetGameObject(GensBiomeTemplate5);
            GensBiomePrefab5.Register();


            var GensBiomeSettings4 = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
            new UnityEngine.Color(1, 1, 1, 1), 0.5f, GensBiomesColor,
            1f, 100f, 0.6f, 0.7f, 6f);
            BiomeHandler.RegisterBiome("generatorsx7lab", GensBiomeSettings4,
                new BiomeHandler.SkyReference("SkyMountains"));

            var GensBiomePrefab4 = new CustomPrefab(PrefabInfo.WithTechType("GeneratorsX7LabBiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var GensBiomeTemplate4 = new AtmosphereVolumeTemplate(GensBiomePrefab4.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "generatorsx7lab", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            GensBiomePrefab4.SetGameObject(GensBiomeTemplate4);
            GensBiomePrefab4.Register();


            var GensBiomeSettings3 = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
            new UnityEngine.Color(1, 1, 1, 1), 0.5f, GensBiomesColor,
            1f, 100f, 0.6f, 0.7f, 6f);
            BiomeHandler.RegisterBiome("generatorsx0lab", GensBiomeSettings3,
                new BiomeHandler.SkyReference("SkyMountains"));

            var GensBiomePrefab3 = new CustomPrefab(PrefabInfo.WithTechType("GeneratorsX0LabBiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var GensBiomeTemplate3 = new AtmosphereVolumeTemplate(GensBiomePrefab3.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "generatorsx0lab", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            GensBiomePrefab3.SetGameObject(GensBiomeTemplate3);
            GensBiomePrefab3.Register();


            var GensBiomeSettings2 = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
            new UnityEngine.Color(1, 1, 1, 1), 0.5f, GensBiomesColor,
            1f, 100f, 1f, 0.7f, 6f);
            BiomeHandler.RegisterBiome("generatorshall", GensBiomeSettings2,
                new BiomeHandler.SkyReference("SkyMountains"));

            var GensBiomePrefab2 = new CustomPrefab(PrefabInfo.WithTechType("GeneratorsHallBiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var GensBiomeTemplate2 = new AtmosphereVolumeTemplate(GensBiomePrefab2.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "generatorshall", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            GensBiomePrefab2.SetGameObject(GensBiomeTemplate2);
            GensBiomePrefab2.Register();


            var GensBiomeSettings1 = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
            new UnityEngine.Color(1, 1, 1, 1), 0.5f, GensBiomesColor,
            1f, 100f, 0.6f, 0.7f, 6f);
            BiomeHandler.RegisterBiome("sclbaseteleport", GensBiomeSettings1,
                new BiomeHandler.SkyReference("SkyMountains"));

            var GensBiomePrefab1 = new CustomPrefab(PrefabInfo.WithTechType("SCLBaseTeleportBiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var GensBiomeTemplate1 = new AtmosphereVolumeTemplate(GensBiomePrefab1.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "sclbaseteleport", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            GensBiomePrefab1.SetGameObject(GensBiomeTemplate1);
            GensBiomePrefab1.Register();

            var GensBiomeSettings = BiomeUtils.CreateBiomeSettings(new Vector3(100, 18.3f, 3.5f), 1f,
            new UnityEngine.Color(1, 1, 1, 1), 0.5f, GensBiomesColor,
            1f, 100f, 0.6f, 0.7f, 6f);
            BiomeHandler.RegisterBiome("generatorsentrance", GensBiomeSettings,
                new BiomeHandler.SkyReference("SkyMountains"));

            var GensBiomePrefab = new CustomPrefab(PrefabInfo.WithTechType("GeneratorsEntranceBiomeVolume").WithFolderPath(CgmPrefabFolders.Biomes));
            var GensBiomeTemplate = new AtmosphereVolumeTemplate(GensBiomePrefab.Info,
                AtmosphereVolumeTemplate.VolumeShape.Sphere, "generatorsentrance", 1, LargeWorldEntity.CellLevel.VeryFar)
            {
                ModifyPrefab = obj =>
                {
                    obj.AddTriggerCollider(0.5f);
                }
            };
            GensBiomePrefab.SetGameObject(GensBiomeTemplate);
            GensBiomePrefab.Register();
            #endregion
        }
        private static void RegisterCustomForceFieldPrefabsVERYFAR()
        {
            CustomPrefab customPrefab01 = new CustomPrefab(PrefabInfo.WithTechType("ForceFieldBlockCGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
            customPrefab01.SetGameObject(delegate ()
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ForceFieldBlock"));
                PrefabUtils.AddBasicComponents(gameObject, customPrefab01.Info.ClassID, customPrefab01.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
                MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                lod.renderDistance = 240f;

                var blockRenderer = gameObject.GetComponentInChildren<Renderer>();
                if (blockRenderer != null)
                {
                    Material blockMat = new Material(MaterialUtils.ForceFieldMaterial);
                    blockRenderer.material = blockMat;
                }
                else
                {
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                }

                return gameObject;
            });
            customPrefab01.Register();
            CustomPrefab customPrefab = new CustomPrefab(PrefabInfo.WithTechType("MiniForceFieldBlockCGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
            customPrefab.SetGameObject(delegate ()
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MiniForceFieldBlock"));
                PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
                MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                lod.renderDistance = 240f;

                var blockRenderer = gameObject.GetComponentInChildren<Renderer>();
                if (blockRenderer != null)
                {
                    Material blockMat = new Material(MaterialUtils.ForceFieldMaterial);
                    blockRenderer.material = blockMat;
                }
                else
                {
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                }

                return gameObject;
            });
            customPrefab.Register();
            CustomPrefab customPrefab0 = new CustomPrefab(PrefabInfo.WithTechType("ForceFieldSphereCGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
            customPrefab0.SetGameObject(delegate ()
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("FieldSphere"));
                PrefabUtils.AddBasicComponents(gameObject, customPrefab0.Info.ClassID, customPrefab0.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
                MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                lod.renderDistance = 240f;

                var blockRenderer = gameObject.GetComponentInChildren<Renderer>();
                if (blockRenderer != null)
                {
                    Material blockMat = new Material(MaterialUtils.ForceFieldMaterial);
                    blockRenderer.material = blockMat;
                }
                else
                {
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                }

                return gameObject;
            });
            customPrefab0.Register();
            CustomPrefab customPrefab1 = new CustomPrefab(PrefabInfo.WithTechType("MiniForceFieldSphereCGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
            customPrefab1.SetGameObject(delegate ()
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MiniFieldSphere"));
                PrefabUtils.AddBasicComponents(gameObject, customPrefab1.Info.ClassID, customPrefab1.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
                MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                lod.renderDistance = 240f;

                var blockRenderer = gameObject.GetComponentInChildren<Renderer>();
                if (blockRenderer != null)
                {
                    Material blockMat = new Material(MaterialUtils.ForceFieldMaterial);
                    blockRenderer.material = blockMat;
                }
                else
                {
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                }

                return gameObject;
            });
            customPrefab1.Register();
            CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("StasisFieldBlockCGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
            customPrefab2.SetGameObject(delegate ()
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ForceFieldBlock"));
                PrefabUtils.AddBasicComponents(gameObject, customPrefab2.Info.ClassID, customPrefab2.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
                MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                lod.renderDistance = 240f;

                var blockRenderer = gameObject.GetComponentInChildren<Renderer>();
                if (blockRenderer != null)
                {
                    Material blockMat = new Material(MaterialUtils.StasisFieldMaterial);
                    blockRenderer.material = blockMat;
                }
                else
                {
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                }

                return gameObject;
            });
            customPrefab2.Register();
            CustomPrefab customPrefab3 = new CustomPrefab(PrefabInfo.WithTechType("MiniStasisFieldBlockCGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
            customPrefab3.SetGameObject(delegate ()
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MiniForceFieldBlock"));
                PrefabUtils.AddBasicComponents(gameObject, customPrefab3.Info.ClassID, customPrefab3.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
                MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                lod.renderDistance = 240f;

                var blockRenderer = gameObject.GetComponentInChildren<Renderer>();
                if (blockRenderer != null)
                {
                    Material blockMat = new Material(MaterialUtils.StasisFieldMaterial);
                    blockRenderer.material = blockMat;
                }
                else
                {
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                }

                return gameObject;
            });
            customPrefab3.Register();
            CustomPrefab customPrefab4 = new CustomPrefab(PrefabInfo.WithTechType("StasisFieldSphereCGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
            customPrefab4.SetGameObject(delegate ()
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("FieldSphere"));
                PrefabUtils.AddBasicComponents(gameObject, customPrefab4.Info.ClassID, customPrefab4.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
                MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                lod.renderDistance = 240f;

                var blockRenderer = gameObject.GetComponentInChildren<Renderer>();
                if (blockRenderer != null)
                {
                    Material blockMat = new Material(MaterialUtils.StasisFieldMaterial);
                    blockRenderer.material = blockMat;
                }
                else
                {
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                }

                return gameObject;
            });
            customPrefab4.Register();
            CustomPrefab customPrefab5 = new CustomPrefab(PrefabInfo.WithTechType("MiniStasisFieldSphereCGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
            customPrefab5.SetGameObject(delegate ()
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MiniFieldSphere"));
                PrefabUtils.AddBasicComponents(gameObject, customPrefab5.Info.ClassID, customPrefab5.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
                MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                lod.renderDistance = 240f;

                var blockRenderer = gameObject.GetComponentInChildren<Renderer>();
                if (blockRenderer != null)
                {
                    Material blockMat = new Material(MaterialUtils.StasisFieldMaterial);
                    blockRenderer.material = blockMat;
                }
                else
                {
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                }

                return gameObject;
            });
            customPrefab5.Register();
            CustomPrefab customPrefab6 = new CustomPrefab(PrefabInfo.WithTechType("StasisFieldBlockGreenCGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
            customPrefab6.SetGameObject(delegate ()
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ForceFieldBlock"));
                PrefabUtils.AddBasicComponents(gameObject, customPrefab6.Info.ClassID, customPrefab6.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
                MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                lod.renderDistance = 240f;

                var blockRenderer = gameObject.GetComponentInChildren<Renderer>();
                if (blockRenderer != null)
                {
                    Material blockMat = new Material(MaterialUtils.StasisFieldMaterial);
                    blockMat.SetVector("_Color", new Vector4(0.4039f, 1.0000f, 0.5462f, 1.0000f));
                    blockRenderer.material = blockMat;
                }
                else
                {
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                }

                return gameObject;
            });
            customPrefab6.Register();
            CustomPrefab customPrefab7 = new CustomPrefab(PrefabInfo.WithTechType("MiniStasisFieldBlockGreenCGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
            customPrefab7.SetGameObject(delegate ()
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MiniForceFieldBlock"));
                PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
                MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                lod.renderDistance = 240f;

                var blockRenderer = gameObject.GetComponentInChildren<Renderer>();
                if (blockRenderer != null)
                {
                    Material blockMat = new Material(MaterialUtils.StasisFieldMaterial);
                    blockMat.SetVector("_Color", new Vector4(0.4039f, 1.0000f, 0.5462f, 1.0000f));
                    blockRenderer.material = blockMat;
                }
                else
                {
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                }

                return gameObject;
            });
            customPrefab7.Register();
            CustomPrefab customPrefab8 = new CustomPrefab(PrefabInfo.WithTechType("StasisFieldSphereGreenCGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
            customPrefab8.SetGameObject(delegate ()
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("FieldSphere"));
                PrefabUtils.AddBasicComponents(gameObject, customPrefab8.Info.ClassID, customPrefab8.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
                MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                lod.renderDistance = 240f;

                var blockRenderer = gameObject.GetComponentInChildren<Renderer>();
                if (blockRenderer != null)
                {
                    Material blockMat = new Material(MaterialUtils.StasisFieldMaterial);
                    blockMat.SetVector("_Color", new Vector4(0.4039f, 1.0000f, 0.5462f, 1.0000f));
                    blockRenderer.material = blockMat;
                }
                else
                {
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                }

                return gameObject;
            });
            customPrefab8.Register();
            CustomPrefab customPrefab9 = new CustomPrefab(PrefabInfo.WithTechType("MiniStasisFieldSphereGreenCGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
            customPrefab9.SetGameObject(delegate ()
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MiniFieldSphere"));
                PrefabUtils.AddBasicComponents(gameObject, customPrefab9.Info.ClassID, customPrefab9.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
                MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                lod.renderDistance = 240f;

                var blockRenderer = gameObject.GetComponentInChildren<Renderer>();
                if (blockRenderer != null)
                {
                    Material blockMat = new Material(MaterialUtils.StasisFieldMaterial);
                    blockMat.SetVector("_Color", new Vector4(0.4039f, 1.0000f, 0.5462f, 1.0000f));
                    blockRenderer.material = blockMat;
                }
                else
                {
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                }

                return gameObject;
            });
            customPrefab9.Register();
        }
    }
}