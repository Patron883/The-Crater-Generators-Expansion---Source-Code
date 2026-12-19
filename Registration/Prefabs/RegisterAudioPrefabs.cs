using CraterGeneratorsMod.PrefabFiles.SFX;
using Nautilus.Assets;
using Nautilus.Utility;

namespace CraterGeneratorsMod.Registration.Prefabs
{
    public static class RegisterAudioPrefabs
    {
        public static void RegisterAllAudioPrefabs()
        {
            RegisterMusicPrefabs();
            RegisterSoundPrefabs();
            RegisterGeneratorsTopAmbients();
        }

        private static void RegisterGeneratorsTopAmbients()
        {
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("CitadelExplosionSoundOneShot"),
                AudioUtils.GetFmodAsset("CitadelExplosionSoundOneShot"), 0, 0, 1000, true, 0)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("CitadelExplosionSoundLooped"),
                AudioUtils.GetFmodAsset("CitadelExplosionSoundLooped"), 0, 0, 1000, false, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("GeneratorsSiren1OneShot"),
                AudioUtils.GetFmodAsset("GeneratorsSiren1OneShot"), 0, 0, 150, true, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("GeneratorsSiren1Looped"),
                AudioUtils.GetFmodAsset("GeneratorsSiren1Looped"), 0, 0, 150, false, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("GeneratorsTopAmbience-VERYFAR"),
                AudioUtils.GetFmodAsset("GeneratorsTopAmbience"), 0, 0, 200, false, 0)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("GeneratorsTopAmbience-GLOBAL"),
                AudioUtils.GetFmodAsset("GeneratorsTopAmbience"), 0, 0, 2000, false, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("GeneratorsTopGen"),
                AudioUtils.GetFmodAsset("GeneratorsTopgen"), 0, 0, 100, false, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("GeneratorsSiren2OneShot"),
                AudioUtils.GetFmodAsset("GeneratorsSiren2OneShot"), 0, 0, 150, true, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("GeneratorsSiren2Looped"),
                AudioUtils.GetFmodAsset("GeneratorsSiren2Looped"), 0, 0, 150, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("GeneratorsSiren2OneShotClose"),
                AudioUtils.GetFmodAsset("GeneratorsSiren2OneShotClose"), 0, 0, 30, true, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("GeneratorsSiren2LoopedClose"),
                AudioUtils.GetFmodAsset("GeneratorsSiren2LoopedClose"), 0, 0, 30, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("GeneratorsSiren1OneShotClose"),
                AudioUtils.GetFmodAsset("GeneratorsSiren1OneShotClose"), 0, 0, 30, true, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("GeneratorsSiren1LoopedClose"),
                AudioUtils.GetFmodAsset("GeneratorsSiren1LoopedClose"), 0, 0, 30, false, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)OneShot-VERYFAR"),
                AudioUtils.GetFmodAsset("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)OneShot"), 0, 0, 600, true, 0)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)OneShot-GLOBAL"),
                AudioUtils.GetFmodAsset("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)OneShot"), 0, 0, 600, true, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)Looped-VERYFAR"),
                AudioUtils.GetFmodAsset("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)Looped"), 0, 0, 600, false, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)Looped-GLOBAL"),
                AudioUtils.GetFmodAsset("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)Looped"), 0, 0, 600, false, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)LongerOneShot-VERYFAR"),
                AudioUtils.GetFmodAsset("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)LongerOneShot"), 0, 0, 600, true, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)LongerOneShot-GLOBAL"),
                AudioUtils.GetFmodAsset("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)LongerOneShot"), 0, 0, 600, true, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)LongerLooped-VERYFAR"),
                AudioUtils.GetFmodAsset("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)LongerLooped"), 0, 0, 600, false, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)LongerLooped-GLOBAL"),
                AudioUtils.GetFmodAsset("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)LongerLooped"), 0, 0, 600, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("TitlesHL2EP1SoundOneShot"),
                AudioUtils.GetFmodAsset("TitlesHL2EP1SoundOneShot"), 0, 0, 60, true, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("TitlesHL2EP1SoundLooped"),
                AudioUtils.GetFmodAsset("TitlesHL2EP1SoundLooped"), 0, 0, 60, false, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)2Looped-VERYFAR"),
                AudioUtils.GetFmodAsset("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)Looped"), 0, 0, 600, false, 0)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)2Looped-GLOBAL"),
                AudioUtils.GetFmodAsset("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)Looped"), 0, 0, 600, false, 0)
                .Register();
        }

        private static void RegisterMusicPrefabs()
        {
            new CgmMusicPlayer("MonolithVoiceM", LargeWorldEntity.CellLevel.VeryFar, "MonolithVoiceM",
                70, 70).Register();
            new CgmMusicPlayer("MonolithVoiceCloseM", LargeWorldEntity.CellLevel.Medium, "MonolithVoiceCloseM",
                20, 20).Register();
            new CgmMusicPlayer("AmbientMusic1", LargeWorldEntity.CellLevel.Medium, "CS2 Cache Music - CT SpawnM",
                46, 60).Register();
            new CgmMusicPlayer("AmbientMusic1MyMix", LargeWorldEntity.CellLevel.Medium, "CS2 Cache Music - CT SpawnMyMixM",
                60, 60).Register();
            new CgmMusicPlayer("AmbientMusic1NoCopyrightIHope", LargeWorldEntity.CellLevel.Medium, "CS2 Cache Music - CT SpawnMNoCopyrightIHopeM",
                60, 60).Register();
            new CgmMusicPlayer("AmbientMusic1NoCopyrightIHopeMyMix", LargeWorldEntity.CellLevel.Medium, "CS2 Cache Music - CT SpawnMNoCopyrightIHopeMyMixM",
                60, 60).Register();
            new CgmMusicPlayer("AmbientMusic2", LargeWorldEntity.CellLevel.Medium, "PenaMusicM",
                50, 50).Register();
            new CgmMusicPlayer("AmbientMusic3", LargeWorldEntity.CellLevel.Medium, "Kocmoc Mix M",
                50, 50).Register();
            new CgmMusicPlayer("TriageAtDawnCopyright50/50M", LargeWorldEntity.CellLevel.Medium, "HL2 Triage At Dawn Copyright Warning RemixM",
                50, 50).Register();
            new CgmMusicPlayer("TriageAtDawnNoCopyrightM", LargeWorldEntity.CellLevel.Medium, "HL2 Triage At Dawn No Copyright RemixM",
                50, 50).Register();
            new CgmMusicPlayer("STALKER2-LimanskAmbienceVF", LargeWorldEntity.CellLevel.VeryFar, "STALKER2-LimanskAmbience",
                150, 150).Register();
            new CgmMusicPlayer("STALKER2-LimanskAmbience2VF", LargeWorldEntity.CellLevel.VeryFar, "STALKER2-LimanskAmbience2",
                150, 150).Register();
            new CgmMusicPlayer("X1Theme1VF", LargeWorldEntity.CellLevel.VeryFar, "X1Theme1",
                200, 200).Register();
            new CgmMusicPlayer("TriageAtDawnCopyright250M", LargeWorldEntity.CellLevel.VeryFar, "HL2 Triage At Dawn Copyright Warning RemixM",
                250, 250).Register();
        }
        private static void RegisterSoundPrefabs()
        {
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("MonolithVoice"),
                AudioUtils.GetFmodAsset("MonolithVoice"), 0, 70, 80, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("MonolithVoiceClose"),
                AudioUtils.GetFmodAsset("MonolithVoiceClose"), 0, 25, 40, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("RadioMusic1-NEAR"),
                AudioUtils.GetFmodAsset("Готель Вараш"), 3, 8, 12, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("RadioMusic2-NEAR"),
                AudioUtils.GetFmodAsset("Мереживо"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("HL2TriageAtDawnNoCopyright-NEAR"),
                AudioUtils.GetFmodAsset("HL2 Triage At Dawn No Copyright Remix"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("HL2TriageAtDawnCopyrightWarning-NEAR"),
                AudioUtils.GetFmodAsset("HL2 Triage At Dawn Copyright Warning Remix"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("HL2TriageAtDawnNoCopyright-FAR"),
                AudioUtils.GetFmodAsset("HL2 Triage At Dawn No Copyright Remix"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("TriageAtDawnCopyrightWarning-FAR"),
                AudioUtils.GetFmodAsset("HL2 Triage At Dawn Copyright Warning Remix"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("KocmocMix-NEAR"),
                AudioUtils.GetFmodAsset("Kocmoc Mix"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("KocmocMix-FAR"),
                AudioUtils.GetFmodAsset("Kocmoc Mix"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("RadioMusic4-NEAR"),
                AudioUtils.GetFmodAsset("Прекрасное Далеко"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("RadioMusic1-FAR"),
                AudioUtils.GetFmodAsset("Готель Вараш"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("RadioMusic2-FAR"),
                AudioUtils.GetFmodAsset("Мереживо"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("RadioMusic4-FAR"),
                AudioUtils.GetFmodAsset("Прекрасное Далеко"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("GeigerCounterUnit4Sound"),
                AudioUtils.GetFmodAsset("Radiation"), -1, -1, 20, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("GeigerCounterSound"),
                AudioUtils.GetFmodAsset("RadiationSlow"), -1, -1, 20, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("GeigerCounterUnit4Sound-FAR"),
                AudioUtils.GetFmodAsset("Radiation"), -1, -1, 20, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("GeigerCounterUnit4SoundLoud-FAR"),
                AudioUtils.GetFmodAsset("RadiationLouder"), -1, -1, 20, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("GeigerCounterUnit4SoundLoud"),
                AudioUtils.GetFmodAsset("RadiationLouder"), -1, -1, 20, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("GeigerCounterSound-FAR"),
                AudioUtils.GetFmodAsset("RadiationSlow"), -1, -1, 20, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("DroneSound"),
                AudioUtils.GetFmodAsset("DroneSound"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("YavMusic-NEAR"),
                AudioUtils.GetFmodAsset("Явь"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("YavMusic-FAR"),
                AudioUtils.GetFmodAsset("Явь"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("Sidorovich-NEAR"),
                AudioUtils.GetFmodAsset("Бункер Сидоровича"), 3, 8, 25, false, 1)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("Sidorovich-FAR"),
                AudioUtils.GetFmodAsset("Бункер Сидоровича"), 3, 8, 25, false, 1)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("MonotonousWind-VERYFAR"),
                AudioUtils.GetFmodAsset("monotonouswind"), -2, -2, 500, false, 1)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("MonotonousWind-GLOBAL"),
                AudioUtils.GetFmodAsset("monotonouswind"), -2, -2, 500, false, 1)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("HowlingWindAmbience-NEAR"),
                AudioUtils.GetFmodAsset("howlingwindamb"), -2, -2, 500, false, 1)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("HowlingWindAmbience-FAR"),
                AudioUtils.GetFmodAsset("howlingwindamb"), -2, -2, 500, false, 1)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("HowlingWindAmbience-VERYFAR"),
                AudioUtils.GetFmodAsset("howlingwindamb"), -2, -2, 500, false, 1)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("HowlingWindAmbience-GLOBAL"),
                AudioUtils.GetFmodAsset("howlingwindamb"), -2, -2, 500, false, 1)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("HowlingWindGenerators-NEAR"),
                AudioUtils.GetFmodAsset("howlingwindgen"), -2, -2, 40, false, 1)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("HowlingWindGenerators-FAR"),
                AudioUtils.GetFmodAsset("howlingwindgen"), -2, -2, 40, false, 1)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("HowlingWindGenerators-VERYFAR"),
                AudioUtils.GetFmodAsset("howlingwindgen"), -2, -2, 40, false, 1)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("HowlingWindGenerators-GLOBAL"),
                AudioUtils.GetFmodAsset("howlingwindgen"), -2, -2, 40, false, 1)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("HowlingWind2Ambience-NEAR"),
                AudioUtils.GetFmodAsset("howlingwind2amb"), -2, -2, 500, false, 1)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("HowlingWind2Ambience-FAR"),
                AudioUtils.GetFmodAsset("howlingwind2amb"), -2, -2, 500, false, 1)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("HowlingWind2Ambience-VERYFAR"),
                AudioUtils.GetFmodAsset("howlingwind2amb"), -2, -2, 500, false, 1)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("HowlingWind2Ambience-GLOBAL"),
                AudioUtils.GetFmodAsset("howlingwind2amb"), -2, -2, 500, false, 1)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("HowlingWind2Generators-NEAR"),
                AudioUtils.GetFmodAsset("howlingwind2gen"), -2, -2, 40, false, 1)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("HowlingWind2Generators-FAR"),
                AudioUtils.GetFmodAsset("howlingwind2gen"), -2, -2, 40, false, 1)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("HowlingWind2Generators-VERYFAR"),
                AudioUtils.GetFmodAsset("howlingwind2gen"), -2, -2, 40, false, 1)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("HowlingWind2Generators-GLOBAL"),
                AudioUtils.GetFmodAsset("howlingwind2gen"), -2, -2, 40, false, 1)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("ZoneScreamsGenerators-NEAR"),
                AudioUtils.GetFmodAsset("zonescreamsgen"), -2, -2, 40, false, 1)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("ZoneScreamsGenerators-FAR"),
                AudioUtils.GetFmodAsset("zonescreamsgen"), -2, -2, 40, false, 1)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("ZoneScreamsGenerators-VERYFAR"),
                AudioUtils.GetFmodAsset("zonescreamsgen"), -2, -2, 40, false, 1)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("ZoneScreamsGenerators-GLOBAL"),
                AudioUtils.GetFmodAsset("zonescreamsgen"), -2, -2, 40, false, 1)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("PsyGenerators-NEAR"),
                AudioUtils.GetFmodAsset("psygen"), -2, -2, 40, false, 4)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("PsyGenerators-FAR"),
                AudioUtils.GetFmodAsset("psygen"), -2, -2, 40, false, 4)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("PsyGenerators-VERYFAR"),
                AudioUtils.GetFmodAsset("psygen"), -2, -2, 40, false, 4)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("PsyGenerators-GLOBAL"),
                AudioUtils.GetFmodAsset("psygen"), -2, -2, 40, false, 4)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("ZoneScreamsAmbience-NEAR"),
                AudioUtils.GetFmodAsset("zonescreamsamb"), -2, -2, 150, false, 1)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("ZoneScreamsAmbience-FAR"),
                AudioUtils.GetFmodAsset("zonescreamsamb"), -2, -2, 150, false, 1)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("ZoneScreamsAmbience-VERYFAR"),
                AudioUtils.GetFmodAsset("zonescreamsamb"), -2, -2, 150, false, 1)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("ZoneScreamsAmbience-GLOBAL"),
                AudioUtils.GetFmodAsset("zonescreamsamb"), -2, -2, 150, false, 1)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("PsyAmbience-NEAR"),
                AudioUtils.GetFmodAsset("psyamb"), -2, -2, 150, false, 1)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("PsyAmbience-FAR"),
                AudioUtils.GetFmodAsset("psyamb"), -2, -2, 150, false, 1)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("PsyAmbience-VERYFAR"),
                AudioUtils.GetFmodAsset("psyamb"), -2, -2, 150, false, 1)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("PsyAmbience-GLOBAL"),
                AudioUtils.GetFmodAsset("psyamb"), -2, -2, 150, false, 1)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("ZoneScreamsGenerators(OneShot)-NEAR"),
                AudioUtils.GetFmodAsset("zonescreamsgenoneshot"), -2, -2, 40, true, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("ZoneScreamsGenerators(OneShot)-FAR"),
                AudioUtils.GetFmodAsset("zonescreamsgenoneshot"), -2, -2, 40, true, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("ZoneScreamsGenerators(OneShot)-VERYFAR"),
                AudioUtils.GetFmodAsset("zonescreamsgenoneshot"), -2, -2, 40, true, 0)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("ZoneScreamsGenerators(OneShot)-GLOBAL"),
                AudioUtils.GetFmodAsset("zonescreamsgenoneshot"), -2, -2, 40, true, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("ZoneScreamsAmbience(OneShot)-NEAR"),
                AudioUtils.GetFmodAsset("zonescreamsamboneshot"), -2, -2, 150, true, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("ZoneScreamsAmbience(OneShot)-FAR"),
                AudioUtils.GetFmodAsset("zonescreamsamboneshot"), -2, -2, 150, true, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("ZoneScreamsAmbience(OneShot)-VERYFAR"),
                AudioUtils.GetFmodAsset("zonescreamsamboneshot"), -2, -2, 150, true, 0)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("ZoneScreamsAmbience(OneShot)-GLOBAL"),
                AudioUtils.GetFmodAsset("zonescreamsamboneshot"), -2, -2, 150, true, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("ZombieScreamsGenerators(OneShot)-NEAR"),
                AudioUtils.GetFmodAsset("zombiescreamsgenoneshot"), -2, -2, 40, true, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("ZombieScreamsGenerators(OneShot)-FAR"),
                AudioUtils.GetFmodAsset("zombiescreamsgenoneshot"), -2, -2, 40, true, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("ZombieScreamsGenerators(OneShot)-VERYFAR"),
                AudioUtils.GetFmodAsset("zombiescreamsgenoneshot"), -2, -2, 40, true, 0)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("ZombieScreamsGenerators(OneShot)-GLOBAL"),
                AudioUtils.GetFmodAsset("zombiescreamsgenoneshot"), -2, -2, 40, true, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("ZombieScreamsAmbience(OneShot)-NEAR"),
                AudioUtils.GetFmodAsset("zombiescreamsamboneshot"), -2, -2, 150, true, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("ZombieScreamsAmbience(OneShot)-FAR"),
                AudioUtils.GetFmodAsset("zombiescreamsamboneshot"), -2, -2, 150, true, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("ZombieScreamsAmbience(OneShot)-VERYFAR"),
                AudioUtils.GetFmodAsset("zombiescreamsamboneshot"), -2, -2, 150, true, 0)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("ZombieScreamsAmbience(OneShot)-GLOBAL"),
                AudioUtils.GetFmodAsset("zombiescreamsamboneshot"), -2, -2, 150, true, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("ZombieScreamsGenerators-NEAR"),
                AudioUtils.GetFmodAsset("zombiescreamsgen"), -2, -2, 40, true, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("ZombieScreamsGenerators-FAR"),
                AudioUtils.GetFmodAsset("zombiescreamsgen"), -2, -2, 40, true, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("ZombieScreamsGenerators-VERYFAR"),
                AudioUtils.GetFmodAsset("zombiescreamsgen"), -2, -2, 40, true, 0)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("ZombieScreamsGenerators-GLOBAL"),
                AudioUtils.GetFmodAsset("zombiescreamsgen"), -2, -2, 40, true, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("ZombieScreamsAmbience-NEAR"),
                AudioUtils.GetFmodAsset("zombiescreamsamb"), -2, -2, 150, true, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("ZombieScreamsAmbience-FAR"),
                AudioUtils.GetFmodAsset("zombiescreamsamb"), -2, -2, 150, true, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("ZombieScreamsAmbience-VERYFAR"),
                AudioUtils.GetFmodAsset("zombiescreamsamb"), -2, -2, 150, true, 0)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("ZombieScreamsAmbience-GLOBAL"),
                AudioUtils.GetFmodAsset("zombiescreamsamb"), -2, -2, 150, true, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("VictorTsoi-BloodGroup-NEAR"),
                AudioUtils.GetFmodAsset("Виктор Цой - Группа крови"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("VictorTsoi-BloodGroup-FAR"),
                AudioUtils.GetFmodAsset("Виктор Цой - Группа крови"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("VictorTsoi-SunStar-NEAR"),
                AudioUtils.GetFmodAsset("Виктор Цой - Звезда по имени Солнце"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("VictorTsoi-SunStar-FAR"),
                AudioUtils.GetFmodAsset("Виктор Цой - Звезда по имени Солнце"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("VictorTsoi-MMVSSU-NEAR"),
                AudioUtils.GetFmodAsset("Виктор Цой - Мама, мы все сошли с ума"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("VictorTsoi-MMVSSU-FAR"),
                AudioUtils.GetFmodAsset("Виктор Цой - Мама, мы все сошли с ума"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("VictorTsoi-IWantChanges-NEAR"),
                AudioUtils.GetFmodAsset("Виктор Цой - Хочу перемен"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("VictorTsoi-IWantChanges-FAR"),
                AudioUtils.GetFmodAsset("Виктор Цой - Хочу перемен"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("DolgAgitation-NEAR"),
                AudioUtils.GetFmodAsset("ДОЛГ!"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("DolgAgitation-FAR"),
                AudioUtils.GetFmodAsset("ДОЛГ!"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("SlishSamIdiNahuy-NEAR"),
                AudioUtils.GetFmodAsset("Пошел Нахуй"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("SlishSamIdiNahuy-FAR"),
                AudioUtils.GetFmodAsset("Пошел Нахуй"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("CS2Cache-CTSpawnClearAudio-NEAR"),
                AudioUtils.GetFmodAsset("CS2 Cache radio music - ct spawn Чистый звук"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("CS2Cache-CTSpawnClearAudio-FAR"),
                AudioUtils.GetFmodAsset("CS2 Cache radio music - ct spawn Чистый звук"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("CS2Cache-CTSpawn-NEAR"),
                AudioUtils.GetFmodAsset("CS2 Cache Music - CT Spawn"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("CS2Cache-CTSpawn-FAR"),
                AudioUtils.GetFmodAsset("CS2 Cache Music - CT Spawn"), 3, 8, 25, false, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("GeneratorsAmbienceSound(HL2EP1Citadel)Updated-VERYFAR"),
                AudioUtils.GetFmodAsset("GeneratorsAmbienceSound(HL2EP1Citadel)Updated"), 2, 5, 3500, false, 0)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("GeneratorsAmbienceSound(HL2EP1Citadel)Updated-GLOBAL"),
                AudioUtils.GetFmodAsset("GeneratorsAmbienceSound(HL2EP1Citadel)Updated"), 2, 5, 3500, false, 0)
                .Register();
            new RandomSoundPlayerPrefab3(PrefabInfo.WithTechType("GeneratorsAmbienceSound(HL2EP1Citadel)Old-VERYFAR"),
                AudioUtils.GetFmodAsset("GeneratorsAmbienceSound(HL2EP1Citadel)Old"), 2, 5, 3500, false, 0)
                .Register();
            new RandomSoundPlayerPrefab4(PrefabInfo.WithTechType("GeneratorsAmbienceSound(HL2EP1Citadel)Old-GLOBAL"),
                AudioUtils.GetFmodAsset("GeneratorsAmbienceSound(HL2EP1Citadel)Old"), 2, 5, 3500, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("Portal Revolution - Dihydrogenmonoxide Remaster"),
                AudioUtils.GetFmodAsset("Portal Revolution - Dihydrogenmonoxide Remaster"), 0, 0, 30, false, 0)
                .Register();
            new RandomSoundPlayerPrefab(PrefabInfo.WithTechType("PortalRevolution-DihydrogenmonoxideMusic-NEAR"),
                AudioUtils.GetFmodAsset("Portal Revolution - Dihydrogenmonoxide Remaster"), 0, 0, 30, false, 0)
                .Register();
            new RandomSoundPlayerPrefab2(PrefabInfo.WithTechType("PortalRevolution-DihydrogenmonoxideMusic-FAR"),
                AudioUtils.GetFmodAsset("Portal Revolution - Dihydrogenmonoxide Remaster"), 0, 0, 30, false, 0)
                .Register();
        }
    }
}