

using Content.Shared._BSD.CompoundStructures.Components;
using Content.Shared._BSD.CompoundStructures.OtherDataTypes;
using Content.Shared._BSD.CompoundStructures.Prototypes;
using Content.Shared.GameTicking.Events;
using Robust.Shared.Prototypes;

namespace Content.Shared._BSD.CompoundStructures;

public sealed partial class SharedCompoundStructurePatternSystem : EntitySystem
{
    private int _numPatterns = 0;
    public override void Initialize()
    {
        SubscribeLocalEvent<RoundStartingEvent>(ResetSystem);
    }
    private void ResetSystem(ref RoundStartingEvent ev)
    {
        _numPatterns = 0;
    }
    public Pattern CreateNewPattern()
    {
        Pattern returnPattern = new();
        return returnPattern;
    }
}