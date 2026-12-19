using UnityEngine;

namespace CraterGeneratorsMod.Mono;

public class IgnoreRadiationSuit : MonoBehaviour
{
    [SerializeField] private RadiatePlayerInRange radiatePlayerInRange;
    [SerializeField] private DamagePlayerInRadius damagePlayerInRadius;

    private float originalDamage;

    private void Start()
    {
        radiatePlayerInRange.enabled = true;
        damagePlayerInRadius.damageAmount = originalDamage;
    }
}