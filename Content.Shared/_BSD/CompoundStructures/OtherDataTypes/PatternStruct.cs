using Content.Shared._BSD.CompoundStructures.Components;

namespace Content.Shared._BSD.CompoundStructures.OtherDataTypes;

public struct Pattern
{
    string PatternType { get; set; }
    EntityUid OriginEnt { get; set; }
    HashSet<Entity<CompoundStructureCompositEntityComponent>> ContainedEntities { get; set; }
}