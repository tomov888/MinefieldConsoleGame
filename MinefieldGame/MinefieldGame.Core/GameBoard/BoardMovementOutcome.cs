namespace MinefieldGame.Core.GameBoard;

public record BoardMovementOutcome
{
	public MovementResult MovementResult { get; init; }
	public BoardPosition NewPosition { get; init; }

	public BoardMovementOutcome(MovementResult movementResult, BoardPosition newPosition)
	{
		MovementResult = movementResult;
		NewPosition = newPosition;
	}
}