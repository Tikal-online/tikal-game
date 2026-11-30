using Games.Domain.Enums;
using Games.Domain.Types;

namespace Games.Domain.Entities;

public abstract class Tile
{
    public long Id { get; set; }

    public long GameId { get; set; }

    public Game Game { get; set; } = null!;

    public abstract TileType Type { get; }

    public required TravelCosts Costs { get; set; }

    public required HexCoordinate Coordinate { get; init; }

    public ICollection<TroopAssignment> TroopAssignments { get; set; } = [];

    public void Rotate(int steps)
    {
        Costs = Costs.Rotate(steps);
    }

    public void RecruitTroop(Player player, TroopType troopType)
    {
        var existing = TroopAssignments.FirstOrDefault(a => a.Player == player && a.TroopType == troopType);

        if (existing is not null)
        {
            existing.Count += 1;
            return;
        }

        var newAssignment = new TroopAssignment()
        {
            Tile = this,
            Player = player,
            TroopType = troopType,
            Count = 1
        };

        TroopAssignments.Add(newAssignment);
    }
}