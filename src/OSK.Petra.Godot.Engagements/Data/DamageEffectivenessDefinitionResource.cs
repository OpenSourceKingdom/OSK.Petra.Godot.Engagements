using Godot;

namespace OSK.Petra.Godot.Engagements.Data;

[GlobalClass]
public partial class DamageEffectivenessDefinitionResource: Resource
{
    #region Variables

    [Export]
    public float DefaultEffectiveness { get; set; }

    [Export]
    public DamageSourceEffectivenessEntry[] EffectivenessEntries { get; set; }

    #endregion
}
