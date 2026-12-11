using Content.Shared._BSD.CompoundStructures.OtherDataTypes;

namespace Content.Shared._BSD.CompoundStructures.Components;

[RegisterComponent]
public sealed partial class CompoundStructureCompositEntityComponent : Component
{
    [DataField]
    public HashSet<EntityUid?> ControllEntity = new();
    /// <summary>
    /// If the given entity is permitted to be part of 2 composit structures, system supports it shoud be a edge case if it even ever happens, use patterns for structures within strucutres!
    /// </summary>
    [DataField]
    public bool PermitMultiClaimingLocalOverride = false;
    [DataField]
    public HashSet<string> CompositTypes = new();
    [DataField]
    public HashSet<Pattern> ConnectedPatterns;
}