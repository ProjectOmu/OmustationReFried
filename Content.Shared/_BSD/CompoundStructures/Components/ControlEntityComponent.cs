
using Content.Shared._BSD.CompoundStructures.OtherDataTypes;
using Robust.Shared.Prototypes;

namespace Content.Shared._BSD.CompoundStructures.Components;

[RegisterComponent]
public sealed partial class CompoundStructureControlEntityComponent : Component
{
    #region Data saving
    [DataField]
    public Dictionary<string, EntityUid> EntityDic = new();//todo replace sting with protoid later
    // <summary>
    /// saves a instance of all active patterns of a given type and the related ajacency (protote? entity? datastruct?)
    /// </summary>
    [DataField]
    public Dictionary<string, HashSet<int>> PatternDic = new();
    #endregion
    #region Structure configuration
    [DataField]
    public HashSet<string> PermittedCompositTypes = new();
    [DataField]
    public HashSet<string> PermittedPatternTypes = new();
    [DataField]
    public bool PermitPatternOverlap = false;
    [DataField]
    public HashSet<Pattern>? Patterns = new();
    #endregion
}