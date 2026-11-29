using Games.Domain.Enums;
using Games.Domain.Types;

namespace Games.Domain.Entities.Moves;

public sealed class RecruitMove : Move
{
    public required HexCoordinate Coordinate { get; init; }

    public required TroopType TroopType { get; init; }

    public bool Apply(Game game)
    {
        return Coordinate.Q == 0 && Coordinate.R == 0;
    }
}