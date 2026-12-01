using Games.Contracts.Enums;

namespace Games.Contracts.Models;

public sealed record TroopAssignmentModel
{
    public required TroopTypeModel TroopType { get; init; }

    public required int Count { get; init; }

    public required string UserId { get; init; }
}