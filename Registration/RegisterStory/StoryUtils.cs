using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Events;
using CraterGeneratorsMod.Goals;
using CraterGeneratorsMod.Mono.CinematicEvents;
using Nautilus;
using Nautilus.Handlers;
using Nautilus.Utility;
using Story;
using System.Drawing;
using System.Security.Cryptography;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace CraterGeneratorsMod.Registration.RegisterStory;

public static partial class StoryUtils
{
    public const string PdaVoiceBus = "bus:/master/SFX_for_pause/all_no_pda_pause/all_voice_no_pda_pause/aI_voice";
    #region Goals
    public static StoryGoal GeneratorsSignalGoal { get; private set; }
    public static StoryGoal ColonelSignalGoal { get; private set; }
    public static StoryGoal LimanskLabSignalGoal { get; private set; }
    public static StoryGoal Limansk { get; set; }
    public static StoryGoal VoidGoal { get; set; }
    public static StoryGoal ColonelBasePlateaus { get; set; }
    public static StoryGoal ColonelBaseCaveGoal { get; set; }
    public static StoryGoal ColonelBaseCave { get; set; }
    public static StoryGoal ColonelBaseGoal { get; set; }
    public static StoryGoal ColonelBase { get; set; }
    public static StoryGoal CNPPUnit1 { get; set; }
    public static StoryGoal CNPPUnit1Goal { get; set; }
    public static StoryGoal CNPPUnit2 { get; set; }
    public static StoryGoal CNPPUnit2Goal { get; set; }
    public static StoryGoal CNPPUnit3 { get; set; }
    public static StoryGoal CNPPUnit3Goal { get; set; }
    public static StoryGoal CNPPUnit4 { get; set; }
    public static StoryGoal CNPPUnit4Goal { get; set; }
    public static StoryGoal PersonalReportGoal { get; set; }
    public static StoryGoal ConcreteForest { get; set; }
    public static StoryGoal ConcreteForestLog { get; set; }
    public static StoryGoal BrainBurnerPDAGoal { get; set; }
    public static StoryGoal BrainBurnerPDALog { get; set; }



    public static StoryGoal GeneratorsCorridorScanLog { get; set; }
    public static StoryGoal GeneratorsEntranceCloseLog { get; set; }
    public static StoryGoal GeneratorsSCLLog { get; set; }
    public static StoryGoal GensPortalLog { get; set; }
    public static StoryGoal GensTeleportedSCL { get; set; }
    public static StoryGoal GensX0LogPDALog { get; set; }
    public static StoryGoal GensX7LogPDALog { get; set; }
    public static StoryGoal PortalsMazeGensLog { get; set; }
    public static StoryGoal RightPMazeWayLog { get; set; }
    public static StoryGoal SCLLogPDALog { get; set; }
    public static StoryGoal TopOfTheComplexLog { get; set; }
    public static StoryGoal UnknownRoomLog { get; set; }
    public static StoryGoal WayToTheTopLog { get; set; }
    public static StoryGoal WrongPMazeWayLog1 { get; set; }
    public static StoryGoal WrongPMazeWayLog2 { get; set; }
    public static StoryGoal WrongPMazeWayLog3 { get; set; }



    public static StoryGoal GeneratorsCorridorScanLogGoal { get; set; }
    public static StoryGoal GeneratorsEntranceCloseLogGoal { get; set; }
    public static StoryGoal GeneratorsSCLLogGoal { get; set; }
    public static StoryGoal GensPortalLogGoal { get; set; }
    public static StoryGoal GensTeleportedSCLGoal { get; set; }
    public static StoryGoal GensX0LogPDALogGoal { get; set; }
    public static StoryGoal GensX7LogPDALogGoal { get; set; }
    public static StoryGoal PortalsMazeGensLogGoal { get; set; }
    public static StoryGoal RightPMazeWayLogGoal { get; set; }
    public static StoryGoal SCLLogPDALogGoal { get; set; }
    public static StoryGoal TopOfTheComplexLogGoal { get; set; }
    public static StoryGoal UnknownRoomLogGoal { get; set; }
    public static StoryGoal WayToTheTopLogGoal { get; set; }
    public static StoryGoal WrongPMazeWayLogGoal1 { get; set; }
    public static StoryGoal WrongPMazeWayLogGoal2 { get; set; }
    public static StoryGoal WrongPMazeWayLogGoal3 { get; set; }
    public static StoryGoal GeneratorsLimanskGoal { get; set; }
    public static StoryGoal GeneratorsLimanskLocationGoal { get; set; }
    public static StoryGoal DisableGenerators1Log { get; private set; }
    public static StoryGoal DisableGenerators1 { get; private set; }
    public static StoryGoal DisableGenerators2 { get; private set; }
    public static StoryGoal DisableGeneratorsLog { get; set; }
    public static StoryGoal DisableGeneratorsSound { get; set; }
    public static StoryGoal DisableGeneratorsRoomLog { get; set; }
    public static StoryGoal DisableGeneratorsRoomGoal { get; set; }
    public static StoryGoal DisableGensForceField { get; set; } 
    public static StoryGoal NoTabletForceField { get; set; }
    public static StoryGoal NoTabletForceField2 { get; set; }


