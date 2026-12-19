using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using Nautilus.Assets;
using Nautilus.Utility;
using UnityEngine;

namespace CraterGeneratorsMod.PrefabFiles
{
    public class CGMLightVol
    {
        public CGMLightVol(string classID, float range, float intensity, Color color, LightType type, LightShadows shadows, LargeWorldEntity.CellLevel cellLevel)
        {
            this.prefabInfo = PrefabInfo.WithTechType(classID, false, null).WithFolderPath(CgmPrefabFolders.Lights);
            this.range = range;
            this.intensity = intensity;
            this.color = color;
            this.type = type;
            this.shadows = shadows;
            this.celllevel = cellLevel;
        }
        public void Register()
        {
            this.prefab = new CustomPrefab(this.prefabInfo);
            this.prefab.SetGameObject(delegate ()
            {
                GameObject gameObject = new GameObject(this.prefabInfo.ClassID);
                var light = gameObject.AddComponent<Light>();
                light.type = this.type;
                light.range = this.range;
                light.color = this.color;
                light.intensity = this.intensity;
                light.shadows = this.shadows;
                PrefabUtils.AddBasicComponents(gameObject, this.prefabInfo.ClassID, this.prefabInfo.TechType, this.celllevel);

                var vfx = light.gameObject.AddComponent<VFXVolumetricLight>();
                vfx.color = this.color;
                vfx.intensity = this.intensity;
                vfx.range = this.range;
                vfx.lightType = this.type;

                return gameObject;
            });
            this.prefab.Register();
        }

        public CustomPrefab prefab;

        public PrefabInfo prefabInfo;

        public LargeWorldEntity.CellLevel celllevel;

        public float range;

        public float intensity;

        public Color color;

        public LightType type;

        public LightShadows shadows;
    }
}