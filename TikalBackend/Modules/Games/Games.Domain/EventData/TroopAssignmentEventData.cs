using Games.Domain.Enums;

namespace Games.Domain.EventData;

public sealed record TroopAssignmentEventData
{
    public required TroopType TroopType { get; init; }

    public required int Count { get; init; }

    public required string UserId { get; init; }
}