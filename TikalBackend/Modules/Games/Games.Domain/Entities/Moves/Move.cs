namespace Games.Domain.Entities.Moves;

public interface Move
{
    bool Validate(Game game);
}