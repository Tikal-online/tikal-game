import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ActiveGameService } from './active-game-service';
import { TestBed } from '@angular/core/testing';
import { catchError, firstValueFrom, of } from 'rxjs';
import { DEFAULT_TEST_GAME, GAME_TESTCASES } from '../../tests/data/game-test-cases';
import { Game } from '../../models/game';
import { Tile } from '../../models/tile';
import {
  ERROR_RESPONSES,
  HttpResponseData,
  NOT_FOUND,
  CONFLICT,
  FORBIDDEN,
} from '../../../../core/tests/http-responses';
import { HttpErrorResponse } from '@angular/common/http';
import { signal } from '@angular/core';
import { AccountStore } from '../../../../core/stores/account-store/account-store';
import { Account } from '../../../../core/services/account-service/account-service';

describe('ActiveGameService', () => {
  // dependencies
  let http: HttpTestingController;
  const account = signal<Account | null>(null);

  // under test
  let service: ActiveGameService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        ActiveGameService,
        provideHttpClientTesting(),
        { provide: AccountStore, useValue: { account } },
      ],
    });

    http = TestBed.inject(HttpTestingController);

    service = TestBed.inject(ActiveGameService);
  });

  afterEach(() => {
    http.verify();
    account.set(null);
  });

  test('getActiveGame returns game when GET /Api/Games/me returns success', async () => {
    // given
    const promise = firstValueFrom(service.getActiveGame());

    // when & then
    const req = http.expectOne({ method: 'GET', url: '/Api/Games/me' });
    req.flush(DEFAULT_TEST_GAME);

    expect(await promise).toEqual(DEFAULT_TEST_GAME);
  });

  test.for<Game>(GAME_TESTCASES)(
    'getActiveGame marks the authenticated player with isMe in game $id when GET /Api/Games/me returns success',
    async (testGame: Game) => {
      // given
      const me = testGame.players.at(-1)!;
      account.set({ userId: me.userId, name: me.name });

      const promise = firstValueFrom(service.getActiveGame());

      // when & then
      const req = http.expectOne({ method: 'GET', url: '/Api/Games/me' });
      req.flush(testGame);

      const game = await promise;

      expect(game?.players.filter((player) => player.isMe).map((player) => player.userId)).toEqual([
        me.userId,
      ]);
    },
  );

  test('getActiveGame returns null when GET /Api/Games/me returns NotFound', async () => {
    // given
    const promise = firstValueFrom(service.getActiveGame());

    // when & then
    const req = http.expectOne({ method: 'GET', url: '/Api/Games/me' });
    req.flush('', NOT_FOUND);

    expect(await promise).toBeNull();
  });

  test.for<HttpResponseData>(ERROR_RESPONSES.filter((error) => error.status !== 404))(
    'getActiveGame throws error when GET /Api/Games/me returns $status',
    async (error: HttpResponseData) => {
      let capturedError: HttpErrorResponse;

      const promise = firstValueFrom(
        service.getActiveGame().pipe(
          catchError((httpError) => {
            capturedError = httpError;
            return of(httpError);
          }),
        ),
      );

      // when & then
      const req = http.expectOne({ method: 'GET', url: '/Api/Games/me' });
      req.flush('', error);

      await promise;

      expect(capturedError!.status).toEqual(error.status);
    },
  );

  test.for<Tile>(DEFAULT_TEST_GAME.tiles)(
    'getNextTile returns $type tile when GET /Api/Games/{id}/Tiles/next returns success',
    async (tile: Tile) => {
      // given
      const promise = firstValueFrom(service.getNextTile(DEFAULT_TEST_GAME.id));

      // when & then
      const req = http.expectOne({
        method: 'GET',
        url: `/Api/Games/${DEFAULT_TEST_GAME.id}/Tiles/next`,
      });
      req.flush(tile);

      const result = await promise;

      expect(result.isOk() && result.value).toEqual(tile);
    },
  );

  test.for([
    { response: NOT_FOUND, title: 'Game not found', expected: 'GameNotFound' },
    { response: NOT_FOUND, title: 'No tile left', expected: 'NoTilesLeft' },
    { response: CONFLICT, title: 'Invalid turn phase', expected: 'InvalidTurnPhase' },
  ])(
    'getNextTile returns $expected when GET /Api/Games/{id}/Tiles/next returns $response.status $title',
    async ({ response, title, expected }) => {
      // given
      const promise = firstValueFrom(service.getNextTile(DEFAULT_TEST_GAME.id));

      // when & then
      const req = http.expectOne({
        method: 'GET',
        url: `/Api/Games/${DEFAULT_TEST_GAME.id}/Tiles/next`,
      });
      req.flush({ title }, response);

      const result = await promise;

      expect(result.isErr() && result.error.type).toEqual(expected);
    },
  );

  test.for<HttpResponseData>(
    ERROR_RESPONSES.filter((error) => error.status !== 404 && error.status !== 409),
  )(
    'getNextTile throws error when GET /Api/Games/{id}/Tiles/next returns $status',
    async (error: HttpResponseData) => {
      // given
      let capturedError: HttpErrorResponse;

      const promise = firstValueFrom(
        service.getNextTile(DEFAULT_TEST_GAME.id).pipe(
          catchError((httpError) => {
            capturedError = httpError;
            return of(httpError);
          }),
        ),
      );

      // when & then
      const req = http.expectOne({
        method: 'GET',
        url: `/Api/Games/${DEFAULT_TEST_GAME.id}/Tiles/next`,
      });
      req.flush('', error);

      await promise;

      expect(capturedError!.status).toEqual(error.status);
    },
  );

  // ------------------------------------------------------------------------
  // placeTile
  // ------------------------------------------------------------------------

  test('placeTile sends the place and rotation to POST /Api/Games/{id}/Tiles and returns ok', async () => {
    // given
    const promise = service.placeTile(DEFAULT_TEST_GAME.id, { q: 1, r: -2 }, 3);

    // when & then
    const req = http.expectOne({ method: 'POST', url: `/Api/Games/${DEFAULT_TEST_GAME.id}/Tiles` });
    expect(req.request.body).toEqual({ q: 1, r: -2, rotation: 3 });
    req.flush(null);

    expect((await promise).isOk()).toBe(true);
  });

  test.for([
    { response: NOT_FOUND, title: 'Game not found', expected: 'GameNotFound' },
    {
      response: FORBIDDEN,
      title: 'You are not allowed to perform this action',
      expected: 'NotCurrentPlayer',
    },
    { response: CONFLICT, title: 'Tile can not be placed', expected: 'TileCannotBePlaced' },
    { response: CONFLICT, title: 'Invalid turn phase', expected: 'InvalidTurnPhase' },
    { response: CONFLICT, title: 'Tile must be draw first', expected: 'TileMustBeDrawnFirst' },
  ])(
    'placeTile returns $expected when POST /Api/Games/{id}/Tiles returns $response.status $title',
    async ({ response, title, expected }) => {
      // given
      const promise = service.placeTile(DEFAULT_TEST_GAME.id, { q: 1, r: -2 }, 0);

      // when & then
      const req = http.expectOne({
        method: 'POST',
        url: `/Api/Games/${DEFAULT_TEST_GAME.id}/Tiles`,
      });
      req.flush({ title }, response);

      const result = await promise;

      expect(result.isErr() && result.error.type).toEqual(expected);
    },
  );

  test.for<HttpResponseData>(
    ERROR_RESPONSES.filter((error) => ![403, 404, 409].includes(error.status)),
  )(
    'placeTile throws error when POST /Api/Games/{id}/Tiles returns $status',
    async (error: HttpResponseData) => {
      // given
      const promise = service.placeTile(DEFAULT_TEST_GAME.id, { q: 1, r: -2 }, 0);

      // when
      const req = http.expectOne({
        method: 'POST',
        url: `/Api/Games/${DEFAULT_TEST_GAME.id}/Tiles`,
      });
      req.flush('', error);

      // then
      await expect(promise).rejects.toMatchObject({ status: error.status });
    },
  );

  // ------------------------------------------------------------------------
  // endTurn
  // ------------------------------------------------------------------------

  test('endTurn sends POST /Api/Games/{id}/Turn/End without a body and returns ok', async () => {
    // given
    const promise = service.endTurn(DEFAULT_TEST_GAME.id);

    // when & then
    const req = http.expectOne({
      method: 'POST',
      url: `/Api/Games/${DEFAULT_TEST_GAME.id}/Turn/End`,
    });
    expect(req.request.body).toBeNull();
    req.flush(null);

    expect((await promise).isOk()).toBe(true);
  });

  test.for([
    { response: NOT_FOUND, expected: 'GameNotFound' },
    { response: FORBIDDEN, expected: 'NotCurrentPlayer' },
    { response: CONFLICT, expected: 'InvalidTurnPhase' },
  ])(
    'endTurn returns $expected when POST /Api/Games/{id}/Turn/End returns $response.status',
    async ({ response, expected }) => {
      // given
      const promise = service.endTurn(DEFAULT_TEST_GAME.id);

      // when & then
      const req = http.expectOne({
        method: 'POST',
        url: `/Api/Games/${DEFAULT_TEST_GAME.id}/Turn/End`,
      });
      req.flush('', response);

      const result = await promise;

      expect(result.isErr() && result.error.type).toEqual(expected);
    },
  );

  test.for<HttpResponseData>(
    ERROR_RESPONSES.filter((error) => ![403, 404, 409].includes(error.status)),
  )(
    'endTurn throws error when POST /Api/Games/{id}/Turn/End returns $status',
    async (error: HttpResponseData) => {
      // given
      const promise = service.endTurn(DEFAULT_TEST_GAME.id);

      // when
      const req = http.expectOne({
        method: 'POST',
        url: `/Api/Games/${DEFAULT_TEST_GAME.id}/Turn/End`,
      });
      req.flush('', error);

      // then
      await expect(promise).rejects.toMatchObject({ status: error.status });
    },
  );

  // ------------------------------------------------------------------------
  // leaveGame
  // ------------------------------------------------------------------------

  test('leaveGame sends DELETE /Api/Games/{id}/Players/me and returns ok', async () => {
    // given
    const promise = service.leaveGame(DEFAULT_TEST_GAME.id);

    // when & then
    const req = http.expectOne({
      method: 'DELETE',
      url: `/Api/Games/${DEFAULT_TEST_GAME.id}/Players/me`,
    });
    req.flush(null);

    expect((await promise).isOk()).toBe(true);
  });

  test.for([
    { title: 'Game not found', expected: 'GameNotFound' },
    { title: 'Player is not in the given game', expected: 'PlayerNotInGame' },
  ])(
    'leaveGame returns $expected when DELETE /Api/Games/{id}/Players/me returns 404 $title',
    async ({ title, expected }) => {
      // given
      const promise = service.leaveGame(DEFAULT_TEST_GAME.id);

      // when & then
      const req = http.expectOne({
        method: 'DELETE',
        url: `/Api/Games/${DEFAULT_TEST_GAME.id}/Players/me`,
      });
      req.flush({ title }, NOT_FOUND);

      const result = await promise;

      expect(result.isErr() && result.error.type).toEqual(expected);
    },
  );

  test.for<HttpResponseData>(ERROR_RESPONSES.filter((error) => error.status !== 404))(
    'leaveGame throws error when DELETE /Api/Games/{id}/Players/me returns $status',
    async (error: HttpResponseData) => {
      // given
      const promise = service.leaveGame(DEFAULT_TEST_GAME.id);

      // when
      const req = http.expectOne({
        method: 'DELETE',
        url: `/Api/Games/${DEFAULT_TEST_GAME.id}/Players/me`,
      });
      req.flush('', error);

      // then
      await expect(promise).rejects.toMatchObject({ status: error.status });
    },
  );
});
