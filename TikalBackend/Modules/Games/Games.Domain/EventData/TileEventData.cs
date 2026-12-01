using Games.Domain.Types;

namespace Games.Domain.EventData;

public abstract record TileEventData
{
    public required TravelCosts Costs { get; set; }

    public required HexCoordinate Coordinate { get; set; }

    public List<TroopAssignmentEventData> TroopAssignments { get; set; } = [];
}