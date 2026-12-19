using UnityEngine;

namespace CraterGeneratorsMod.Mono.Util;

public class CGMRadiationSource : MonoBehaviour
{
    public float radius;
    public float intensity;

    private void OnEnable()
    {
        CGMRadiationManager.Register(this);
    }

    private void OnDisable()
    {
        CGMRadiationManager.Unregister(this);
    }

    private void OnDestroy()
    {
        CGMRadiationManager.Unregister(this);
    }
}