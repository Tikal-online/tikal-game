namespace Games.Domain.Entities.Moves;

public interface Move
{
    bool Apply(Game game);
}