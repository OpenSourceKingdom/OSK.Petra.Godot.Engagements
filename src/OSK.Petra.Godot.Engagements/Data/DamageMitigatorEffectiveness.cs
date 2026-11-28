using Godot;

namespace OSK.Petra.Godot.Engagements.Data;

[Tool]
[GlobalClass]
public abstract partial class DamageMitigatorEffectiveness : Resource
{
    public abstract string MitigatorTypeId { get; }

    [Export]
    public float Effectiveness { get; set; }
}
