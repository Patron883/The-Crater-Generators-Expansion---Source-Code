using FMOD;
using Nautilus.Extensions;
using Nautilus.Handlers;
using Nautilus.Utility;
using System.Collections;
using UnityEngine;

namespace CraterGeneratorsMod.Registration.Audio;

public static class ModAudio
{
    private static AssetBundle Bundle => Plugin.AudioBundle;

    public const string SfxBus = "bus:/master/SFX_for_pause/PDA_pause/all/SFX";
    private const string IndoorBus = "bus:/master/SFX_for_pause/PDA_pause/all/indoorsounds";
    private const string ReverbSendBus = "bus:/master/SFX_for_pause/PDA_pause/all/SFX/reverbsend";
    private const string SfxCreatures = "bus:/master/SFX_for_pause/PDA_pause/all/SFX/creatures";

    internal static bool AudioFinishedLoading { get; private set; }
    public static void RegisterMainMenuAudio()
    {
        // MAIN MENU MUSIC 2:
        var sound = AudioUtils.CreateSound(Plugin.titleAssetBundle.LoadAsset<AudioClip>("Half-Life 2 - Triage At Dawn No CopyRight"),
            AudioUtils.StandardSoundModes_2D | MODE.LOOP_NORMAL);
        sound.AddFadeOut(2);
        CustomSoundHandler.RegisterCustomSound("TriageAtDawn", sound, AudioUtils.BusPaths.Music);
    }


    public static IEnumerator RegisterAudioAsync(WaitScreenHandler.WaitScreenTask task)
    {
        yield return RegisterAudioAsyncInternal(task);
        AudioFinishedLoading = true;
    }

