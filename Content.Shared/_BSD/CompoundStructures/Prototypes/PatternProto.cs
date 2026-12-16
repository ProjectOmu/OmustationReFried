using System.Drawing;
using Robust.Shared.Prototypes;

namespace Content.Shared._BSD.CompoundStructures.Prototypes;

[Prototype]
public sealed partial class PatternPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = string.Empty;
    [DataField(required: true)]
    public ProtoId<CompositTypePrototype> OriginType;
    //This is in relation to the origin aka 0|0 is the origin pos
    [DataField]
    public Dictionary<HashSet<ProtoId<CompositTypePrototype>>, Vector2i> PatternDef;
}