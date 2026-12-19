using System;
using JetBrains.Annotations;

namespace CraterGeneratorsMod.Registration.Prefabs;

/// <summary>
/// Called during the first loading screen.
/// </summary>
[MeansImplicitUse]
[AttributeUsage(AttributeTargets.Method)]
public class PrefabRegistrationAttribute : Attribute
{
}