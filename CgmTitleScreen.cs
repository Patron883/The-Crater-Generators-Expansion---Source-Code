using BepInEx;
using mset;
using Nautilus.Handlers.TitleScreen;
using Nautilus.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace CraterGeneratorsMod;

public static class CgmTitleScreen
{
    public const string TitleScreenLocalizationName1 = "CraterGenerators";

    public static void RegisterTitleScreenCompatibility(BaseUnityPlugin plugin)
    {
        TitleScreenHandler.RegisterTitleScreenObject("GeneratorsTitleScreen",
            new TitleScreenHandler.CustomTitleData(TitleScreenLocalizationName1,
                new MusicTitleAddon(AudioUtils.GetFmodAsset("TriageAtDawn")))
        );
    }
}