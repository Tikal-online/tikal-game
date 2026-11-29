using Games.Contracts.Models.Moves;

namespace Games.Contracts.Commands;

public sealed record ApplyMoveCommand(string UserId, long GameId, MoveModel Move);