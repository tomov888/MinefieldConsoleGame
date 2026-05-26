using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.Core.Tests;

public class BoardTests
{
	private static Dictionary<BoardPosition, Field> GenerateFields(List<string> minePositions)
	{
		Dictionary<BoardPosition, Field> fields = new();
		for (int row = 1; row <= GAME_CONSTANTS.BOARD_ROWS; row++)
		{
			for (int column = 1; column <= GAME_CONSTANTS.BOARD_COLUMNS; column++)
			{
				BoardPosition position = new BoardPosition(column, row);
				Field field = minePositions.Contains(position.ScreenName)  
					? Field.InitializeMineField(position)
					: Field.InitializeNormalField(position);
				fields.Add(position, field);
			}
		}
		return fields;
	}

	[Theory]
	[InlineData("E10", MovementDirection.UP, MovementResult.NORMAL_FIELD_OPENED, "E9")]
	[InlineData("E10", MovementDirection.RIGHT, MovementResult.NORMAL_FIELD_OPENED, "F10")]
	[InlineData("E10", MovementDirection.LEFT, MovementResult.NORMAL_FIELD_OPENED, "D10")]
	[InlineData("E9", MovementDirection.DOWN, MovementResult.NORMAL_FIELD_OPENED, "E10")]
	public void ShouldOpenNormalField_WhenNextFieldIsNormalField(
		string startingPositionScreenName,
		MovementDirection direction,
		MovementResult expectedResult,
		string expectedNewPositionScreenName )
	{
		List<string> minesPlantedAtPositions = [ "A1", "A2", "A3", "A4", "A5", "A6", "A7", "A8", "A9", "A10" ];
		Dictionary<BoardPosition, Field> fields = GenerateFields(minesPlantedAtPositions);
		BoardPosition playerStartPosition = BoardPositionScreenNameResolver.GetBoardPosition(startingPositionScreenName);
		Board board = Board.Initialize(fields, playerStartPosition);

		BoardMovementOutcome outcome = board.Move(direction);
		Assert.Equal(outcome.MovementResult, expectedResult);
		Assert.Equal(outcome.NewPosition, BoardPositionScreenNameResolver.GetBoardPosition(expectedNewPositionScreenName));
	}
	
	[Theory]
	[InlineData("E10", MovementDirection.DOWN, MovementResult.INVALID_MOVEMENT, "E10")]
	[InlineData("E1", MovementDirection.UP, MovementResult.INVALID_MOVEMENT, "E1")]
	[InlineData("A5", MovementDirection.LEFT, MovementResult.INVALID_MOVEMENT, "A5")]
	[InlineData("J5", MovementDirection.RIGHT, MovementResult.INVALID_MOVEMENT, "J5")]
	public void ShouldNotMove_WhenMovementWouldCausePlayerToGoOutOfBounds(
		string startingPositionScreenName,
		MovementDirection direction,
		MovementResult expectedResult,
		string expectedNewPositionScreenName )
	{
		List<string> minesPlantedAtPositions = [];
		Dictionary<BoardPosition, Field> fields = GenerateFields(minesPlantedAtPositions);
		BoardPosition playerStartPosition = BoardPositionScreenNameResolver.GetBoardPosition(startingPositionScreenName);
		Board board = Board.Initialize(fields, playerStartPosition);

		BoardMovementOutcome outcome = board.Move(direction);
		Assert.Equal(outcome.MovementResult, expectedResult);
		Assert.Equal(outcome.NewPosition, BoardPositionScreenNameResolver.GetBoardPosition(expectedNewPositionScreenName));
	}
	
	[Theory]
	[InlineData("E10","E9", MovementDirection.UP, MovementResult.MINE_FIELD_OPENED, "E10")]
	[InlineData("E10","F10", MovementDirection.RIGHT, MovementResult.MINE_FIELD_OPENED, "E10")]
	[InlineData("E10","D10", MovementDirection.LEFT, MovementResult.MINE_FIELD_OPENED, "E10")]
	[InlineData("E9","E10", MovementDirection.DOWN, MovementResult.MINE_FIELD_OPENED, "E9")]
	public void ShouldOpenMineField_WhenNextFieldIsMineField(
		string startingPositionScreenName,
		string mineFieldPositionScreenName,
		MovementDirection direction,
		MovementResult expectedResult,
		string expectedNewPositionScreenName )
	{
		List<string> minesPlantedAtPositions = [mineFieldPositionScreenName];
		Dictionary<BoardPosition, Field> fields = GenerateFields(minesPlantedAtPositions);
		BoardPosition playerStartPosition = BoardPositionScreenNameResolver.GetBoardPosition(startingPositionScreenName);
		Board board = Board.Initialize(fields, playerStartPosition);

		BoardMovementOutcome outcome = board.Move(direction);
		Assert.Equal(outcome.MovementResult, expectedResult);
		Assert.Equal(outcome.NewPosition, BoardPositionScreenNameResolver.GetBoardPosition(expectedNewPositionScreenName));
	}	

	[Theory]
	[InlineData("E10","E9", MovementDirection.UP, MovementResult.MINE_FIELD_OPENED, MovementResult.NORMAL_FIELD_REVISITED)]
	[InlineData("E10","F10", MovementDirection.RIGHT, MovementResult.MINE_FIELD_OPENED, MovementResult.NORMAL_FIELD_REVISITED)]
	[InlineData("E10","D10", MovementDirection.LEFT, MovementResult.MINE_FIELD_OPENED, MovementResult.NORMAL_FIELD_REVISITED)]
	[InlineData("E9","E10", MovementDirection.DOWN, MovementResult.MINE_FIELD_OPENED, MovementResult.NORMAL_FIELD_REVISITED)]
	public void ShouldNotActivateMineField_WhenNextFieldIsMineFieldThatIsAlreadyOpened(
		string startingPositionScreenName,
		string mineFieldPositionScreenName,
		MovementDirection direction,
		MovementResult expectedResult1,
		MovementResult expectedResult2)
	{
		List<string> minesPlantedAtPositions = [mineFieldPositionScreenName];
		Dictionary<BoardPosition, Field> fields = GenerateFields(minesPlantedAtPositions);
		BoardPosition playerStartPosition = BoardPositionScreenNameResolver.GetBoardPosition(startingPositionScreenName);
		Board board = Board.Initialize(fields, playerStartPosition);

		BoardMovementOutcome outcome1 = board.Move(direction);
		Assert.Equal(outcome1.MovementResult, expectedResult1);
		Assert.Equal(outcome1.NewPosition, BoardPositionScreenNameResolver.GetBoardPosition(startingPositionScreenName));
		
		BoardMovementOutcome outcome2 = board.Move(direction);
		Assert.Equal(outcome2.MovementResult, expectedResult2);
		Assert.Equal(outcome2.NewPosition, BoardPositionScreenNameResolver.GetBoardPosition(mineFieldPositionScreenName));
	}
}