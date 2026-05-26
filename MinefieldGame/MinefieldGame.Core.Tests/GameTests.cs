using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.Core.Tests;

public class GameTests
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

	public static List<TurnResult> PlayTurns(Game game, List<MovementDirection> moves)
	{
		List<TurnResult> playedTurns = [];
		foreach (MovementDirection direction in moves)
		{
			TurnResult playedTurnResult = game.PlayTurn(direction);
			playedTurns.Add(playedTurnResult);
		}
		return playedTurns;
	}

	[Fact]
	public void ShouldWin_WhenMovedToLastRowWithoutSteppingOnMine()
	{
		List<string> minesPlantedAtPositions = [ "A1", "A2", "A3", "A4", "A5", "A6", "A7", "A8", "A9", "A10" ];
		string playerStartPositionScreenName = "E10";
		
		Dictionary<BoardPosition, Field> fields = GenerateFields(minesPlantedAtPositions);
		BoardPosition playerStartPosition = BoardPositionScreenNameResolver.GetBoardPosition(playerStartPositionScreenName);

		Game game = Game.Initialize(fields, playerStartPosition);

		List<TurnResult> playedTurns = PlayTurns(game, Enumerable.Range(1, 9).Select(x => MovementDirection.UP).ToList());
		
		
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED, playedTurns[0]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED, playedTurns[1]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED, playedTurns[2]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED, playedTurns[3]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED, playedTurns[4]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED, playedTurns[5]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED, playedTurns[6]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED, playedTurns[7]);
		Assert.Equal(TurnResult.VICTORY, playedTurns[8]);
		Assert.Equal(3, game.LivesRemaining);
		Assert.Equal(9, game.MoveCounter);
	}
	
	[Fact]
	public void ShouldWin_WhenMovedToLastRowWithActivatingOneMineField()
	{
		List<string> minesPlantedAtPositions = [ "E5","A1", "A2", "A3", "A4", "A5", "A6", "A7", "A8", "A9", "A10" ];
		string playerStartPositionScreenName = "E10";
		
		Dictionary<BoardPosition, Field> fields = GenerateFields(minesPlantedAtPositions);
		BoardPosition playerStartPosition = BoardPositionScreenNameResolver.GetBoardPosition(playerStartPositionScreenName);

		Game game = Game.Initialize(fields, playerStartPosition);

		List<TurnResult> playedTurns = PlayTurns(game, Enumerable.Range(1, 10).Select(x => MovementDirection.UP).ToList());
		
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED, playedTurns[0]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED, playedTurns[1]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED, playedTurns[2]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED, playedTurns[3]);
		Assert.Equal(TurnResult.MINE_OPENED_TURN_FINISHED, playedTurns[4]);
		Assert.Equal(TurnResult.FIELD_REVISITED_TURN_FINISHED, playedTurns[5]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED, playedTurns[6]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED, playedTurns[7]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED, playedTurns[8]);
		Assert.Equal(TurnResult.VICTORY, playedTurns[9]);
		Assert.Equal(2, game.LivesRemaining);
		Assert.Equal(10, game.MoveCounter);
	}
	
	[Fact]
	public void ShouldWin_WhenMovedToLastRowWithActivatingTwoMineFields()
	{
		List<string> minesPlantedAtPositions = [ "E6","F5","A1", "A2", "A3", "A4", "A5", "A6", "A7", "A8", "A9", "A10" ];
		string playerStartPositionScreenName = "E10";
		
		Dictionary<BoardPosition, Field> fields = GenerateFields(minesPlantedAtPositions);
		BoardPosition playerStartPosition = BoardPositionScreenNameResolver.GetBoardPosition(playerStartPositionScreenName);

		Game game = Game.Initialize(fields, playerStartPosition);
		List<MovementDirection> moves = 
		[
			MovementDirection.UP,
			MovementDirection.UP,
			MovementDirection.UP,
			MovementDirection.UP,
			MovementDirection.RIGHT,
			MovementDirection.UP,
			MovementDirection.UP,
			MovementDirection.RIGHT,
			MovementDirection.UP,
			MovementDirection.UP,
			MovementDirection.UP,
			MovementDirection.UP,
			MovementDirection.UP,
		];
		
		List<TurnResult> playedTurns = PlayTurns(game, moves);
	
	    Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED,playedTurns[0]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED,playedTurns[1]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED,playedTurns[2]);
		Assert.Equal(TurnResult.MINE_OPENED_TURN_FINISHED,playedTurns[3]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED,playedTurns[4]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED,playedTurns[5]);
		Assert.Equal(TurnResult.MINE_OPENED_TURN_FINISHED,playedTurns[6]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED,playedTurns[7]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED,playedTurns[8]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED,playedTurns[9]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED,playedTurns[10]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED,playedTurns[11]);
		Assert.Equal(TurnResult.VICTORY,playedTurns[12]);
		Assert.Equal(1, game.LivesRemaining);
		Assert.Equal(13, game.MoveCounter);
	}	
	
	[Fact]
	public void ShouldLoose_WhenEncounteredThreeMineFields()
	{
		List<string> minesPlantedAtPositions = [ "E6","F5","G4","A1", "A2", "A3", "A4", "A5", "A6", "A7", "A8", "A9", "A10" ];
		string playerStartPositionScreenName = "E10";
		
		Dictionary<BoardPosition, Field> fields = GenerateFields(minesPlantedAtPositions);
		BoardPosition playerStartPosition = BoardPositionScreenNameResolver.GetBoardPosition(playerStartPositionScreenName);

		Game game = Game.Initialize(fields, playerStartPosition);
		List<MovementDirection> moves = 
		[
			MovementDirection.UP,
			MovementDirection.UP,
			MovementDirection.UP,
			MovementDirection.UP,
			MovementDirection.RIGHT,
			MovementDirection.UP,
			MovementDirection.UP,
			MovementDirection.RIGHT,
			MovementDirection.UP,
			MovementDirection.UP,
		];
		
		List<TurnResult> playedTurns = PlayTurns(game, moves);
	
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED,playedTurns[0]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED,playedTurns[1]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED,playedTurns[2]);
		Assert.Equal(TurnResult.MINE_OPENED_TURN_FINISHED,playedTurns[3]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED,playedTurns[4]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED,playedTurns[5]);
		Assert.Equal(TurnResult.MINE_OPENED_TURN_FINISHED,playedTurns[6]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED,playedTurns[7]);
		Assert.Equal(TurnResult.FIELD_OPENED_TURN_FINISHED,playedTurns[8]);
		Assert.Equal(TurnResult.GAME_OVER,playedTurns[9]);
		Assert.Equal(0, game.LivesRemaining);
		Assert.Equal(10, game.MoveCounter);
	}		
}