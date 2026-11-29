using Games.Contracts.Enums;

namespace Games.Contracts.Models.Moves;

public sealed record RecruitMoveModel : MoveModel
{
    public required HexCoordinateModel Coordinate { get; init; }

    public required TroopTypeModel TroopType { get; init; }
}