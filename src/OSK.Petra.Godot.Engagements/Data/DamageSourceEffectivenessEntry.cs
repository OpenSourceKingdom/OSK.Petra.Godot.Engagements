using Godot;
using OSK.Petra.Godot.Primitives.Data.Nullables;

namespace OSK.Petra.Godot.Engagements.Data;

[Tool]
[GlobalClass]
public abstract partial class DamageSourceEffectivenessEntry: Resource
{
    public abstract string SourceTypeId { get; }

    [Export]
    public NullableFloat DefaultEffectiveness { get; set; }

    [Export]
    public DamageMitigatorEffectiveness[] MitigatorEffectivnessCollection { get; set; }
}
