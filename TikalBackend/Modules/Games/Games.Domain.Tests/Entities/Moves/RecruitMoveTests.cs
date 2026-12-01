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

    [Theory]
    [ClassData(typeof(ValidRecruitMoves))]
    public void GivenValidMove_WhenApplyMove_ThenAddsTroopAssignment(Game game, RecruitMove move)
    {
        // when
        game.ApplyMove(move);

        var tile = game.Tiles.Single(t => t.Coordinate == move.Coordinate);

        var assignment = tile.TroopAssignments.FirstOrDefault(ta => ta.Player == game.CurrentPlayer && ta.TroopType == move.TroopType);

        // then
        Assert.Multiple(
            () => Assert.NotNull(assignment),
            () => Assert.Equal(1, assignment?.Count)
        );
    }

    [Theory]
    [ClassData(typeof(ValidRecruitMoves))]
    public void GivenValidMove_WhenApplyMove_ThenDeductsActionPoints(Game game, RecruitMove move)
    {
        // given
        var pointsBefore = game.RemainingActionPoints;

        // when
        game.ApplyMove(move);

        var tile = game.Tiles.Single(t => t.Coordinate == move.Coordinate);

        var assignment = tile.TroopAssignments.FirstOrDefault(ta => ta.Player == game.CurrentPlayer && ta.TroopType == move.TroopType);

        // then
        Assert.Equal(pointsBefore, game.RemainingActionPoints + 1);
    }

    [Theory]
    [ClassData(typeof(ValidRecruitMoves))]
    public void GivenValidMove_WhenApplyMoveMultipleTimes_ThenUpdatesSameTroopAssigment(Game game, RecruitMove move)
    {
        // when
        game.ApplyMove(move);
        game.ApplyMove(move);
        game.ApplyMove(move);

        var tile = game.Tiles.Single(t => t.Coordinate == move.Coordinate);

        var assignment = tile.TroopAssignments.FirstOrDefault(ta => ta.Player == game.CurrentPlayer && ta.TroopType == move.TroopType);

        // then
        Assert.Multiple(
            () => Assert.NotNull(assignment),
            () => Assert.Equal(3, assignment?.Count)
        );
    }
}