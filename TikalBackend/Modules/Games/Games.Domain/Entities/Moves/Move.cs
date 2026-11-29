namespace Games.Domain.Entities.Moves;

public abstract class Move
{
    public abstract bool Validate(Game game);
}