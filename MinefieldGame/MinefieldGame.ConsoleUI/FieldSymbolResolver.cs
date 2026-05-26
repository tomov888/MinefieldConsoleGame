using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.ConsoleUI;

public static class FieldSymbolResolver
{
	public static string Resolve(Board board, Field field, bool revealMines)
	{
		bool isPlayersCurrentPosition = field.BoardPosition == board.CurrentBoardPosition;

		return true switch
		{
			_ when isPlayersCurrentPosition => Colorizer.Colorize(Legend.Player),
			_ when field is { IsFieldOpened: true, IsMineField: true } => Colorizer.Colorize(Legend.OpenedMineField),
			_ when field is { IsFieldOpened: true, IsNormalField: true } => Legend.OpenedNormalField,
			_ when field.IsActiveMineField && revealMines => Colorizer.Colorize(Legend.ClosedMineField),
			_ => Legend.ClosedField
		};
	}	
}