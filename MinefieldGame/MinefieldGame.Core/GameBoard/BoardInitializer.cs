namespace MinefieldGame.Core.GameBoard;

public static class BoardInitializer
{
	public static Dictionary<BoardPosition,Field> Initialize(GameDifficulty difficulty, BoardPosition playerStartPosition)
	{
		Dictionary<BoardPosition, Field> fields = new();
		for (int row = 1; row <= GAME_CONSTANTS.BOARD_ROWS; row++)
		{
			for (int column = 1; column <= GAME_CONSTANTS.BOARD_COLUMNS; column++)
			{
				BoardPosition position = new BoardPosition(column, row);
				Field field = Field.InitializeNormalField(position);
				fields.Add(position, field);
			}
		}

		var startingField = fields[playerStartPosition];
		startingField.OpenField();

		PlantMiner.PlantMines(fields, difficulty);

		return fields;
	}
}