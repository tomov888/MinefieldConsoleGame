using MinefieldGame.Core;
using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.ConsoleUI.Tests;

public class GameStatusMessageResolverTests
{
	[Fact]
	public void Resolve_ShouldReturnInvalidMovementMessage_WhenTurnResultIsInvalidMovement()
	{
		Game game = CreateGame(new BoardPosition(1, 1));

		string result = GameStatusMessageResolver.Resolve(TurnResult.INVALID_MOVEMENT_TURN_FINISHED, game);
		Assert.Equal("That move would leave the board.", result);
	}

	[Fact]
	public void Resolve_ShouldReturnFieldOpenedMessage_WithCurrentBoardPosition()
	{
		Game game = CreateGame(new BoardPosition(2, 2),
		Field.InitializeNormalField(new BoardPosition(2, 3)));

		TurnResult turnResult = game.PlayTurn(MovementDirection.DOWN);
		string result = GameStatusMessageResolver.Resolve(turnResult, game);
		Assert.Equal("Moved to B3.", result);
	}

	[Fact]
	public void Resolve_ShouldReturnFieldRevisitedMessage_WithCurrentBoardPosition()
	{
		Field revisitedField = Field.InitializeNormalField(new BoardPosition(2, 1));
		revisitedField.OpenField();

		Game game = CreateGame(new BoardPosition(2, 2), revisitedField);
		TurnResult turnResult = game.PlayTurn(MovementDirection.UP);
		string result = GameStatusMessageResolver.Resolve(turnResult, game);
		Assert.Equal("Revisited B1.", result);
	}

	[Fact]
	public void Resolve_ShouldReturnMineOpenedMessage_WithRemainingLives()
	{
		Game game = CreateGame(new BoardPosition(2, 2),
		Field.InitializeMineField(new BoardPosition(2, 3)));

		TurnResult turnResult = game.PlayTurn(MovementDirection.DOWN);
		string result = GameStatusMessageResolver.Resolve(turnResult, game);
		Assert.Equal("Mine triggered! Lives remaining: 2.", result);
	}

	[Fact]
	public void Resolve_ShouldReturnGameOverMessage_WhenTurnResultIsGameOver()
	{
		Game game = CreateGame(new BoardPosition(2, 2),
		Field.InitializeMineField(new BoardPosition(2, 1)),
								Field.InitializeMineField(new BoardPosition(3, 2)),
								Field.InitializeMineField(new BoardPosition(2, 3)));

		game.PlayTurn(MovementDirection.UP);
		game.PlayTurn(MovementDirection.RIGHT);
		TurnResult turnResult = game.PlayTurn(MovementDirection.DOWN);

		string result = GameStatusMessageResolver.Resolve(turnResult, game);
		Assert.Equal("Mine triggered! Game over.", result);
	}

	[Fact]
	public void Resolve_ShouldReturnVictoryMessage_WhenTurnResultIsVictory()
	{
		Game game = CreateGame(new BoardPosition(2, 2),
		Field.InitializeNormalField(new BoardPosition(2, 1)));

		TurnResult turnResult = game.PlayTurn(MovementDirection.UP);
		string result = GameStatusMessageResolver.Resolve(turnResult, game);
		Assert.Equal("Victory! You reached the top row.", result);
	}

	private static Game CreateGame(BoardPosition playerStartPosition, params Field[] additionalFields)
	{
		Dictionary<BoardPosition, Field> fields = new()
		{
			[playerStartPosition] = Field.InitializeNormalField(playerStartPosition)
		};

		foreach (Field field in additionalFields)
		{
			fields[field.BoardPosition] = field;
		}

		return Game.Initialize(fields, playerStartPosition);
	}
}

