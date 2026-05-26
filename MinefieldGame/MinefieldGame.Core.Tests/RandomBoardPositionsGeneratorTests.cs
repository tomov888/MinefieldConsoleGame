using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.Core.Tests;

public class RandomBoardPositionsGeneratorTests
{
	[Theory]
	[InlineData(1)]
	[InlineData(10)]
	[InlineData(25)]
	[InlineData(80)]
	public void GenerateRandomBoardPositions_ShouldGenerateExpectedCount_WithValidAndUniqueCoordinates(int numberOfRandomPositionsToGenerate)
	{
		List<BoardPosition> generatedPositions = RandomBoardPositionsGenerator.GenerateRandomBoardPositions(numberOfRandomPositionsToGenerate);

		int uniquePositionsCount = generatedPositions
			.Select(position => new { position.Row, position.Column })
			.Distinct()
			.Count();

		Assert.Equal(numberOfRandomPositionsToGenerate, generatedPositions.Count);

		foreach (BoardPosition position in generatedPositions)
		{
			Assert.InRange(position.Row, 1, 9);
			Assert.InRange(position.Column, 1, 9);
		}

		Assert.Equal(numberOfRandomPositionsToGenerate, uniquePositionsCount);
	}
}