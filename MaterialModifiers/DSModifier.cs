using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;

namespace CraterGeneratorsMod.MaterialModifiers;

public class DSModifier : MaterialModifier
{
    public override void EditMaterial(Material material, Renderer renderer, int materialIndex, MaterialUtils.MaterialType materialType)
    {
        //if (materialIndex == 0 || materialIndex == 1 || materialIndex == 2 || materialIndex == 3 || materialIndex == 4 || materialIndex == 5 || materialIndex == 6 || materialIndex == 7 || materialIndex == 8 || materialIndex == 9 || materialIndex == 10)
        //{
        material.SetFloat(ShaderPropertyID._MyCullVariable, 0f);
        //}
    }
}