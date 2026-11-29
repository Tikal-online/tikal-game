using Games.Application.DataAccess;
using Games.Application.Mappers;
using Games.Contracts.Commands;
using Games.Contracts.Errors;
using OneOf;
using OneOf.Types;
using Shared.Contracts.Errors;

namespace Games.Application.UseCases.ApplyMove;

public sealed class ApplyMoveCommandHandler
{
    private readonly GameRepository gameRepository;

    public ApplyMoveCommandHandler(GameRepository gameRepository)
    {
        this.gameRepository = gameRepository;
    }

    public async Task<OneOf<Success, GameNotFound, Unprivileged, InvalidTurnPhase, InvalidMove>> Handle(
        ApplyMoveCommand command,
        CancellationToken cancellationToken
    )
    {
        var game = await gameRepository.GetById(command.GameId, cancellationToken);

        if (game is null)
        {
            return new GameNotFound(command.GameId);
        }

        if (game.CurrentPlayer.UserId != command.UserId)
        {
            return new Unprivileged();
        }

        var move = MoveMapper.MoveModelToMove(command.Move);

        var result = game.ApplyMove(move);

        return result.Match<OneOf<Success, GameNotFound, Unprivileged, InvalidTurnPhase, InvalidMove>>(
            success => success,
            invalidTurnPhase => new InvalidTurnPhase(game.Id),
            invlalidMove => new InvalidMove(game.Id)
        );
    }
}