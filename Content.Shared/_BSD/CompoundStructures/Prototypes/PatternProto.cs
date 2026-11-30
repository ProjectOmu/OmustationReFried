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
    [DataField]
    public Dictionary<HashSet<ProtoId<CompositTypePrototype>>, string> TypeToSymbolDict;
    [DataField]
    public string AnySymbol = "A";
    [DataField]
    public string EmptySymbol = "-";
    [DataField]
    public List<List<string>> Pattern;
}