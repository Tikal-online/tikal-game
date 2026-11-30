using System.Text.Json.Serialization;
using RestApi.Controllers.Shared.Dtos.Enums;

namespace RestApi.Controllers.Games.Dtos;

public sealed record TroopAssignmentDto
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public required TroopTypeDto TroopType { get; init; }

    public required int Count { get; init; }

    public required string UserId { get; init; }
}