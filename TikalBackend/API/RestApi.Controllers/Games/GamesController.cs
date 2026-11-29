using Games.Contracts.Commands;
using Games.Contracts.Errors;
using Games.Contracts.Models;
using Games.Contracts.Queries;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OneOf;
using OneOf.Types;
using RestApi.Controllers.Games.Dtos;
using RestApi.Controllers.Games.Dtos.Moves;
using RestApi.Controllers.Games.Mappers;
using Shared.Api;
using Shared.Contracts.Errors;
using Wolverine;

namespace RestApi.Controllers.Games;

[RequireAccount]
public sealed partial class GamesController : ApiController
{
    private readonly AccountContext accountContext;

    private readonly IMessageBus bus;

    public GamesController(IMessageBus bus, AccountContext accountContext)
    {
        this.bus = bus;
        this.accountContext = accountContext;
    }

    [HttpGet("me")]
    [ProducesResponseType<GameDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [EndpointDescription("Gets the game for the currently authenticated user")]
    public async Task<IActionResult> GetGameForUser(CancellationToken cancellationToken)
    {
        var query = new GetGameForPlayerQuery(accountContext.Account.UserId);

        var result = await bus.InvokeAsync<GameModel?>(query, cancellationToken);

        if (result is null)
        {
            var userId = GetCurrentUserId();

            return PlayerNotInAGame(userId);
        }

        var gameDto = GameModelMapper.GameModelToGameDto(result);

        return Ok(gameDto);
    }

    [HttpDelete("{Id:long}/Players/me")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [EndpointDescription("Removes the currently authenticated user from the provided game")]
    public async Task<IActionResult> LeaveGame(long Id, CancellationToken cancellationToken)
    {
        var command = new LeaveGameCommand(accountContext.Account.UserId, Id);

        var result = await bus.InvokeAsync<OneOf<Success, GameNotFound, PlayerNotInGivenGame>>(command, cancellationToken);

        return result.Match<IActionResult>(
            _ => Ok(),
            _ => GameNotFound(Id),
            _ => PlayerNotInGivenGame(Id)
        );
    }

    [HttpGet("{Id:long}/Tiles/next")]
    [ProducesResponseType<TileDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [EndpointDescription("Gets the next tile which can be placed in the game")]
    public async Task<IActionResult> GetNextTile(long Id, CancellationToken cancellationToken)
    {
        var query = new GetNextTileQuery(Id);

        var result = await bus.InvokeAsync<OneOf<TileModel, GameNotFound, InvalidTurnPhase, NoTilesLeft>>(query, cancellationToken);

        return result.Match<IActionResult>(
            // explicitly declare the type to serialize with type descriminator
            tile => new OkObjectResult(GameModelMapper.TileModelToTileDto(tile))
            {
                DeclaredType = typeof(TileDto)
            },
            _ => GameNotFound(Id),
            _ => InvalidTurnPhase(Id),
            _ => NoTileLeft(Id)
        );
    }

    [HttpPost("{Id:long}/Tiles")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [EndpointDescription("Places the drawn tile at the given position with the given rotation")]
    public async Task<IActionResult> PlaceTile(long Id, PlaceTileDto placeTileDto, CancellationToken cancellationToken)
    {
        var command = new PlaceTileCommand(accountContext.Account.UserId, Id, placeTileDto.Q, placeTileDto.R, placeTileDto.Rotation);

        var result = await bus.InvokeAsync<OneOf<Success, GameNotFound, Unprivileged, InvalidTurnPhase, TileMustBeDrawnFirst, TileCannotBePlaced>>(
            command,
            cancellationToken
        );

        return result.Match<IActionResult>(
            success => Ok(),
            gameNotFound => GameNotFound(Id),
            unpriviliged => Unprivileged(),
            invalidTurnPhase => InvalidTurnPhase(Id),
            tileMustBeDrawnFirst => TileMustBeDrawnFirst(Id),
            tileCannotBePlaced => TileCannotBePlaced()
        );
    }

    [HttpPost("{Id:long}/Turn/End")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [EndpointDescription("Ends the current turn")]
    public async Task<IActionResult> EndTurn(long Id, CancellationToken cancellationToken)
    {
        var command = new EndTurnCommand(accountContext.Account.UserId, Id);

        var result = await bus.InvokeAsync<OneOf<Success, GameNotFound, Unprivileged, InvalidTurnPhase>>(
            command,
            cancellationToken
        );

        return result.Match<IActionResult>(
            success => Ok(),
            gameNotFound => GameNotFound(Id),
            unpriviliged => Unprivileged(),
            invalidTurnPhase => InvalidTurnPhase(Id)
        );
    }

    [HttpPost("{Id:long}/Move")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ApplyMove(long Id, MoveDto moveDto, CancellationToken cancellationToken)
    {
        var move = MoveModelMapper.MoveDtoToMoveModel(moveDto);

        var command = new ApplyMoveCommand(accountContext.Account.UserId, Id, move);

        var result = await bus.InvokeAsync<OneOf<Success, GameNotFound, Unprivileged, InvalidTurnPhase, InvalidMove>>(
            command,
            cancellationToken
        );

        return result.Match<IActionResult>(
            success => Ok(),
            gameNotFound => GameNotFound(Id),
            unpriviliged => Unprivileged(),
            invalidTurnPhase => InvalidTurnPhase(Id),
            invalidMove => InvalidMove(Id)
        );
    }
}