    public const string RedTabletForceFieldGoal = "RedKeyForceField";

    public const string RedTabletForceFieldGoal2 = "RedKeyForceField2";

    public const string RedTabletForceFieldGoal3 = "RedKeyForceField3";

    public const string RedTabletForceFieldGoal4 = "RedKeyForceField4";

    public const string RedTabletForceFieldGoal5 = "RedKeyForceField5";

    public const string WhiteTabletForceFieldGoal = "WhiteKeyForceField";

    public const string WhiteTabletForceFieldGoal2 = "WhiteKeyForceField2";

    public const string WhiteTabletForceFieldGoal3 = "WhiteKeyForceField3";

    public const string WhiteTabletForceFieldGoal4 = "WhiteKeyForceField4";

    public const string WhiteTabletForceFieldGoal5 = "WhiteKeyForceField5";

    public const string WhiteTabletForceFieldGoal6 = "WhiteKeyForceField6";

    public const string BlueTabletForceFieldGoal = "BlueKeyForceField";

    public const string BlueTabletForceFieldGoal2 = "BlueKeyForceField2";

    public const string NoTabletForceFieldGoal = "NoTabletForceField";

    public const string NoTabletForceFieldGoal2 = "NoTabletForceField2";

    public const string LimanskBiomeGoalKey = "CGM_Limansk";

    public const string VoidBiomeGoalKey = "CGM_Void";

    public const string PlateausBiomeGoalKey = "CGM_Colonel";

    public const string ColonelBaseCaveCloseKey = "ColonelBaseCaveClose";

    public const string ColonelBaseCloseKey = "ColonelBaseClose";

    public const string Unit1Key = "CNPPUnit1";

    public const string Unit2Key = "CNPPUnit2";

    public const string Unit3Key = "CNPPUnit3";

    public const string Unit4Key = "CNPPUnit4";

    public const string ConcreteForestKey = "ConcreteForest";

    public const string BrainBurnerPDAKey = "BrainBurnerLog";

    public const string GeneratorsLimanskKey = "GeneratorsLimanskEntranceLogPDA";

    public const string DisableGensForceFieldGoal = "DisableGensForceField";
    #endregion


