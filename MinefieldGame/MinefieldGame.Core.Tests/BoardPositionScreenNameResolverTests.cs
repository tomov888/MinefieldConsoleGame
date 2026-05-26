using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.Core.Tests;

public class BoardPositionScreenNameResolverTests
{
	[Theory]
	[InlineData(1, "A")]
	[InlineData(2, "B")]
	[InlineData(3, "C")]
	[InlineData(4, "D")]
	[InlineData(5, "E")]
	[InlineData(6, "F")]
	[InlineData(7, "G")]
	[InlineData(8, "H")]
	[InlineData(9, "I")]
	[InlineData(10, "J")]
	public void Resolve_ShouldReturnExpectedAlphabetName_ForValidColumn(int column, string expectedName)
	{
		string result = BoardPositionScreenNameResolver.GetColumnName(column);

		Assert.Equal(expectedName, result);
	}

	[Theory]
	[InlineData(0)]
	[InlineData(-1)]
	[InlineData(11)]
	[InlineData(99)]
	public void GetColumnName_ShouldReturnEmptyString_ForInvalidColumn(int column)
	{
		string result = BoardPositionScreenNameResolver.GetColumnName(column);

		Assert.Equal(string.Empty, result);
	}

	[Theory]
	[InlineData("A", 1)]
	[InlineData("B", 2)]
	[InlineData("C", 3)]
	[InlineData("D", 4)]
	[InlineData("E", 5)]
	[InlineData("F", 6)]
	[InlineData("G", 7)]
	[InlineData("H", 8)]
	[InlineData("I", 9)]
	[InlineData("J", 10)]
	public void GetColumnId_ShouldReturnExpectedColumnId_ForValidColumnName(string columnName, int expectedColumnId)
	{
		int result = BoardPositionScreenNameResolver.GetColumnId(columnName);

		Assert.Equal(expectedColumnId, result);
	}

	[Theory]
	[InlineData("")]
	[InlineData("Z")]
	[InlineData("a")]
	[InlineData("AA")]
	public void GetColumnId_ShouldReturnZero_ForInvalidColumnName(string columnName)
	{
		int result = BoardPositionScreenNameResolver.GetColumnId(columnName);

		Assert.Equal(0, result);
	}

	[Theory]
	[InlineData("A1", 1, 1)]
	[InlineData("C7", 3, 7)]
	[InlineData("J9", 10, 9)]
	[InlineData("E10", 5, 10)]
	public void GetBoardPosition_ShouldReturnExpectedBoardPosition(string positionScreenName, int expectedColumn, int expectedRow)
	{
		BoardPosition result = BoardPositionScreenNameResolver.GetBoardPosition(positionScreenName);

		Assert.Equal(expectedColumn, result.Column);
		Assert.Equal(expectedRow, result.Row);
	}

	[Theory]
	[InlineData("")]
	[InlineData("A")]
	[InlineData("A100")]
	public void GetBoardPosition_ShouldThrowInvalidOperationException_ForInvalidScreenNameLength(string positionScreenName)
	{
		InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
			BoardPositionScreenNameResolver.GetBoardPosition(positionScreenName));

		Assert.Equal("Invalid position screen name", exception.Message);
	}

	[Theory]
	[InlineData(1, 1, "A1")]
	[InlineData(4, 8, "D8")]
	[InlineData(10, 9, "J9")]
	public void GetBoardPositionScreenName_ShouldReturnExpectedScreenName(int column, int row, string expectedScreenName)
	{
		BoardPosition boardPosition = new(column, row);

		string result = BoardPositionScreenNameResolver.GetBoardPositionScreenName(boardPosition);

		Assert.Equal(expectedScreenName, result);
	}
}

