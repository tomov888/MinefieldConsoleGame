namespace MinefieldGame.Core.GameBoard;

public static class PlantMiner
{
	public static void PlantMines(Dictionary<BoardPosition, Field> fields, GameDifficulty difficulty)
	{
		int minesOnBoard = difficulty switch
		{
			GameDifficulty.EASY => 1 * GAME_CONSTANTS.BOARD_ROWS,
			GameDifficulty.MEDIUM => 2 * GAME_CONSTANTS.BOARD_ROWS,
			GameDifficulty.HARD => 3 * GAME_CONSTANTS.BOARD_ROWS,
			_ => 1 * GAME_CONSTANTS.BOARD_ROWS
		};

		var positionsToPlantMines = RandomBoardPositionsGenerator.GenerateRandomBoardPositions(minesOnBoard);
		foreach (var position in positionsToPlantMines)
		{
			var field = fields[position];
			field.FieldType = FieldType.MINE;
			field.MineStatus = MineStatus.ACTIVE;
		}		
	}
}