namespace Content.Shared._Omu.DoAfter;

[ByRefEvent]
public record struct DoAfterUsedDelayEvent(EntityUid User, float Multiplier = 1f, bool Cancelled = false);