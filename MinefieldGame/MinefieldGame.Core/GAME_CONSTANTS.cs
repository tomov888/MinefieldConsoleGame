using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.Core;

public static class GAME_CONSTANTS
{
	public static BoardPosition PLAYER_START_POSITION = new BoardPosition(5, 10);
	public static int BOARD_COLUMNS = 10;
	public static int BOARD_ROWS = 10;
	public static int MIN_COLUMN_VALUE = 1;
	public static int MIN_ROW_VALUE = 1;

	public static int LIVES = 3;
	public static int STARTING_MOVE_COUNT = 0;
}