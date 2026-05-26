using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.Core.Tests;

public class BoardPositionCalculatorTests
{
	[Theory]
	[InlineData(5, 5, MovementDirection.UP, 5, 4)]
	[InlineData(5, 5, MovementDirection.RIGHT, 6, 5)]
	[InlineData(5, 5, MovementDirection.DOWN, 5, 6)]
	[InlineData(5, 5, MovementDirection.LEFT, 4, 5)]
	public void CalculatePosition_ShouldReturnExpectedBoardPosition_ForMovementDirection(
		int currentColumn,
		int currentRow,
		MovementDirection direction,
		int expectedColumn,
		int expectedRow)
	{
		BoardPosition currentBoardPosition = new(currentColumn, currentRow);

		BoardPosition calculatedPosition = BoardPositionCalculator.CalculatePosition(currentBoardPosition, direction);

		Assert.Equal(expectedColumn, calculatedPosition.Column);
		Assert.Equal(expectedRow, calculatedPosition.Row);
		Assert.NotSame(currentBoardPosition, calculatedPosition);
		Assert.Equal(currentColumn, currentBoardPosition.Column);
		Assert.Equal(currentRow, currentBoardPosition.Row);
	}

	[Fact]
	public void CalculatePosition_ShouldThrowArgumentOutOfRangeException_ForInvalidDirection()
	{
		BoardPosition currentBoardPosition = new(5, 5);
		MovementDirection invalidDirection = (MovementDirection)999;

		ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
			BoardPositionCalculator.CalculatePosition(currentBoardPosition, invalidDirection));

		Assert.Equal("direction", exception.ParamName);
	}
}

