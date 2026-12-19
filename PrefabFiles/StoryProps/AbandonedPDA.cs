using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using Story;

namespace CraterGeneratorsMod.PrefabFiles.StoryProps;

public class AbandonedPda
{
    private PrefabInfo Info { get; }
    private string DatabankId { get; }
    private string LWE { get; }

    public AbandonedPda(string classId, string databankId)
    {
        Info = PrefabInfo.WithTechType(classId).WithFolderPath(CgmPrefabFolders.StoryThings);
        DatabankId = databankId;
    }

    public void Register()
    {
        var prefab = new CustomPrefab(Info);
        prefab.SetGameObject(new CloneTemplate(Info, "02dbd99a-a279-4678-9be7-a21202862cb7")
        {
            ModifyPrefab = obj =>
            {
                obj.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
                obj.GetComponent<StoryHandTarget>().goal = new StoryGoal(DatabankId, Story.GoalType.Encyclopedia, 0);
            }
        });
        prefab.Register();
    }
}
public class AbandonedPda2
{
    private PrefabInfo Info { get; }
    private string DatabankId { get; }
    private string DatabankId2 { get; }
    private string LWE { get; }

    public AbandonedPda2(string classId, string databankId, string databankId2)
    {
        Info = PrefabInfo.WithTechType(classId).WithFolderPath(CgmPrefabFolders.StoryThings);
        DatabankId = databankId;
        DatabankId2 = databankId2;
    }

    public void Register()
    {
        var prefab = new CustomPrefab(Info);
        prefab.SetGameObject(new CloneTemplate(Info, "02dbd99a-a279-4678-9be7-a21202862cb7")
        {
            ModifyPrefab = obj =>
            {
                obj.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
                obj.GetComponent<StoryHandTarget>().goal = new StoryGoal(DatabankId, Story.GoalType.Encyclopedia, 0);
                StoryHandTarget storyhandtarger2 = obj.AddComponent<StoryHandTarget>();
                storyhandtarger2.goal = new StoryGoal(DatabankId2, Story.GoalType.Encyclopedia, 0);
            }
        });
        prefab.Register();
    }
}