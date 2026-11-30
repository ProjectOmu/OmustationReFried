using Content.Shared._BSD.CompoundStructures.OtherDataTypes;
using Robust.Shared.Prototypes;

namespace Content.Shared._BSD.CompoundStructures.Components;

[RegisterComponent]
public sealed partial class CompoundStructureOriginComponent : Component
{
    [DataField]
    public EntityPrototype ControllEntityProto;
}