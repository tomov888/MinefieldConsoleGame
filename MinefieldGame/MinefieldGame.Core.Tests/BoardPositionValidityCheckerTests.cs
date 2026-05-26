using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.Core.Tests;

public class BoardPositionValidityCheckerTests
{
	[Theory]
	[InlineData(1, 1)]
	[InlineData(5, 5)]
	[InlineData(10, 10)]
	public void IsPositionValid_ShouldReturnTrue_ForValidBoardPosition(int column, int row)
	{
		BoardPosition boardPosition = new(column, row);

		bool isValid = BoardPositionValidityChecker.IsPositionValid(boardPosition);

		Assert.True(isValid);
	}

	[Theory]
	[InlineData(0, 1)]
	[InlineData(1, 0)]
	[InlineData(11, 1)]
	[InlineData(1, 11)]
	[InlineData(0, 0)]
	[InlineData(11, 11)]
	public void IsPositionValid_ShouldReturnFalse_ForInvalidBoardPosition(int column, int row)
	{
		BoardPosition boardPosition = new(column, row);

		bool isValid = BoardPositionValidityChecker.IsPositionValid(boardPosition);

		Assert.False(isValid);
	}
}

