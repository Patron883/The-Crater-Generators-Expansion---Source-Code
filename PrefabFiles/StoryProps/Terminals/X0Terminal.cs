using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Handlers;
using Story;
using System;
using UnityEngine;

namespace CraterGeneratorsMod.Prefabs.Precursors
{
    public class DataTerminal
    {
        public enum TerminalType
        {
            A,
            B,
            C
        }
        public DataTerminal(string classID, Story.GoalType storyGoalType, string storyGoalKey, string pdaEntryTitle, string pdaEntryDesc, TerminalType terminalType, Texture2D pdaImage = null, Sprite pdaPopupImage = null)
        {
            this.prefabInfo = PrefabInfo.WithTechType(classID, false, null).WithFolderPath(CgmPrefabFolders.StoryThings);

            this.storyGoalType = storyGoalType;
            this.storyGoalKey = storyGoalKey;

            PDAHandler.AddEncyclopediaEntry(classID, CustomPdaPaths.CGMPrecursorResearchPath, pdaEntryTitle, pdaEntryDesc, pdaImage, pdaPopupImage, null, null);

            this.terminalType = terminalType;
        }

        public void Register()
        {
            string selectedTerminal = this.terminalType switch
            {
                TerminalType.A => terminalTypeA,
                TerminalType.B => terminalTypeB,
                TerminalType.C => terminalTypeC,
                _ => terminalTypeA
            };

            this.prefab = new CustomPrefab(this.prefabInfo);

            this.prefab.SetGameObject(new CloneTemplate(this.prefabInfo, selectedTerminal)
            {
                ModifyPrefab = delegate (GameObject terminalPrefab)
                {
                    StoryHandTarget component = terminalPrefab.GetComponent<StoryHandTarget>();
                    component.goal.goalType = this.storyGoalType;
                    component.goal.key = this.storyGoalKey;
                    terminalPrefab.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
                }
            });
            this.prefab.Register();
        }

        public CustomPrefab prefab;

        public PrefabInfo prefabInfo;

        public Story.GoalType storyGoalType;

        public string storyGoalKey; 
        
        public TerminalType terminalType;

        public string terminalTypeA = "d200d747-b802-43f4-80b1-5c3d2155fbcd";
        public string terminalTypeB = "dd3bf908-badb-4c8c-a195-eb50be09df63";
        public string terminalTypeC = "b629c806-d3cd-4ee4-ae99-7b1359b60049";
    }
}
