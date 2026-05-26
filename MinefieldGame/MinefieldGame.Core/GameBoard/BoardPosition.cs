namespace MinefieldGame.Core.GameBoard;

public record BoardPosition
{
	public int Column { get; set; }
	public int Row { get; set; }

	public BoardPosition(int column, int row)
	{
		Column = column; 
		Row = row;
	}
	
	public string ScreenName => BoardPositionScreenNameResolver.GetBoardPositionScreenName(this);
}