    public static void RegisterStory()
    {
        RegisterLogs();
        PatchEvents();
        RegisterPersonnelReports();
    }
    private static void RegisterLogs()
    {
        PDAHandler.AddEncyclopediaEntry("PersonalReport", CustomPdaPaths.CGMPersonalReportsPath, null, null);
        PDAHandler.AddEncyclopediaEntry("PersonalReport2", CustomPdaPaths.CGMPersonalReportsPath, null, null);
        PDAHandler.AddEncyclopediaEntry("CNPPSurvivorLog1", CustomPdaPaths.CGMAlterraResearch, null, null, null, null, PDAHandler.UnlockBasic, null);
        PDAHandler.AddEncyclopediaEntry("CNPPSurvivorLog2", CustomPdaPaths.CGMAlterraResearch, null, null, null, null, PDAHandler.UnlockBasic, null);
        PDAHandler.AddEncyclopediaEntry("CNPPSurvivorLog3", CustomPdaPaths.CGMAlterraResearch, null, null, null, null, PDAHandler.UnlockBasic, null);
        PDAHandler.AddEncyclopediaEntry("CNPPSurvivorLog4", CustomPdaPaths.CGMAlterraResearch, null, null, null, null, PDAHandler.UnlockBasic, null);
        PDAHandler.AddEncyclopediaEntry("BrainBurnerLog", CustomPdaPaths.CGMAlterraResearch, null, null, null, null, PDAHandler.UnlockBasic, null);
        PDAHandler.AddEncyclopediaEntry("AlterraSurvivorsBaseLog1", CustomPdaPaths.CGMAlterraResearch, null, null, null, null, PDAHandler.UnlockBasic, null);
        PDAHandler.AddEncyclopediaEntry("AlterraSurvivorsBaseLog2", CustomPdaPaths.CGMAlterraResearch, null, null, null, null, PDAHandler.UnlockBasic, null);
        PDAHandler.AddEncyclopediaEntry("AlterraSurvivorsBaseLog3", CustomPdaPaths.CGMAlterraResearch, null, null, null, null, PDAHandler.UnlockBasic, null);
        PDAHandler.AddEncyclopediaEntry("AntennaLog", CustomPdaPaths.CGMAlterraResearch, null, null, null, null, PDAHandler.UnlockBasic, null);
        PDAHandler.AddEncyclopediaEntry("BobCorpseLog", CustomPdaPaths.CGMAlterraResearch, null, null, null, null, PDAHandler.UnlockBasic, null);
        PDAHandler.AddEncyclopediaEntry("SCLEncyInfo", CustomPdaPaths.CGMPersonalReportsPath, null, null, Plugin.AssetBundle.LoadAsset<Texture2D>("SCLAvatar"), null, PDAHandler.UnlockImportant, null);
        PDAHandler.AddEncyclopediaEntry("SCLGeneratorsEncyInfo", CustomPdaPaths.CGMPersonalReportsPath, null, null, Plugin.AssetBundle.LoadAsset<Texture2D>("SCLAvatar"), null, PDAHandler.UnlockImportant, null);
        PDAHandler.AddEncyclopediaEntry("GeneratorsComplexInfo", CustomPdaPaths.CGMPrecursorResearchPath, null, null, Plugin.AssetBundle.LoadAsset<Texture2D>("GeneratorsAvatar"), null, PDAHandler.UnlockImportant, null);
        PDAHandler.AddEncyclopediaEntry("GeneratorsLimanskInfo", CustomPdaPaths.CGMPrecursorResearchPath, null, null, null, null, PDAHandler.UnlockImportant, null);
        PDAHandler.AddEncyclopediaEntry("SektorZeroWreckTerminal", CustomPdaPaths.CGMPrecursorResearchPath, null, null, null, null, PDAHandler.UnlockImportant, null);
        PDAHandler.AddEncyclopediaEntry("ServiceFloorTerminal", CustomPdaPaths.CGMPrecursorResearchPath, null, null, null, null, PDAHandler.UnlockImportant, null);



        #region VoiceLogs
        GeneratorsSignalGoal = new StoryGoal("GeneratorsLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("GeneratorsLog", "GeneratorsLog", null);

        ColonelSignalGoal = new StoryGoal("ColonelBaseLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("ColonelBaseLog", "ColonelBaseLog", null);

        LimanskLabSignalGoal = new StoryGoal("LimanskLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("LimanskLog", "LimanskLog", null);

        ColonelBase = new StoryGoal("ColonelBaseCloseLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("ColonelBaseCloseLog", "ColonelBaseCloseLog", null);

        ColonelBaseCave = new StoryGoal("ColonelBaseCaveCloseLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("ColonelBaseCaveCloseLog", "ColonelBaseCaveCloseLog", null);

        CNPPUnit1 = new StoryGoal("CNPPUnit1Log", Story.GoalType.PDA, 0);
        RegisterVoiceLog("CNPPUnit1Log", "CNPPUnit1Log", null);

        CNPPUnit2 = new StoryGoal("CNPPUnit2Log", Story.GoalType.PDA, 0);
        RegisterVoiceLog("CNPPUnit2Log", "CNPPUnit2Log", null);

        CNPPUnit3 = new StoryGoal("CNPPUnit3Log", Story.GoalType.PDA, 0);
        RegisterVoiceLog("CNPPUnit3Log", "CNPPUnit3Log", null);

        CNPPUnit4 = new StoryGoal("CNPPUnit4Log", Story.GoalType.PDA, 0);
        RegisterVoiceLog("CNPPUnit4Log", "CNPPUnit4Log", null);

        ConcreteForestLog = new StoryGoal("ConcreteForestLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("ConcreteForestLog", "ConcreteForestLog", null);

        BrainBurnerPDALog = new StoryGoal("BrainBurnerPDALog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("BrainBurnerPDALog", "BrainBurnerLogPDA", null);

        GeneratorsCorridorScanLog = new StoryGoal("GeneratorsCorridorScanLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("GeneratorsCorridorScanLog", "GeneratorsCorridorScanLog", null);

        GeneratorsEntranceCloseLog = new StoryGoal("GeneratorsEntranceCloseLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("GeneratorsEntranceCloseLog", "GeneratorsEntranceCloseLog", null);

        GeneratorsSCLLog = new StoryGoal("GeneratorsSCLLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("GeneratorsSCLLog", "GeneratorsSCLLog", null);

        GensPortalLog = new StoryGoal("GensPortalLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("GensPortalLog", "GensPortalLog", null);

        GensTeleportedSCL = new StoryGoal("GensTeleportedSCL", Story.GoalType.PDA, 0);
        RegisterVoiceLog("GensTeleportedSCL", "GensTeleportedSCL", null);

        GensX0LogPDALog = new StoryGoal("GensX0LogPDA", Story.GoalType.PDA, 0);
        RegisterVoiceLog("GensX0LogPDA", "GensX0LogPDA", null);

        GensX7LogPDALog = new StoryGoal("GensX7LogPDA", Story.GoalType.PDA, 0);
        RegisterVoiceLog("GensX7LogPDA", "GensX7LogPDA", null);

        PortalsMazeGensLog = new StoryGoal("PortalsMazeGensLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("PortalsMazeGensLog", "PortalsMazeGensLog", null);

        RightPMazeWayLog = new StoryGoal("RightPMazeWay", Story.GoalType.PDA, 0);
        RegisterVoiceLog("RightPMazeWay", "RightPMazeWay", null);

        SCLLogPDALog = new StoryGoal("SCLLogPDA", Story.GoalType.PDA, 0);
        RegisterVoiceLog("SCLLogPDA", "SCLLogPDA", null);

        TopOfTheComplexLog = new StoryGoal("TopOfTheComplexLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("TopOfTheComplexLog", "TopOfTheComplexLog", null);

        UnknownRoomLog = new StoryGoal("UnknownRoom", Story.GoalType.PDA, 0);
        RegisterVoiceLog("UnknownRoom", "UnknownRoom", null);

        WayToTheTopLog = new StoryGoal("WayToTheTopLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("WayToTheTopLog", "WayToTheTopLog", null);

        WrongPMazeWayLog1 = new StoryGoal("WrongPMazeWayLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("WrongPMazeWayLog", "WrongPMazeWayLog", null);

        WrongPMazeWayLog2 = new StoryGoal("WrongPMazeWayLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("WrongPMazeWayLog", "WrongPMazeWayLog", null);

        WrongPMazeWayLog3 = new StoryGoal("WrongPMazeWayLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("WrongPMazeWayLog", "WrongPMazeWayLog", null);

        GeneratorsLimanskGoal = new StoryGoal("LimanskGeneratorsEntranceLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("LimanskGeneratorsEntranceLog", "LimanskGeneratorsEntranceLog", null);

        DisableGenerators1Log = new StoryGoal("DisableGeneratorsLog1", Story.GoalType.PDA, 0);
        RegisterVoiceLog("DisableGeneratorsLog1", "DisableGeneratorsLog1", null);


        DisableGeneratorsLog = new StoryGoal("DisableGeneratorsLog2", Story.GoalType.PDA, 0);
        RegisterVoiceLog("DisableGeneratorsLog2", "DisableGeneratorsLog2", null);

        DisableGeneratorsRoomLog = new StoryGoal("DisableGeneratorsRoomLog", Story.GoalType.PDA, 0);
        RegisterVoiceLog("DisableGeneratorsRoomLog", "DisableGeneratorsRoomLog", null);
        #endregion
    }
    private static void RegisterPersonnelReports()
    {
        // Bob
        PDAHandler.AddEncyclopediaEntry("SracophagReport", CustomPdaPaths.CGMAlterraPersonnel, null, null,
            Plugin.AssetBundle.LoadAsset<Texture2D>("PersonnelProfile_Sracophag"));
    }
    private static void PatchEvents()
    {
        #region void & limansk
        //LIMANSK
        Limansk = new StoryGoal(LimanskBiomeGoalKey, Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(Limansk.key, Limansk.goalType, "limansk", 2f, Limansk.delay);

        StoryGoalHandler.RegisterCustomEvent(Limansk.key, () =>
        {
            StoryUtils.LimanskLabSignalGoal.Trigger();
        });

        StoryGoalHandler.RegisterOnGoalUnlockData(Limansk.key,
            signals: new[]
            {
                new UnlockSignalData
                {
                    targetPosition = new Vector3(1633f, 200.7f, -439.4f),
                    targetDescription = "LimanskLabSignalLabel"
                }
            });

        GeneratorsLimanskLocationGoal = new StoryGoal(GeneratorsLimanskKey, Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterLocationGoal(GeneratorsLimanskLocationGoal.key, GeneratorsLimanskLocationGoal.goalType, new Vector3(-1716.8f, -1139.6f, -2072.3f), 12f, GeneratorsLimanskLocationGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(GeneratorsLimanskLocationGoal.key, () =>
        {
            StoryUtils.GeneratorsLimanskGoal.Trigger();
            PDAEncyclopedia.Add("GeneratorsLimanskInfo", true);
        });

        StoryGoalHandler.RegisterOnGoalUnlockData(GeneratorsLimanskLocationGoal.key,
            signals: new[]
            {
                new UnlockSignalData
                {
                    targetPosition = new Vector3(-1565.3f, -1139.5f, -1952.6f),
                    targetDescription = "GensLimanskSignalLabel"
                }
            });



        //VOID GENERATORS
        VoidGoal = new StoryGoal(VoidBiomeGoalKey, Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(VoidGoal.key, VoidGoal.goalType, "void", 2f, VoidGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(VoidGoal.key, () =>
        {
            StoryUtils.GeneratorsSignalGoal.Trigger();
            PDAEncyclopedia.Add("PersonalReport2", true);
        });

        StoryGoalHandler.RegisterOnGoalUnlockData(VoidGoal.key,
            signals: new[]
            {
                new UnlockSignalData
                {
                    targetPosition = new Vector3(-1695.4f, -1255.7f, -1955.3f),
                    targetDescription = "GeneratorsEntranceSignalLabel"
                }
            });
        #endregion



        #region colonel base
        //COLONEL BASE (Grassy Plateaus)
        ColonelBasePlateaus = new StoryGoal(PlateausBiomeGoalKey, Story.GoalType.Story, 600f);

        StoryGoalHandler.RegisterBiomeGoal(ColonelBasePlateaus.key, ColonelBasePlateaus.goalType, "Lifepod", 1f, ColonelBasePlateaus.delay);

        StoryGoalHandler.RegisterCustomEvent(ColonelBasePlateaus.key, () =>
        {
            StoryUtils.ColonelSignalGoal.Trigger();
        });

        StoryGoalHandler.RegisterOnGoalUnlockData(ColonelBasePlateaus.key,
            signals: new[]
            {
                new UnlockSignalData
                {
                    targetPosition = new Vector3(-1327f, -315f, -590f),
                    targetDescription = "ColonelBaseSignalLabel"
                }
            });



        //PERSONAL REPORT
        PersonalReportGoal = new StoryGoal("PersonalReportGoal", Story.GoalType.Story, 60f);

        StoryGoalHandler.RegisterBiomeGoal(PersonalReportGoal.key, PersonalReportGoal.goalType, "Lifepod", 1f, PersonalReportGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(PersonalReportGoal.key, () =>
        {
            PDAEncyclopedia.Add("PersonalReport", true);
        });



        //COLONEL BASE CAVE CLOSE
        ColonelBaseCaveGoal = new StoryGoal(ColonelBaseCaveCloseKey, Story.GoalType.Story, 8f);

        StoryGoalHandler.RegisterBiomeGoal(ColonelBaseCaveGoal.key, ColonelBaseCaveGoal.goalType, "colonelbase", 1f, ColonelBaseCaveGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(ColonelBaseCaveGoal.key, () =>
        {
            StoryUtils.ColonelBaseCave.Trigger();
        });



        //COLONEL BASE CLOSE
        ColonelBaseGoal = new StoryGoal(ColonelBaseCloseKey, Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(ColonelBaseGoal.key, ColonelBaseGoal.goalType, "seaTreaderPath_Cave_light", 1f, ColonelBaseGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(ColonelBaseGoal.key, () =>
        {
            StoryUtils.ColonelBase.Trigger();
        });
        #endregion



        #region generators pda

        GeneratorsCorridorScanLogGoal = new StoryGoal("GeneratorsCorridorScanLogGoal", Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterLocationGoal(GeneratorsCorridorScanLogGoal.key, GeneratorsCorridorScanLogGoal.goalType, new Vector3(-1751.1f, -1161.1f, -1989.4f), 30f, 1f, GeneratorsCorridorScanLogGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(GeneratorsCorridorScanLogGoal.key, () =>
        {
            StoryUtils.GeneratorsCorridorScanLog.Trigger();
            PDAEncyclopedia.Add("GeneratorsComplexInfo", true);
        });

        GeneratorsEntranceCloseLogGoal = new StoryGoal("GeneratorsEntranceCloseLog", Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterLocationGoal(GeneratorsEntranceCloseLog.key, GeneratorsEntranceCloseLog.goalType, new Vector3(-1722.3f, -1257f, -1954.1f), 20f, 1f, GeneratorsEntranceCloseLog.delay);

        StoryGoalHandler.RegisterCustomEvent(GeneratorsEntranceCloseLog.key, () =>
        {
            StoryUtils.GeneratorsEntranceCloseLog.Trigger();
        });

        GeneratorsSCLLogGoal = new StoryGoal("GeneratorsSCLLogGoal", Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(GeneratorsSCLLogGoal.key, GeneratorsSCLLogGoal.goalType, "gensinglecell", 1f, GeneratorsSCLLogGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(GeneratorsSCLLogGoal.key, () =>
        {
            StoryUtils.GeneratorsSCLLog.Trigger();
            PDAEncyclopedia.Add("SCLGeneratorsEncyInfo", true);
        });

        GensPortalLogGoal = new StoryGoal("GensPortalLogGoal", Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(GensPortalLogGoal.key, GensPortalLogGoal.goalType, "genstosclportal", 1f, GensPortalLogGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(GensPortalLogGoal.key, () =>
        {
            StoryUtils.GensPortalLog.Trigger();
        });

        GensTeleportedSCLGoal = new StoryGoal("GensTeleportedSCLGoal", Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(GensTeleportedSCLGoal.key, GensTeleportedSCLGoal.goalType, "sclbaseteleport", 1f, GensTeleportedSCLGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(GensTeleportedSCLGoal.key, () =>
        {
            StoryUtils.GensTeleportedSCL.Trigger();
        });

        GensX0LogPDALogGoal = new StoryGoal("GensX0LogPDALogGoal", Story.GoalType.Story, 0f);
        
        StoryGoalHandler.RegisterLocationGoal(GensX0LogPDALogGoal.key, GensX0LogPDALogGoal.goalType, new Vector3(-1622.1f, -1138.5f, -1895.2f), 30f, 1f, GensX0LogPDALogGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(GensX0LogPDALogGoal.key, () =>
        {
            StoryUtils.GensX0LogPDALog.Trigger();
        });

        GensX7LogPDALogGoal = new StoryGoal("GensX7LogPDALogGoal", Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(GensX7LogPDALogGoal.key, GensX7LogPDALogGoal.goalType, "generatorsx7lab", 1f, GensX7LogPDALogGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(GensX7LogPDALogGoal.key, () =>
        {
            StoryUtils.GensX7LogPDALog.Trigger();
        });

        PortalsMazeGensLogGoal = new StoryGoal("PortalsMazeGensLogGoal", Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterLocationGoal(PortalsMazeGensLogGoal.key, PortalsMazeGensLogGoal.goalType, new Vector3(-1614.7f, -1047.7f, -1853.2f), 30f, 1f, PortalsMazeGensLogGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(PortalsMazeGensLogGoal.key, () =>
        {
            StoryUtils.PortalsMazeGensLog.Trigger();
        });

        RightPMazeWayLogGoal = new StoryGoal("RightPMazeWayLogGoal", Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(RightPMazeWayLogGoal.key, RightPMazeWayLogGoal.goalType, "rightportalmaze", 1f, RightPMazeWayLogGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(RightPMazeWayLogGoal.key, () =>
        {
            StoryUtils.RightPMazeWayLog.Trigger();
        });

        SCLLogPDALogGoal = new StoryGoal("SCLLogPDALogGoal", Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(SCLLogPDALogGoal.key, SCLLogPDALogGoal.goalType, "singlecell", 1f, SCLLogPDALogGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(SCLLogPDALogGoal.key, () =>
        {
            StoryUtils.SCLLogPDALog.Trigger();
            PDAEncyclopedia.Add("SCLEncyInfo", true);
        });

        TopOfTheComplexLogGoal = new StoryGoal("TopOfTheComplexLogGoal", Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(TopOfTheComplexLogGoal.key, TopOfTheComplexLogGoal.goalType, "generatorstop", 1f, TopOfTheComplexLogGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(TopOfTheComplexLogGoal.key, () =>
        {
            StoryUtils.TopOfTheComplexLog.Trigger();
        });

        UnknownRoomLogGoal = new StoryGoal("UnknownRoomLogGoal", Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterLocationGoal(UnknownRoomLogGoal.key, UnknownRoomLogGoal.goalType, new Vector3(-1792.3f, -1158.1f, -2053.5f), 30f, 1f, UnknownRoomLogGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(UnknownRoomLogGoal.key, () =>
        {
            StoryUtils.UnknownRoomLog.Trigger();
        });

        WayToTheTopLogGoal = new StoryGoal("WayToTheTopLogGoal", Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(WayToTheTopLogGoal.key, WayToTheTopLogGoal.goalType, "closetothetopgens", 1f, WayToTheTopLogGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(WayToTheTopLogGoal.key, () =>
        {
            StoryUtils.WayToTheTopLog.Trigger();
        });

        WrongPMazeWayLogGoal1 = new StoryGoal("WrongPMazeWayLogGoal1", Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterLocationGoal(WrongPMazeWayLogGoal1.key, WrongPMazeWayLogGoal1.goalType, new Vector3(-2161.3f, 500.5f, -964f), 20f, 1f, WrongPMazeWayLogGoal1.delay);

        StoryGoalHandler.RegisterCustomEvent(WrongPMazeWayLogGoal1.key, () =>
        {
            StoryUtils.WrongPMazeWayLog1.Trigger();
        });

        WrongPMazeWayLogGoal2 = new StoryGoal("WrongPMazeWayLogGoal2", Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterLocationGoal(WrongPMazeWayLogGoal2.key, WrongPMazeWayLogGoal2.goalType, new Vector3(-1519f, -513.5f, -1994f), 20f, 1f, WrongPMazeWayLogGoal2.delay);

        StoryGoalHandler.RegisterCustomEvent(WrongPMazeWayLogGoal2.key, () =>
        {
            StoryUtils.WrongPMazeWayLog2.Trigger();
        });

        WrongPMazeWayLogGoal3 = new StoryGoal("WrongPMazeWayLogGoal3", Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(WrongPMazeWayLogGoal3.key, WrongPMazeWayLogGoal3.goalType, "wrongpmazetp3", 1f, WrongPMazeWayLogGoal3.delay);

        StoryGoalHandler.RegisterCustomEvent(WrongPMazeWayLogGoal3.key, () =>
        {
            StoryUtils.WrongPMazeWayLog3.Trigger();
        });

        #endregion

        #region generators events

        DisableGeneratorsRoomGoal = new StoryGoal("DisableGeneratorsRoomGoal", Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterLocationGoal(DisableGeneratorsRoomGoal.key, DisableGeneratorsRoomGoal.goalType, new Vector3(-1695.6f, 43.2f, -1983f), 6f, 1f, DisableGeneratorsRoomGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(DisableGeneratorsRoomGoal.key, () =>
        {
            StoryUtils.DisableGeneratorsRoomLog.Trigger();
        });

        DisableGenerators1 = new StoryGoal("DisableGenerators1", Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterCustomEvent(DisableGenerators1.key, () =>
        {
            StoryUtils.DisableGenerators1Log.Trigger();
            StoryUtils.DisableGensForceField.Trigger();
            DisableGeneratorsCinematic.PlayCinematic();
        });


        DisableGensForceField = new StoryGoal(DisableGensForceFieldGoal, Story.GoalType.Story, 0f);


        DisableGenerators2 = new StoryGoal("DisableGenerators2", Story.GoalType.Story, 8f);

        StoryGoalHandler.RegisterCompoundGoal(DisableGenerators2.key, DisableGenerators2.goalType, DisableGenerators2.delay, DisableGenerators1.key);

        StoryGoalHandler.RegisterCustomEvent(DisableGenerators2.key, () =>
        {
            StoryUtils.DisableGeneratorsLog.Trigger();
        });


        NoTabletForceField = new StoryGoal(NoTabletForceFieldGoal, Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterLocationGoal(NoTabletForceField.key, NoTabletForceField.goalType, new Vector3(-1785f, 975.3f, -2072.4f), 6f, 1f, NoTabletForceField.delay);


        NoTabletForceField2 = new StoryGoal(NoTabletForceFieldGoal2, Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterLocationGoal(NoTabletForceField2.key, NoTabletForceField2.goalType, new Vector3(-1564.3f, 784f, -1811f), 6f, 1f, NoTabletForceField2.delay);

        #endregion

        #region cnpp pda
        //CNPP UNIT 1
        CNPPUnit1Goal = new StoryGoal(Unit1Key, Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(CNPPUnit1Goal.key, CNPPUnit1Goal.goalType, "unit1", 1f, CNPPUnit1Goal.delay);

        StoryGoalHandler.RegisterCustomEvent(CNPPUnit1Goal.key, () =>
        {
            StoryUtils.CNPPUnit1.Trigger();
        });



        //CNPP UNIT 2
        CNPPUnit2Goal = new StoryGoal(Unit2Key, Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(CNPPUnit2Goal.key, CNPPUnit2Goal.goalType, "unit2", 1f, CNPPUnit2Goal.delay);

        StoryGoalHandler.RegisterCustomEvent(CNPPUnit2Goal.key, () =>
        {
            StoryUtils.CNPPUnit2.Trigger();
        });



        //CNPP UNIT 3
        CNPPUnit3Goal = new StoryGoal(Unit3Key, Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(CNPPUnit3Goal.key, CNPPUnit3Goal.goalType, "unit3", 1f, CNPPUnit3Goal.delay);

        StoryGoalHandler.RegisterCustomEvent(CNPPUnit3Goal.key, () =>
        {
            StoryUtils.CNPPUnit3.Trigger();
        });



        //CNPP UNIT 4
        CNPPUnit4Goal = new StoryGoal(Unit4Key, Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(CNPPUnit4Goal.key, CNPPUnit4Goal.goalType, "sarcophagus", 1f, CNPPUnit4Goal.delay);

        StoryGoalHandler.RegisterCustomEvent(CNPPUnit4Goal.key, () =>
        {
            StoryUtils.CNPPUnit4.Trigger();
        });



        //CONCRETE FOREST
        ConcreteForest = new StoryGoal(ConcreteForestKey, Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(ConcreteForest.key, ConcreteForest.goalType, "concreteforest", 1f, ConcreteForest.delay);

        StoryGoalHandler.RegisterCustomEvent(ConcreteForest.key, () =>
        {
            StoryUtils.ConcreteForestLog.Trigger();
        });



        //BRAIN BURNER PDA
        BrainBurnerPDAGoal = new StoryGoal(BrainBurnerPDAKey, Story.GoalType.Story, 0f);

        StoryGoalHandler.RegisterBiomeGoal(BrainBurnerPDAGoal.key, BrainBurnerPDAGoal.goalType, "brainburner", 1f, BrainBurnerPDAGoal.delay);

        StoryGoalHandler.RegisterCustomEvent(BrainBurnerPDAGoal.key, () =>
        {
            StoryUtils.BrainBurnerPDALog.Trigger();
        });
        #endregion
        DataSaver.Patch();
    }
    public static void RegisterVoiceLog(string id, string clipName, Sprite icon)
    {
        var sound = AudioUtils.CreateSound(Plugin.AudioBundle.LoadAsset<AudioClip>(clipName),
            AudioUtils.StandardSoundModes_2D);

        CustomSoundHandler.RegisterCustomSound(id, sound, PdaVoiceBus);

        PDAHandler.AddLogEntry(id, id, AudioUtils.GetFmodAsset(id), icon);
    }

    public static FMODAsset RegisterDatabankEntryVoiceLog(string id, string clipName)
    {
        var sound = AudioUtils.CreateSound(Plugin.AudioBundle.LoadAsset<AudioClip>(clipName),
            AudioUtils.StandardSoundModes_2D);

        CustomSoundHandler.RegisterCustomSound(id, sound, PdaVoiceBus);

        return AudioUtils.GetFmodAsset(id);
    }
}