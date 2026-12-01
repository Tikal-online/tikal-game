using Games.Domain.Enums;
using Games.Domain.Types;

namespace Games.Domain.Entities.Moves;

public sealed class RecruitMove : Move
{
    private static readonly int RecruitCost = 1;

    public required HexCoordinate Coordinate { get; init; }

    public required TroopType TroopType { get; init; }

    public bool Apply(Game game)
    {
        if (game.RemainingActionPoints < RecruitCost)
        {
            return false;
        }

        var validTiles = game.GetRecruitableTiles();

        var tile = validTiles.FirstOrDefault(t => t.Coordinate == Coordinate);

        if (tile is null)
        {
            return false;
        }

        tile.RecruitTroop(game.CurrentPlayer, TroopType);
        game.RemainingActionPoints -= RecruitCost;

        return true;
    }
}