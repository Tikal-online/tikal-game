namespace Games.Contracts.Models;

public abstract record TileModel
{
    public required TravelCostModel Costs { get; set; }

    public required HexCoordinateModel Coordinate { get; set; }

    public List<TroopAssignmentModel> TroopAssignments { get; set; } = [];
}