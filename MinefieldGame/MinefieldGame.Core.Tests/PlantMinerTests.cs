using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.Core.Tests;

public class PlantMinerTests
{
	[Theory]
	[InlineData(GameDifficulty.EASY)]
	[InlineData(GameDifficulty.MEDIUM)]
	[InlineData(GameDifficulty.HARD)]
	public void PlantMines_ShouldPlantExpectedNumberOfMines(GameDifficulty difficulty)
	{
		Dictionary<BoardPosition, Field> fields = CreateBoardFields();
		int expectedMineCount = GetExpectedMineCount(difficulty);

		PlantMiner.PlantMines(fields, difficulty);

		int actualMineCount = fields.Values.Count(field => field.FieldType == FieldType.MINE);
		Assert.Equal(expectedMineCount, actualMineCount);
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

	private static Dictionary<BoardPosition, Field> CreateBoardFields()
	{
		var fields = new Dictionary<BoardPosition, Field>();

		for (int row = 1; row <= GAME_CONSTANTS.BOARD_ROWS; row++)
		{
			for (int column = 1; column <= GAME_CONSTANTS.BOARD_COLUMNS; column++)
			{
				var position = new BoardPosition(column, row);
				fields[position] = Field.InitializeNormalField(position);
			}
		}

		return fields;
	}
}