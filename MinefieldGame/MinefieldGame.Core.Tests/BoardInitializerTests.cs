using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.Core.Tests;

public class BoardInitializerTests
{
	[Theory]
	[InlineData(GameDifficulty.EASY, 1, 1)]
	[InlineData(GameDifficulty.EASY, 5, 10)]
	[InlineData(GameDifficulty.MEDIUM, 3, 4)]
	[InlineData(GameDifficulty.MEDIUM, 10, 1)]
	[InlineData(GameDifficulty.HARD, 2, 9)]
	[InlineData(GameDifficulty.HARD, 10, 10)]
	public void Initialize_ShouldCreateBoardWithExpectedMineCount_AndOpenProvidedStartingPosition(
		GameDifficulty difficulty,
		int startColumn,
		int startRow)
	{
		BoardPosition playerStartPosition = new(startColumn, startRow);

		Dictionary<BoardPosition, Field> fields = BoardInitializer.Initialize(difficulty, playerStartPosition);

		Field startingField = fields[playerStartPosition];
		int actualMineCount = fields.Values.Count(field => field.FieldType == FieldType.MINE);
		int expectedMineCount = GetExpectedMineCount(difficulty);

		Assert.Equal(expectedMineCount, actualMineCount);
		Assert.True(fields.ContainsKey(playerStartPosition));
		Assert.Equal(playerStartPosition, startingField.BoardPosition);
		Assert.True(startingField.IsFieldOpened);
	}

	private static int GetExpectedMineCount(GameDifficulty difficulty)
	{
		return difficulty switch
		{
			GameDifficulty.EASY => 1 * GAME_CONSTANTS.BOARD_ROWS,
			GameDifficulty.MEDIUM => 2 * GAME_CONSTANTS.BOARD_ROWS,
			GameDifficulty.HARD => 3 * GAME_CONSTANTS.BOARD_ROWS,
			_ => 1 * GAME_CONSTANTS.BOARD_ROWS
		};
	}
}