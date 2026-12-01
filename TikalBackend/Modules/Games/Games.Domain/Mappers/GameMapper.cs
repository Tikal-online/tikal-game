using Games.Domain.Entities;
using Games.Domain.EventData;
using Riok.Mapperly.Abstractions;

namespace Games.Domain.Mappers;

[Mapper]
internal static partial class GameMapper
{
    // Domain --> EventData
    public static partial GameEventData GameToGameEventData(Game game);

    [MapDerivedType<EmptyTile, EmptyTileEventData>]
    [MapDerivedType<TreasureTile, TreasureTileEventData>]
    [MapDerivedType<VolcanoTile, VolcanoTileEventData>]
    [MapDerivedType<TempleTile, TempleTileEventData>]
    public static partial TileEventData TileToTileEventData(Tile tile);

    [MapProperty(nameof(TroopAssignment.Player.UserId), nameof(TroopAssignmentEventData.UserId))]
    private static partial TroopAssignmentEventData TroopAssignmentToTroopAssignmentEventData(TroopAssignment troopAssignment);
}