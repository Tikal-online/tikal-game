using Games.Contracts.Models.Moves;
using RestApi.Controllers.Games.Dtos.Moves;
using Riok.Mapperly.Abstractions;

namespace RestApi.Controllers.Games.Mappers;

[Mapper]
internal static partial class MoveModelMapper
{
    // Dto --> Model
    [MapDerivedType<RecruitMoveDto, RecruitMoveModel>]
    public static partial MoveModel MoveDtoToMoveModel(MoveDto moveDto);
}