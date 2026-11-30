using Robust.Shared.Prototypes;

namespace Content.Shared._BSD.CompoundStructures.Prototypes;

[Prototype]
public sealed partial class CompositTypePrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = string.Empty;
}