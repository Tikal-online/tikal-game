using Games.Domain.Enums;
using Games.Domain.Types;

namespace Games.Domain.Entities.Moves;

public sealed class RecruitMove : Move
{
    public required HexCoordinate Coordinate { get; init; }

    public required TroopType TroopType { get; init; }

    public bool Apply(Game game)
    {
        var validTiles = game.GetRecruitableTiles();

        var tile = validTiles.FirstOrDefault(t => t.Coordinate == Coordinate);

        if (tile is null)
        {
            return false;
        }

        tile.RecruitTroop(game.CurrentPlayer, TroopType);

        return true;
    }
}