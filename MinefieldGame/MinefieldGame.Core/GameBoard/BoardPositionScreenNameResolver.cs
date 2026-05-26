namespace MinefieldGame.Core.GameBoard;

public static class BoardPositionScreenNameResolver
{
	public static string GetColumnName(int column)
	{
		return column switch
		{
			1 => "A",
			2 => "B",
			3 => "C",
			4 => "D",
			5 => "E",
			6 => "F",
			7 => "G",
			8 => "H",
			9 => "I",
			10 => "J",
			_ => String.Empty
		};
	}

	public static int GetColumnId(string columnName)
	{
		return columnName switch
		{
			"A" => 1,
			"B" => 2,
			"C" => 3,
			"D" => 4,
			"E" => 5,
			"F" => 6,
			"G" => 7,
			"H" => 8,
			"I" => 9,
			"J" => 10,
			_ => 0
		};
	}

	public static BoardPosition GetBoardPosition(string positionScreenName)
	{
		if (positionScreenName.Length == 2)
		{
			int column = GetColumnId(positionScreenName[0].ToString());
			int row = int.Parse(positionScreenName[1].ToString());
			return new BoardPosition(column, row);
		}
		if (positionScreenName.Length == 3)
		{
			int column = GetColumnId(positionScreenName[0].ToString());
			int row = 10;
			return new BoardPosition(column, row);
		}
		throw new InvalidOperationException("Invalid position screen name");
	}
	
	public static string GetBoardPositionScreenName(BoardPosition boardPosition) => $"{GetColumnName(boardPosition.Column)}{boardPosition.Row}";
}