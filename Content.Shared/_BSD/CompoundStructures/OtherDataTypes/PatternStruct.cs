using Content.Shared._BSD.CompoundStructures.Components;

namespace Content.Shared._BSD.CompoundStructures.OtherDataTypes;

public struct Pattern
{
    string PatternType { get; set; }
    HashSet<Entity<CompoundStructureCompositEntityComponent>> ContainedEntities { get; set; }
    int PatternID { get; set; }
}