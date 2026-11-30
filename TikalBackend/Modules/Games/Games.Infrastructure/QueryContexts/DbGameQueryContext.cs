using Games.Application.DataAccess;
using Games.Domain.Entities;
using Games.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.QueryContexts;

public sealed class DbGameQueryContext : GameQueryContext
{
    private readonly GamesDbContext gamesDbContext;

    public DbGameQueryContext(GamesDbContext gamesDbContext)
    {
        this.gamesDbContext = gamesDbContext;
    }

    public Task<Game?> GetByUserId(string userId, CancellationToken cancellationToken)
    {
        return gamesDbContext.Games.AsNoTrackingWithIdentityResolution()
            .Include(game => game.Players)
            .Include(game => game.Tiles)
            .ThenInclude(tile => tile.TroopAssignments)
            .AsSplitQuery()
            .SingleOrDefaultAsync(g => g.Players.Any(p => p.UserId == userId), cancellationToken);
    }

    public Task<long?> GetIdByUserId(string userId, CancellationToken cancellationToken)
    {
        return gamesDbContext.Games.AsNoTracking()
            .Where(game => game.Players.Any(p => p.UserId == userId))
            .Select(game => (long?)game.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }
}