    private static IEnumerator RegisterAudioAsyncInternal(WaitScreenHandler.WaitScreenTask task)
    {
        // ====== GENERAL SOUNDS ======
        task.Status = "audio (general)";
        yield return null;

        //MUSIC первой очереди:
        RegisterSound("MonolithVoice", "Stalker_Severa_-_Monolit_-_zov_(SkySound.cc)", SfxBus, 10, 150, 1f, true);
        RegisterSound("MonolithVoiceClose", "Stalker_Severa_-_Monolit_-_zov_(SkySound.cc)", SfxBus, 10, 30, 1f, true);
        RegisterMusic("MonolithVoiceM", "Stalker_Severa_-_Monolit_-_zov_(SkySound.cc)", 6f);
        RegisterMusic("MonolithVoiceCloseM", "Stalker_Severa_-_Monolit_-_zov_(SkySound.cc)", 5f);
        RegisterMusic("CS2 Cache Music - CT SpawnM", "CS2 Cache Music - CT Spawn cache_music_pop", 2f);
        RegisterMusic("CS2 Cache Music - CT SpawnMNoCopyrightIHopeM", "CS2 Cache radio music - ct spawn  Remix  Чистый звук", 1f);
        RegisterMusic("CS2 Cache Music - CT SpawnMNoCopyrightIHopeMyMixM", "CS2 Cache radio music - ct spawn Remix Чистый звук my mix", 1f);
        RegisterMusic("CS2 Cache Music - CT SpawnMyMixM", "CS2 Cache Music - CT Spawn cache_music_pop my mix", 2f);
        RegisterMusic("HL2 Triage At Dawn Copyright Warning RemixM", "Half-Life 2 - Triage at Dawn [10 Years Anniversary Remix]", 1f);
        RegisterMusic("HL2 Triage At Dawn No Copyright RemixM", "Half-Life 2 - Triage At Dawn No CopyRight2", 1f);
        RegisterMusic("Kocmoc Mix M", "Kocmoc Mix", 2f);
        RegisterMusic("GeneratorsWarp", "GeneratorsWarp", 2f);
        RegisterMusic("GeneratorsWarpFaster", "GeneratorsWarpFaster", 2f);
        RegisterMusic("X1Theme1", "Portal Revolution - Dihydrogenmonoxide Remaster", 1f);
        RegisterSound("Готель Вараш", "Stalker 2 do sliz, nervacia - Готель Вараш", SfxBus,4, 12, 1f, true);
        RegisterMusic("STALKER2-LimanskAmbience", "Stalker 2 Cost Of Hope - Lymansk Entrance", 0.2f);
        RegisterMusic("STALKER2-LimanskAmbience2", "Stalker 2 Cost Of Hope - The Streets", 0.2f);
        RegisterSound("Kocmoc Mix", "Kocmoc Mix", SfxBus, 8, 25, 1f, true);
        RegisterSound("HL2 Triage At Dawn Copyright Warning Remix", "Half-Life 2 - Triage at Dawn [10 Years Anniversary Remix]", SfxBus, 8, 25, 1f, true);
        RegisterSound("HL2 Triage At Dawn No Copyright Remix", "Half-Life 2 - Triage At Dawn No CopyRight2", SfxBus, 8, 25, 1f, true);
        RegisterSound("Мереживо", "Stalker 2 Shmiska - Мереживо", SfxBus, 8, 25, 1f, true);
        RegisterSound("Мереживо", "Stalker 2 Shmiska - Мереживо", SfxBus, 8, 25, 1f, true);
        RegisterSound("GeneratorsAmbienceSound(HL2EP1Citadel)Updated", "HL2 Ep1 Citadel Ambience Generators Updated", SfxBus, 3400, 3500, 10f, true);
        RegisterSound("GeneratorsAmbienceSound(HL2EP1Citadel)Old", "HL2 Ep1 Citadel Ambience Generators", SfxBus, 3400, 3500, 10f, true);

        //Звуки 4 блока и дрон(дрон):
        RegisterSound("RadiationSlow", "geiger-counter-squeaky-close-sharp", SfxBus, 10, 20, 1f, true);
        RegisterSound("Radiation", "geiger-counter-squeaky-close-sharpSHORTER", SfxBus, 10, 20, 1f, true);
        RegisterSound("RadiationLouder", "Радиация", SfxBus, 10, 20, 1f, true);
        RegisterSound("DroneSound", "DroneSound", SfxBus, 3, 30, 1f, true);

        //MUSIC второй очереди:
        RegisterSound("Прекрасное Далеко", "Татьяна Дасковская - Прекрасное Далеко", SfxBus, 8, 25, 1f, true);
        RegisterSound("Бункер Сидоровича", "Бункер Сидоровича (Ingame ver)", SfxBus, 8, 25, 1f, true);

        //AMBIENCE:
        RegisterSound("monotonouswind", "monotonous-wind", SfxBus, 370, 500, -2, true);
        RegisterSound("howlingwindgen", "howling-wind", SfxBus, 30, 40, -2f, true);
        RegisterSound("howlingwindamb", "howling-wind", SfxBus, 370, 500, -2, true);
        RegisterSound("howlingwind2amb", "howling-wind 1", SfxBus, 370, 500, -2, true);
        RegisterSound("howlingwind2gen", "howling-wind 1", SfxBus, 30, 40, -2, true);
        RegisterSound("zonescreamsgen", "Боль Зоны", SfxBus, 30, 40, -2f, true);
        RegisterSound("zonescreamsamb", "Боль Зоны", SfxBus, 100, 150, -2, true);
        RegisterSound("psygen", "Пси Излучение", SfxBus, 30, 30, -2f, true);
        RegisterSound("psyamb", "Пси Излучение", SfxBus, 150, 150, -2, true);
        RegisterSound("zonescreamsgenoneshot", "Боль Зоны", SfxBus, 40, 40, -2f, false);
        RegisterSound("zonescreamsamboneshot", "Боль Зоны", SfxBus, 150, 150, -2, false);
        RegisterSound("zombiescreamsgenoneshot", "Стоны Зомби", SfxBus, 40, 40, -2f, false);
        RegisterSound("zombiescreamsamboneshot", "Стоны Зомби", SfxBus, 150, 150, -2, false);
        RegisterSound("zombiescreamsgen", "Стоны Зомби", SfxBus, 30, 40, -2f, true);
        RegisterSound("zombiescreamsamb", "Стоны Зомби", SfxBus, 100, 150, -2, true);

        RegisterSound("GeneratorsSiren", "GeneratorsSiren", SfxBus, 35, 50, 0, true);
        RegisterSound("GeneratorsSiren1OneShot", "GeneratorsSiren1Shot", SfxBus, 100, 150, 0, false);
        RegisterSound("GeneratorsSiren1Looped", "GeneratorsSiren1Shot", SfxBus, 100, 150, 0, true);
        RegisterSound("GeneratorsSiren2OneShot", "GeneratorsSiren", SfxBus, 100, 150, 0, false);
        RegisterSound("GeneratorsSiren2Looped", "GeneratorsSiren", SfxBus, 100, 150, 0, true);

        RegisterSound("GeneratorsSiren1OneShotClose", "GeneratorsSiren1Shot", SfxBus, 10, 30, 0, false);
        RegisterSound("GeneratorsSiren1LoopedClose", "GeneratorsSiren1Shot", SfxBus, 10, 30, 0, true);
        RegisterSound("GeneratorsSiren2OneShotClose", "GeneratorsSiren", SfxBus, 10, 30, 0, false);
        RegisterSound("GeneratorsSiren2LoopedClose", "GeneratorsSiren", SfxBus, 10, 30, 0, true);

        RegisterSound("GeneratorsTopAmbience", "GeneratorsTopAmbience", SfxBus, 1500, 2000, 0, true);
        RegisterSound("GeneratorsTopgen", "GeneratorsTopAmbience", SfxBus, 60, 100, 0, true);
        RegisterSound("CitadelExplosionSoundOneShot", "CitadelExplosionSound", SfxBus, 40, 50, 0, false);
        RegisterSound("CitadelExplosionSoundLooped", "CitadelExplosionSound", SfxBus, 40, 50, 0, true);
        RegisterSound("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)OneShot", "GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)", SfxBus, 400, 600, 0, false);
        RegisterSound("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)Looped", "GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)", SfxBus, 400, 600, 0, true);
        RegisterSound("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)LongerOneShot", "GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)Longer", SfxBus, 400, 600, 0, false);
        RegisterSound("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)LongerLooped", "GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)Longer", SfxBus, 400, 600, 0, true);
        RegisterSound("TitlesHL2EP1SoundOneShot", "TitlesHL2EP1Sound", SfxBus, 50, 60, 0, false);
        RegisterSound("TitlesHL2EP1SoundLooped", "TitlesHL2EP1Sound", SfxBus, 50, 60, 0, true);
        RegisterSound("GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)Looped", "GeneratorsTopAmbience2(HL2EP1PreExplosionCitadel)Looped", SfxBus, 500, 600, 0, true);

        //MUSIC третьей очереди:
        RegisterSound("Виктор Цой - Звезда по имени Солнце", "Виктор Цой - Звезда по имени Солнце", SfxBus, 8, 25, 1f, true);
        RegisterSound("Виктор Цой - Мама, мы все сошли с ума", "Виктор Цой - Мама, мы все сошли с ума", SfxBus, 8, 25, 1f, true);
        RegisterSound("Виктор Цой - Хочу перемен", "Виктор Цой - Хочу перемен", SfxBus, 8, 25, 1f, true);
        RegisterSound("ДОЛГ!", "ДОЛГ!", SfxBus, 8, 25, 1f, true);
        RegisterSound("Пошел Нахуй", "Евгений Титов - Пошел Нахуй", SfxBus, 8, 25, 1f, true);
        RegisterSound("CS2 Cache Music - CT Spawn", "CS2 Cache Music - CT Spawn cache_music_pop", SfxBus, 8, 25, 1f, true);
        RegisterSound("CS2 Cache radio music - ct spawn Чистый звук", "CS2 Cache radio music - ct spawn  Remix  Чистый звук", SfxBus, 8, 25, 1f, true);
        RegisterSound("Portal Revolution - Dihydrogenmonoxide Remaster", "Portal Revolution - Dihydrogenmonoxide Remaster", SfxBus, 6, 30, 1f, true);
    }

