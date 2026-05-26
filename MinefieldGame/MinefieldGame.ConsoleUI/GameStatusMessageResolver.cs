using MinefieldGame.Core;

namespace MinefieldGame.ConsoleUI;

public static class GameStatusMessageResolver
{
	public static string Resolve(TurnResult turnResult, Game game)
	{
		return turnResult switch
		{
			TurnResult.INVALID_MOVEMENT_TURN_FINISHED => "That move would leave the board.",
			TurnResult.FIELD_OPENED_TURN_FINISHED => $"Moved to {game.Board.CurrentBoardPosition.ScreenName}.",
			TurnResult.FIELD_REVISITED_TURN_FINISHED => $"Revisited {game.Board.CurrentBoardPosition.ScreenName}.",
			TurnResult.MINE_OPENED_TURN_FINISHED => $"Mine triggered! Lives remaining: {game.LivesRemaining}.",
			TurnResult.GAME_OVER => "Mine triggered! Game over.",
			TurnResult.VICTORY => "Victory! You reached the top row.",
			_ => String.Empty
		};
	}
}