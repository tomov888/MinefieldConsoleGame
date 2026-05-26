using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.ConsoleUI.Tests;

public class FieldSymbolResolverTests
{
	[Fact]
	public void Resolve_ShouldReturnPlayerSymbol_WhenFieldIsPlayersCurrentPosition()
	{
		BoardPosition currentPosition = new(2, 2);
		Field field = Field.InitializeNormalField(currentPosition);
		Board board = CreateBoard(currentPosition, field);

		string result = FieldSymbolResolver.Resolve(board, field, revealMines: false);

		Assert.Equal(Colorizer.Colorize(Legend.Player), result);
	}

	[Fact]
	public void Resolve_ShouldReturnOpenedMineSymbol_WhenFieldIsOpenedMineAndNotPlayersCurrentPosition()
	{
		BoardPosition currentPosition = new(1, 1);
		Field field = CreateMineField(new BoardPosition(2, 2), isOpened: true, isActive: true);
		Board board = CreateBoard(currentPosition, field);

		string result = FieldSymbolResolver.Resolve(board, field, revealMines: false);

		Assert.Equal(Colorizer.Colorize(Legend.OpenedMineField), result);
	}

	[Fact]
	public void Resolve_ShouldReturnOpenedNormalFieldSymbol_WhenFieldIsOpenedNormalAndNotPlayersCurrentPosition()
	{
		BoardPosition currentPosition = new(1, 1);
		Field field = Field.InitializeNormalField(new BoardPosition(2, 2));
		field.OpenField();
		Board board = CreateBoard(currentPosition, field);

		string result = FieldSymbolResolver.Resolve(board, field, revealMines: false);

		Assert.Equal(Legend.OpenedNormalField, result);
	}

	[Fact]
	public void Resolve_ShouldReturnClosedMineSymbol_WhenFieldIsHiddenActiveMineAndRevealMinesIsTrue()
	{
		BoardPosition currentPosition = new(1, 1);
		Field field = CreateMineField(new BoardPosition(2, 2), isOpened: false, isActive: true);
		Board board = CreateBoard(currentPosition, field);

		string result = FieldSymbolResolver.Resolve(board, field, revealMines: true);

		Assert.Equal(Colorizer.Colorize(Legend.ClosedMineField), result);
	}

	[Fact]
	public void Resolve_ShouldReturnClosedFieldSymbol_WhenFieldDoesNotMatchAnyOtherCondition()
	{
		BoardPosition currentPosition = new(1, 1);
		Field field = Field.InitializeNormalField(new BoardPosition(2, 2));
		Board board = CreateBoard(currentPosition, field);

		string result = FieldSymbolResolver.Resolve(board, field, revealMines: false);

		Assert.Equal(Legend.ClosedField, result);
	}

	private static Board CreateBoard(BoardPosition currentPosition, params Field[] fields)
	{
		Dictionary<BoardPosition, Field> boardFields = fields.ToDictionary(field => field.BoardPosition, field => field);

		if (!boardFields.ContainsKey(currentPosition))
		{
			boardFields[currentPosition] = Field.InitializeNormalField(currentPosition);
		}

		return Board.Initialize(boardFields, currentPosition);
	}

	private static Field CreateMineField(BoardPosition boardPosition, bool isOpened, bool isActive)
	{
		Field field = Field.InitializeNormalField(boardPosition);
		field.FieldType = FieldType.MINE;
		field.MineStatus = isActive ? MineStatus.ACTIVE : MineStatus.INACTIVE;

		if (isOpened)
		{
			field.OpenField();
		}

		return field;
	}
}


