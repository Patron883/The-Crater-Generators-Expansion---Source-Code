using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Handlers;
using Story;
using System;
using UnityEngine;

namespace CraterGeneratorsMod.PrefabFiles.StoryProps.Terminals
{
    public class KeypadDoor
    {
        public KeypadDoor(string classID, string accessCode)
        {
            this.prefabInfo = PrefabInfo.WithTechType(classID, false, null).WithFolderPath(CgmPrefabFolders.StoryThings);
            this.accessCode = accessCode;
        }

        public void Register()
        {
            this.prefab = new CustomPrefab(this.prefabInfo);
            this.prefab.SetGameObject(new CloneTemplate(this.prefabInfo, "48a5564b-e632-4666-9e7c-f377fbc4fd23")
            {
                ModifyPrefab = delegate (GameObject terminalPrefab)
                {
                    var console = terminalPrefab.transform.GetChild(0).GetComponent<KeypadDoorConsole>();
                    console.accessCode = this.accessCode;
                    terminalPrefab.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
                }
            });
            this.prefab.Register();
        }

        public CustomPrefab prefab;

        public PrefabInfo prefabInfo;

        public string accessCode;
    }
}
