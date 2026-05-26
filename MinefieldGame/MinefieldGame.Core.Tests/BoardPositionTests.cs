using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.Core.Tests;

public class BoardPositionTests
{
	[Fact]
	public void Constructor_ShouldSetColumnAndRow()
	{
		BoardPosition boardPosition = new(3, 7);

		Assert.Equal(3, boardPosition.Column);
		Assert.Equal(7, boardPosition.Row);
	}

	[Theory]
	[InlineData(1, 1, "A1")]
	[InlineData(2, 5, "B5")]
	[InlineData(5, 10, "E10")]
	[InlineData(10, 9, "J9")]
	public void ScreenName_ShouldReturnExpectedDisplayName(int column, int row, string expectedScreenName)
	{
		BoardPosition boardPosition = new(column, row);

		Assert.Equal(expectedScreenName, boardPosition.ScreenName);
	}
}

