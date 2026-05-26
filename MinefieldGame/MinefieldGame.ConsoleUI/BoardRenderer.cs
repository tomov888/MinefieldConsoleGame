using System.Text;
using MinefieldGame.Core;
using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.ConsoleUI;

public static class BoardRenderer
{

	public static string Render(Game game, bool revealMines = false)
	{
		StringBuilder builder = new();
		builder.AppendLine($"Lives: {game.LivesRemaining}   Moves: {game.MoveCounter}");
		builder.AppendLine();
		builder.Append("    ");

		for (int column = 1; column <= GAME_CONSTANTS.BOARD_COLUMNS; column++)
		{
			builder
				.Append(BoardPositionScreenNameResolver.GetColumnName(column).PadLeft(2))
				.Append(' ');
		}

		builder.AppendLine();
		builder.Append("   +");
		builder.Append(new string('-', GAME_CONSTANTS.BOARD_COLUMNS * 3));
		builder.AppendLine("+");

		for (int row = 1; row <= GAME_CONSTANTS.BOARD_ROWS; row++)
		{
			builder
				.Append(row.ToString() .PadLeft(2))
				.Append(" |");

			for (int column = 1; column <= GAME_CONSTANTS.BOARD_COLUMNS; column++)
			{
				BoardPosition boardPosition = new(column, row);
				Field field = game.Board.GetFieldAt(boardPosition);
				builder
					.Append(' ')
					.Append(FieldSymbolResolver.Resolve(game.Board, field, revealMines))
					.Append(' ');
			}

			builder.AppendLine("|");
		}

		builder.Append("   +");
		builder.Append(new string('-', GAME_CONSTANTS.BOARD_COLUMNS * 3));
		builder.AppendLine("+");
		builder.AppendLine(LegendLine());

		return builder.ToString();
	}

	private static string LegendLine()
	{
		return $"Legend: {Colorizer.Colorize(Legend.Player)} = player, {Legend.ClosedField} = closed,  {Legend.OpenedNormalField} = opened, {Colorizer.Colorize(Legend.OpenedMineField)} = triggered mine, {Colorizer.Colorize(Legend.ClosedMineField)} = hidden mine"; 
	}
}