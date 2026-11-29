using Games.Domain.Enums;
using Games.Domain.Types;

namespace Games.Domain.Entities.Moves;

public sealed class RecruitMove : Move
{
    public required HexCoordinate Coordinate { get; init; }

    public required TroopType TroopType { get; init; }

    private static readonly IReadOnlyList<MoveRule<RecruitMove>> Rules =
    [
        RecruitMoveRules.MustBeValidRecruitField
    ];

    public bool Validate(Game game) => Rules.All(rule => rule(game, this));
}

public static class RecruitMoveRules
{
    public static bool MustBeValidRecruitField(Game _, RecruitMove move)
    {
        return move.Coordinate.Q == 0 && move.Coordinate.R == 0;
    }
}