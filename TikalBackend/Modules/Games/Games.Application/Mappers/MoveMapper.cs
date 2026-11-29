using Games.Contracts.Models.Moves;
using Games.Domain.Entities.Moves;
using Riok.Mapperly.Abstractions;

namespace Games.Application.Mappers;

[Mapper]
internal static partial class MoveMapper
{
    // Entity --> Model
    [MapDerivedType<RecruitMove, RecruitMoveModel>]
    public static partial MoveModel MoveToMoveModel(Move move);

    // Model --> Entity
    [MapDerivedType<RecruitMoveModel, RecruitMove>]
    public static partial Move MoveModelToMove(MoveModel moveModel);
}