namespace MinefieldGame.Core.GameBoard;

public class Board
{
	private Dictionary<BoardPosition, Field> _fields;
	private BoardPosition _currentBoardPosition;

	public BoardPosition CurrentBoardPosition => _currentBoardPosition;
	public Field GetFieldAt(BoardPosition boardPosition) => _fields[boardPosition];
	
	
	private Board(Dictionary<BoardPosition, Field> fields, BoardPosition startBoardPosition)
	{
		_fields = fields;
		_currentBoardPosition = startBoardPosition;
	}

	public static Board Initialize(GameDifficulty difficulty)
	{
		BoardPosition playerStartPosition = GAME_CONSTANTS.PLAYER_START_POSITION;
		Dictionary<BoardPosition, Field> fields = BoardInitializer.Initialize(difficulty, playerStartPosition);
		return new Board(fields, GAME_CONSTANTS.PLAYER_START_POSITION);
	}

	public static Board Initialize(Dictionary<BoardPosition, Field> fields, BoardPosition playerStartPosition)
	{
		return new Board(fields, playerStartPosition);
	}
	
	public BoardMovementOutcome Move(MovementDirection direction)
	{
		BoardPosition newBoardPosition = BoardPositionCalculator.CalculatePosition(_currentBoardPosition, direction);

		if (!BoardPositionValidityChecker.IsPositionValid(newBoardPosition)) 
			return new BoardMovementOutcome(MovementResult.INVALID_MOVEMENT, _currentBoardPosition);

		Field newField = GetFieldAt(newBoardPosition);

		bool isOpenedFieldRevisited = newField.IsFieldOpened;
		bool newNormalFieldIsOpened = newField is { IsFieldClosed: true, IsNormalField: true };
		bool newMineFieldIsOpened = newField is { IsFieldClosed: true, IsMineField: true };

		return true switch
		{
			_ when isOpenedFieldRevisited => RevisitOpenedField(newBoardPosition),
			_ when newMineFieldIsOpened => OpenNewMineField(newField),
			_ when newNormalFieldIsOpened => OpenNewNormalField(newField,newBoardPosition),
			_ => throw new InvalidOperationException("MOVEMENT NOT RECOGNIZED ON BOARD !!!") 
		};
	}

	private BoardMovementOutcome OpenNewNormalField(Field newField, BoardPosition newBoardPosition)
	{
		newField.OpenField();
		_currentBoardPosition = newBoardPosition;
		return new BoardMovementOutcome(MovementResult.NORMAL_FIELD_OPENED, _currentBoardPosition);
	}

	private BoardMovementOutcome OpenNewMineField(Field newField)
	{
		newField.OpenField();
		newField.SetMineInactive();
		return new BoardMovementOutcome(MovementResult.MINE_FIELD_OPENED, _currentBoardPosition);
	}

	private BoardMovementOutcome RevisitOpenedField(BoardPosition newBoardPosition)
	{
		_currentBoardPosition = newBoardPosition;
		return new BoardMovementOutcome(MovementResult.NORMAL_FIELD_REVISITED, _currentBoardPosition);
	}
}