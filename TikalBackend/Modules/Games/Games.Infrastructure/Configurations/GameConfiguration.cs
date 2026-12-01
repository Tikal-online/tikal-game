using Games.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Configurations;

internal sealed class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.LobbyId)
            .IsRequired();

        builder.Property(x => x.DrawnTiles)
            .IsRequired()
            .HasConversion<long>();

        builder.Property(x => x.PendingTile);

        builder.Property(x => x.TurnPhase)
            .IsRequired();

        builder.Property(x => x.CurrentTurnPosition)
            .IsRequired();

        builder.Property(x => x.RemainingActionPoints)
            .IsRequired();

        builder.HasMany(x => x.Tiles)
            .WithOne(x => x.Game)
            .HasForeignKey(x => x.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Players)
            .WithOne(x => x.Game)
            .HasForeignKey(x => x.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.LobbyId)
            .IsUnique();

        builder.Property(x => x.Version)
            .IsRowVersion();
    }
}