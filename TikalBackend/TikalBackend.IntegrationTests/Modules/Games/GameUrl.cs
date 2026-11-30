namespace TikalBackend.IntegrationTests.Modules.Games;

internal static class GameUrl
{
    private const string gameUrl = "Games";

    public const string GetActiveGame = $"{gameUrl}/me";

    public const string ActiveGameHub = $"hub/activeGame";

    public static string LeaveGame(long id)
    {
        return $"Games/{id}/Players/me";
    }

    public static string GetNextTile(long id)
    {
        return $"Games/{id}/Tiles/next";
    }

    public static string PlaceTile(long id)
    {
        return $"Games/{id}/Tiles";
    }

    public static string ApplyMove(long id)
    {
        return $"Games/{id}/Move";
    }

    public static string EndTurn(long id)
    {
        return $"Games/{id}/Turn/End";
    }
}