using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.Core;

public class Game
{
	public Board Board { get; private set; }
	public int LivesRemaining { get; private set; }
	public int MoveCounter { get; private set; }
	
	public bool IsGameOver => LivesRemaining == 0;
	public bool HasPlayerReachedFinishLine(BoardPosition playerPosition) => playerPosition.Row == 1;
	
	private Game(GameDifficulty difficulty)
	{
		Board = Board.Initialize(difficulty);
		MoveCounter = GAME_CONSTANTS.STARTING_MOVE_COUNT;
		LivesRemaining = GAME_CONSTANTS.LIVES;
	}

	private Game(Dictionary<BoardPosition, Field> fields, BoardPosition playerStartPosition)
	{
		Board = Board.Initialize(fields, playerStartPosition);
		MoveCounter = GAME_CONSTANTS.STARTING_MOVE_COUNT;
		LivesRemaining = GAME_CONSTANTS.LIVES;
	}

	public static Game Initialize(GameDifficulty gameDifficulty) => new Game(gameDifficulty);
	public static Game Initialize(Dictionary<BoardPosition, Field> fields, BoardPosition playerStartPosition) => new Game(fields, playerStartPosition);

	public TurnResult PlayTurn(MovementDirection movementDirection)
	{
		BoardMovementOutcome movementOutcome = Board.Move(movementDirection);

		return movementOutcome.MovementResult switch
		{
			MovementResult.NORMAL_FIELD_REVISITED => FieldRevisited(),
			MovementResult.NORMAL_FIELD_OPENED => FieldOpened(movementOutcome.NewPosition),
			MovementResult.MINE_FIELD_OPENED => MineOpened(),
			MovementResult.INVALID_MOVEMENT => TurnResult.INVALID_MOVEMENT_TURN_FINISHED,
			_ => throw new InvalidOperationException("PLAYER TURN CANNOT BE INTERPRETED !!!")
		};
	}

	private TurnResult FieldRevisited()
	{
		MoveCounter++;
		return TurnResult.FIELD_REVISITED_TURN_FINISHED;
	}

	private TurnResult FieldOpened(BoardPosition newBoardPosition)
	{
		MoveCounter++;
		return HasPlayerReachedFinishLine(newBoardPosition) 
			? TurnResult.VICTORY 
			: TurnResult.FIELD_OPENED_TURN_FINISHED;
	}

	private TurnResult MineOpened()
	{
		LivesRemaining--;
		MoveCounter++;
		
		return IsGameOver 
			? TurnResult.GAME_OVER 
			: TurnResult.MINE_OPENED_TURN_FINISHED;
	}
}