    private static void RegisterSound(string id, string clipName, string bus, float minDistance = 10f,
        float maxDistance = 200f, float fadeDuration = 0, bool looping = false)
    {
        var mode = maxDistance >= 0 ? AudioUtils.StandardSoundModes_3D : AudioUtils.StandardSoundModes_2D;
        if (looping)
            mode |= MODE.LOOP_NORMAL;
        var sound = AudioUtils.CreateSound(Bundle.LoadAsset<AudioClip>(clipName), mode);
        if (maxDistance >= 0)
            sound.set3DMinMaxDistance(minDistance, maxDistance);

        if (fadeDuration > 0)
        {
            sound.AddFadeOut(fadeDuration);
        }

        CustomSoundHandler.RegisterCustomSound(id, sound, bus);
    }
    private static void RegisterMusic(string id, string clipName, float fadeOutDuration = 10f,
        bool useSoundEffectsBus = false, bool looping = false)
    {
        var mode = AudioUtils.StandardSoundModes_2D;
        if (looping)
            mode |= MODE.LOOP_NORMAL;
        var sound = AudioUtils.CreateSound(Bundle.LoadAsset<AudioClip>(clipName), mode);
        if (fadeOutDuration > Mathf.Epsilon)
            sound.AddFadeOut(fadeOutDuration);
        CustomSoundHandler.RegisterCustomSound(id, sound,
            useSoundEffectsBus ? "bus:/master/SFX_for_pause/PDA_pause/all" : AudioUtils.BusPaths.Music);
    }
}