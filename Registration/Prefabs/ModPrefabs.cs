namespace CraterGeneratorsMod.Registration.Prefabs;
public static class ModPrefabs
{
    public static void RegisterEVERYTHING()
    {
        RegisterAudioPrefabs.RegisterAllAudioPrefabs();
        RegisterPrefabs.RegisterAllPrefabs();
        RegisterMiscPrefabs.RegisterAllMiscPrefabs();
    }
}