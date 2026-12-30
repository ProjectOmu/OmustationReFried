using Content.Shared._BSD.CompoundStructures.Components;

namespace Content.Shared._BSD.CompoundStructures.Events;

/// <summary>
/// Raised on EVERY entity that is beeing subsumed into the superposition
/// </summary>
/// <param name="Ent">ID of the new controll entity</param>
[ByRefEvent]
public record struct StartSuperpositionFormationEvent(Entity<CompoundStructureControlEntityComponent> ControlEnt);

/// <summary>
/// Raised on EVERY entity that was subsumed into the superposition
/// </summary>
/// <param name="Ent">ID of the new controll entity</param>
[ByRefEvent]
public record struct FinishedSuperpositionFormationEvent(Entity<CompoundStructureControlEntityComponent> ControlEnt);