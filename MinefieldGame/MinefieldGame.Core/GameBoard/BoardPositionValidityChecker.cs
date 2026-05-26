namespace MinefieldGame.Core.GameBoard;

public static class BoardPositionValidityChecker
{
	public static  bool IsPositionValid(BoardPosition boardPosition)
	{
		var isHeightValid = boardPosition.Row >= GAME_CONSTANTS.MIN_ROW_VALUE && boardPosition.Row <= GAME_CONSTANTS.BOARD_ROWS;
		var isWidthValid = boardPosition.Column >= GAME_CONSTANTS.MIN_COLUMN_VALUE && boardPosition.Column <= GAME_CONSTANTS.BOARD_COLUMNS;
		return isHeightValid && isWidthValid;
	}	
}