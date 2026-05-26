namespace MinefieldGame.Core.GameBoard;

public static class BoardPositionCalculator
{
	public static BoardPosition CalculatePosition(BoardPosition currentBoardPosition, MovementDirection direction)
	{
		return direction switch
		{
			MovementDirection.UP => MoveUp(currentBoardPosition),
			MovementDirection.RIGHT => MoveRight(currentBoardPosition),
			MovementDirection.DOWN => MoveDown(currentBoardPosition),
			MovementDirection.LEFT => MoveLeft(currentBoardPosition),
			_ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
		};
	}

	private static BoardPosition MoveLeft(BoardPosition currentBoardPosition)
	{
		BoardPosition newBoardPosition = currentBoardPosition with { Column = currentBoardPosition.Column-1 };
		return newBoardPosition;
	}

	private static BoardPosition MoveDown(BoardPosition currentBoardPosition)
	{
		BoardPosition newBoardPosition = currentBoardPosition with { Row = currentBoardPosition.Row+1 };
		return newBoardPosition;
	}

	private static BoardPosition MoveRight(BoardPosition currentBoardPosition)
	{
		BoardPosition newBoardPosition = currentBoardPosition with { Column = currentBoardPosition.Column+1 };
		return newBoardPosition;
	}

	private static BoardPosition MoveUp(BoardPosition currentBoardPosition)
	{
		BoardPosition newBoardPosition = currentBoardPosition with { Row = currentBoardPosition.Row-1 };
		return newBoardPosition;
	}
}