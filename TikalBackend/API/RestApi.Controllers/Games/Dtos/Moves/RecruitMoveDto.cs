using System.Text.Json.Serialization;
using RestApi.Controllers.Shared.Dtos.Enums;

namespace RestApi.Controllers.Games.Dtos.Moves;

public sealed record RecruitMoveDto : MoveDto
{
    public required HexCoordinateDto Coordinate { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public required TroopTypeDto TroopType { get; set; }
}