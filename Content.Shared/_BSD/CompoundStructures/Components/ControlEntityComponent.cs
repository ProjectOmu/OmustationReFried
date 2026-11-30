
using System.Collections;
using Content.Shared._BSD.CompoundStructures.OtherDataTypes;
using Content.Shared._BSD.CompoundStructures.Prototypes;
using Robust.Shared.Prototypes;

namespace Content.Shared._BSD.CompoundStructures.Components;

[RegisterComponent]
public sealed partial class CompoundStructureControlEntityComponent : Component
{
    #region Data saving
    [DataField]
    public Dictionary<ProtoId<CompositTypePrototype>, EntityUid> EntityDic = new();//todo replace sting with protoid later
    // <summary>
    /// saves a instance of all active patterns of a given type and the related ajacency (protote? entity? datastruct?)
    /// </summary>
    [DataField]
    public Dictionary<ProtoId<PatternPrototype>, HashSet<Pattern>> PatternDic = new();

    public Dictionary<ProtoId<CompositTypePrototype>, int> DynamicLinkOfCompositStructTypeToBitmapPos = new();
    public List<List<BitArray>> InternalMapOfExistance = new();
    #endregion
    #region Structure configuration
    [DataField]
    public HashSet<string> PermittedCompositTypes = new();
    [DataField]
    public HashSet<string> PermittedPatternTypes = new();
    [DataField]
    public bool PermitPatternOverlap = false;
    #endregion
}