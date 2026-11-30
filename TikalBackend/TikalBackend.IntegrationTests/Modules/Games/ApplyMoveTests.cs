using System.Net;
using System.Net.Http.Json;
using RestApi.Controllers.Games.Dtos;
using RestApi.Controllers.Games.Dtos.Moves;
using RestApi.Controllers.Lobbies.Dtos;
using RestApi.Controllers.Shared.Dtos.Enums;
using TikalBackend.IntegrationTests.Extensions;
using TikalBackend.IntegrationTests.Modules.Games.Dtos;
using TikalBackend.IntegrationTests.Modules.Lobbies.Dtos;

namespace TikalBackend.IntegrationTests.Modules.Games;

// Here we only test the general error cases aroung applying moves.
// Move specific errors / results are tested as part of the domain tests.
public sealed class ApplyMoveTests(AppFactoryFixture fixture) : IntegrationTestFixture(fixture)
{
    [Theory]
    [ClassData(typeof(ValidMoveDtos))]
    public Task GivenUnauthenticatedUser_WhenApplyMove_ThenReturnsUnauthorized(MoveDto moveDto)
    {
        return RunTracked(async () =>
        {
            // when
            var response = await Client.PostAsJsonAsync(GameUrl.ApplyMove(1), moveDto, TestContext.Current.CancellationToken);

            // then
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        });
    }

    [Theory]
    [ClassData(typeof(ValidMoveDtos))]
    public Task GivenUserWithoutAccount_WhenApplyMove_ThenReturnsUnauthorized(MoveDto moveDto)
    {
        return RunTracked(async () =>
        {
            // when
            var response = await Client.PostAsyncWithUser(GameUrl.ApplyMove(1), TestUser.Default, moveDto, TestContext.Current.CancellationToken);

            // then
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        });
    }

    [Theory]
    [ClassData(typeof(ValidMoveDtos))]
    public Task GivenNonExistantGame_WhenApplyMove_ThenReturnsNotFound(MoveDto moveDto)
    {
        return RunTracked(async () =>
        {
            // given
            await CreateUserAccount(TestUser.Default);

            // when
            var response = await Client.PostAsyncWithUser(GameUrl.ApplyMove(1), TestUser.Default, moveDto, TestContext.Current.CancellationToken);

            // then
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        });
    }

    [Theory]
    [ClassData(typeof(ValidCreateLobbyDtos))]
    public async Task GivenPlayerNotInGame_WhenApplyMove_ThenReturnsForbidden(CreateLobbyDto createLobbyDto)
    {
        // given
        var dto = new RecruitMoveDto() { Coordinate = new HexCoordinateDto() { Q = 0, R = 0 }, TroopType = TroopTypeDto.Worker };

        await CreateAndStartLobby([TestUser.Default, TestUser.TestUser1], createLobbyDto);

        await CreateUserAccount(TestUser.TestUser2);

        await RunTracked(async () =>
        {
            // when
            var game = await GetActiveGame(TestUser.Default);

            var response = await Client.PostAsyncWithUser(GameUrl.ApplyMove(game.Id), TestUser.TestUser2, dto, TestContext.Current.CancellationToken);

            // then
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        });
    }

    [Theory]
    [ClassData(typeof(ValidCreateLobbyDtos))]
    public async Task GivenPlayerNotCurrentPlayer_WhenApplyMove_ThenReturnsForbidden(CreateLobbyDto createLobbyDto)
    {
        // given
        var dto = new RecruitMoveDto() { Coordinate = new HexCoordinateDto() { Q = 0, R = 0 }, TroopType = TroopTypeDto.Worker };

        await CreateAndStartLobby([TestUser.Default, TestUser.TestUser1], createLobbyDto);

        await RunTracked(async () =>
        {
            // when
            var game = await GetActiveGame(TestUser.Default);

            var currentPlayer = game.Players.Single(p => p.TurnPosition == game.CurrentTurnPosition);
            List<TestUser> users = [TestUser.Default, TestUser.TestUser1];
            var notCurrentUser = users.First(u => u.UserId != currentPlayer.UserId);

            var response = await Client.PostAsyncWithUser(GameUrl.ApplyMove(game.Id), notCurrentUser, dto, TestContext.Current.CancellationToken);

            // then
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        });
    }

    [Theory]
    [ClassData(typeof(ValidCreateLobbyDtos))]
    public async Task GivenGameInPlaceTilePhase_WhenApplyMove_ThenReturnsConflict(CreateLobbyDto createLobbyDto)
    {
        // given
        var dto = new RecruitMoveDto() { Coordinate = new HexCoordinateDto() { Q = 0, R = 0 }, TroopType = TroopTypeDto.Worker };

        await CreateAndStartLobby([TestUser.Default, TestUser.TestUser1], createLobbyDto);

        await RunTracked(async () =>
        {
            // when
            var game = await GetActiveGame(TestUser.Default);

            var currentPlayer = game.Players.Single(p => p.TurnPosition == game.CurrentTurnPosition);
            List<TestUser> users = [TestUser.Default, TestUser.TestUser1];
            var currentUser = users.First(u => u.UserId == currentPlayer.UserId);

            var response = await Client.PostAsyncWithUser(GameUrl.ApplyMove(game.Id), currentUser, dto, TestContext.Current.CancellationToken);

            // then
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        });
    }

    [Theory]
    [ClassData(typeof(ValidCreateLobbyDtos))]
    public async Task GivenGameInActionPhase_WhenApplyMove_ThenReturnsOk(CreateLobbyDto createLobbyDto)
    {
        // given
        var dto = new RecruitMoveDto() { Coordinate = new HexCoordinateDto() { Q = 0, R = 0 }, TroopType = TroopTypeDto.Worker };

        await CreateAndStartLobby([TestUser.Default, TestUser.TestUser1], createLobbyDto);

        await RunTracked(async () =>
        {
            // when
            var game = await GetActiveGame(TestUser.Default);

            var currentPlayer = game.Players.Single(p => p.TurnPosition == game.CurrentTurnPosition);
            List<TestUser> users = [TestUser.Default, TestUser.TestUser1];
            var currentUser = users.First(u => u.UserId == currentPlayer.UserId);

            // draw and place a tile
            await Client.GetAsyncWithUser(GameUrl.GetNextTile(game.Id), currentUser, TestContext.Current.CancellationToken);
            await Client.PostAsyncWithUser(GameUrl.PlaceTile(game.Id), currentUser, new PlaceTileDto() { Q = 1, R = -2, Rotation = 2 }, TestContext.Current.CancellationToken);

            var response = await Client.PostAsyncWithUser(GameUrl.ApplyMove(game.Id), currentUser, dto, TestContext.Current.CancellationToken);

            // then
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        });
    }
}