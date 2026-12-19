using Nautilus.Assets;

namespace CraterGeneratorsMod.Extensions;

public static class PrefabInfoExtensions
{
    public static PrefabInfo WithFolderPath(this PrefabInfo info, string folderPath)
    {
        return info.WithFileName($"{folderPath}/{info.ClassID}");
    }
}