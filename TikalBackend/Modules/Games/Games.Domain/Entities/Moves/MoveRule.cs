namespace Games.Domain.Entities.Moves;

/// <summary>
/// A rule that applies to a move. Return true if the rule is fulfilled.
/// <summary/>
public delegate bool MoveRule<in TMove>(Game game, TMove move)
    where TMove : Move;