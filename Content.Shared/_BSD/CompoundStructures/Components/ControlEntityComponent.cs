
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
    public Dictionary<ProtoId<CompositTypePrototype>, EntityUid> EntityDic = new();
    // <summary>
    /// saves a instance of all active patterns of a given type and the related ajacency (protote? entity? datastruct?)
    /// </summary>
    [DataField]
    public Dictionary<ProtoId<PatternPrototype>, HashSet<Pattern>> PatternDic = new();

    public Dictionary<ProtoId<CompositTypePrototype>, int> DynamicLinkOfCompositStructTypeToBitarrayPos = new();
    public List<List<BitArray>> InternalMapOfExistance = new();
    public List<List<EntityUid?>> InternalMapOfExistanceEntityUids = new();
    public Vector2i InternalMapOfExistanceDimentions = new(0, 0);//by default we dont have a map
    public Vector2d RelativeWorldPos = new();
    #endregion
    #region Structure configuration
    [DataField]
    public HashSet<string> PermittedCompositTypes = new();
    [DataField]
    public HashSet<string> PermittedPatternTypes = new();
    [DataField]
    public bool PermitPatternOverlap = false;
    #endregion
    /// <summary>
    /// Most machines will perpetually operate in superposition mode but the mode exists mostly in case we loose structural cohesion and in future it may become relavent
    /// </summary>
    [DataField]
    public bool ActiveSuperposition = false;
}