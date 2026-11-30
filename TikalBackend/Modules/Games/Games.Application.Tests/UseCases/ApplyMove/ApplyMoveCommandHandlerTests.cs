using Games.Application.DataAccess;
using Games.Application.UseCases.ApplyMove;
using Games.Contracts.Commands;
using Games.Contracts.Enums;
using Games.Contracts.Errors;
using Games.Contracts.Models;
using Games.Contracts.Models.Moves;
using Games.Domain.Entities;
using Games.Domain.Tests.Data;
using Moq;
using OneOf.Types;
using Shared.Contracts.Errors;

namespace Games.Application.Tests.UseCases.ApplyMove;

// Here we only test the general error cases aroung applying moves.
// Move specific errors / results are tested as part of the domain tests.
public sealed class ApplyMoveCommandHandlerTests
{
    // dependencies
    private readonly Mock<GameRepository> gameRepository;

    // under test
    private readonly ApplyMoveCommandHandler handler;

    public ApplyMoveCommandHandlerTests()
    {
        gameRepository = new Mock<GameRepository>();

        handler = new ApplyMoveCommandHandler(gameRepository.Object);
    }

    private void SetupHappyPath(Game game, ApplyMoveCommand command)
    {
        // game exists
        gameRepository.Setup(r => r.GetById(game.Id, TestContext.Current.CancellationToken))
            .ReturnsAsync(game);

        // game contains authenticated player
        var player = game.Players.First();
        player.UserId = command.UserId;

        // player is the current player
        game.CurrentTurnPosition = player.TurnPosition;
    }

    [Fact]
    public async Task GivenGameDoesntExist_WhenHandle_ThenReturnsGameNotFoundError()
    {
        // given
        var move = new RecruitMoveModel()
        {
            Coordinate = new HexCoordinateModel(0, 0),
            TroopType = TroopTypeModel.Worker
        };

        var command = new ApplyMoveCommand("userId", 1, move);

        gameRepository.Setup(r => r.GetById(1, TestContext.Current.CancellationToken))
            .ReturnsAsync(default(Game));

        // when
        var result = await handler.Handle(command, TestContext.Current.CancellationToken);

        // when
        Assert.IsType<GameNotFound>(result.Value);
    }

    [Theory]
    [ClassData(typeof(ValidGames))]
    public async Task GivenPlayerIsNotPartOfGame_WhenHandle_ThenReturnsUnpriviligedError(Game game)
    {
        var move = new RecruitMoveModel()
        {
            Coordinate = new HexCoordinateModel(0, 0),
            TroopType = TroopTypeModel.Worker
        };

        var command = new ApplyMoveCommand("userId", game.Id, move);

        gameRepository.Setup(r => r.GetById(game.Id, TestContext.Current.CancellationToken))
            .ReturnsAsync(game);

        // when
        var result = await handler.Handle(command, TestContext.Current.CancellationToken);

        // when
        Assert.IsType<Unprivileged>(result.Value);
    }

    [Theory]
    [ClassData(typeof(ValidGames))]
    public async Task GivenPlayerIsNotCurrentPlayer_WhenHandle_ThenReturnsUnpriviligedError(Game game)
    {
        var move = new RecruitMoveModel()
        {
            Coordinate = new HexCoordinateModel(0, 0),
            TroopType = TroopTypeModel.Worker
        };

        var command = new ApplyMoveCommand("userId", game.Id, move);

        gameRepository.Setup(r => r.GetById(game.Id, TestContext.Current.CancellationToken))
            .ReturnsAsync(game);

        var player = game.Players.First();
        player.UserId = command.UserId;

        game.CurrentTurnPosition = game.Players.First(p => p.UserId != command.UserId).TurnPosition;

        // when
        var result = await handler.Handle(command, TestContext.Current.CancellationToken);

        // when
        Assert.IsType<Unprivileged>(result.Value);
    }

    [Theory]
    [ClassData(typeof(PlaceTileGames))]
    public async Task GivenGameInPlaceTilePhase_WhenHandle_ThenReturnsInvalidTurnPhaseError(Game game)
    {
        // given
        var move = new RecruitMoveModel()
        {
            Coordinate = new HexCoordinateModel(0, 0),
            TroopType = TroopTypeModel.Worker
        };

        var command = new ApplyMoveCommand("userId", game.Id, move);

        SetupHappyPath(game, command);

        // when
        var result = await handler.Handle(command, TestContext.Current.CancellationToken);

        // when
        Assert.IsType<InvalidTurnPhase>(result.Value);
    }

    [Theory]
    [ClassData(typeof(ActionPhaseGames))]
    public async Task GivenInvalidMove_WhenHandle_ThenReturnsInvalidMoveError(Game game)
    {
        // given
        var move = new RecruitMoveModel()
        {
            // its not possible to recruit at 1, 1
            Coordinate = new HexCoordinateModel(1, 1),
            TroopType = TroopTypeModel.Worker
        };

        var command = new ApplyMoveCommand("userId", game.Id, move);

        SetupHappyPath(game, command);

        // when
        var result = await handler.Handle(command, TestContext.Current.CancellationToken);

        // when
        Assert.IsType<InvalidMove>(result.Value);
    }

    [Theory]
    [ClassData(typeof(ActionPhaseGames))]
    public async Task GivenValidMove_WhenHandle_ThenReturnsSuccess(Game game)
    {
        // given
        var move = new RecruitMoveModel()
        {
            Coordinate = new HexCoordinateModel(0, 0),
            TroopType = TroopTypeModel.Worker
        };

        var command = new ApplyMoveCommand("userId", game.Id, move);

        SetupHappyPath(game, command);

        // when
        var result = await handler.Handle(command, TestContext.Current.CancellationToken);

        // when
        Assert.IsType<Success>(result.Value);
    }
}