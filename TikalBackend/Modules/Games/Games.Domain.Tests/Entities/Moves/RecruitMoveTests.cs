using Games.Domain.Entities;
using Games.Domain.Entities.Moves;
using Games.Domain.Enums;
using Games.Domain.Errors;
using Games.Domain.Tests.Data;
using Games.Domain.Tests.Data.Moves;
using Games.Domain.Types;
using OneOf.Types;

namespace Games.Domain.Tests.Entities.Moves;

public sealed class RecruitMoveTests
{
    [Theory]
    [ClassData(typeof(PlaceTileGames))]
    public void GivenGameInPlaceTilePhase_WhenApplyMove_ThenReturnsInvalidTurnPhaseError(Game game)
    {
        // given
        var move = new RecruitMove()
        {
            TroopType = TroopType.Worker,
            Coordinate = new HexCoordinate(0, 0)
        };

        // when
        var result = game.ApplyMove(move);

        // then
        Assert.IsType<InvalidTurnPhaseDomainError>(result.Value);
    }

    [Theory]
    [ClassData(typeof(InvalidRecruitMoves))]
    public void GivenInvalidMove_WhenApplyMove_ThenReturnsInvalidMoveError(Game game, RecruitMove move)
    {
        // when
        var result = game.ApplyMove(move);

        // then
        Assert.IsType<InvalidMoveDomainError>(result.Value);
    }

    [Theory]
    [ClassData(typeof(ValidRecruitMoves))]
    public void GivenValidMove_WhenApplyMove_ThenReturnsSuccess(Game game, RecruitMove move)
    {
        // when
        var result = game.ApplyMove(move);

        // then
        Assert.IsType<Success>(result.Value);
    }
}