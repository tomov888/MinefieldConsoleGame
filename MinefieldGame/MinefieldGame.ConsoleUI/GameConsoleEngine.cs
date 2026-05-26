using MinefieldGame.Core;
using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.ConsoleUI;

public static class GameConsoleEngine
{
	public static void RunGame()
	{
		GameDifficulty difficulty = ReadDifficulty();
		
		Game game = Game.Initialize(difficulty);
		
		string uiStatusMessage = $"Use arrow keys to move across the minefield. Difficulty: {difficulty}.";
		while (true)
		{
			GameRender.RenderGame(game, uiStatusMessage);

			ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);
			GameInput gameInput = GameInputTranslator.Parse(keyInfo);

			if (gameInput == GameInput.INVALID)
			{
				uiStatusMessage = "Invalid input. Use only the arrow keys.";
				continue;
			}
	
			MovementDirection movementDirection = GameInputTranslator.Translate(gameInput);
			TurnResult turnResult = game.PlayTurn(movementDirection);

			uiStatusMessage = GameStatusMessageResolver.Resolve(turnResult, game);
	
			if (turnResult == TurnResult.INVALID_MOVEMENT_TURN_FINISHED) continue;
			if (turnResult == TurnResult.FIELD_OPENED_TURN_FINISHED) continue;
			if (turnResult == TurnResult.FIELD_REVISITED_TURN_FINISHED) continue;
			if (turnResult == TurnResult.MINE_OPENED_TURN_FINISHED) continue;

			if (turnResult is TurnResult.VICTORY or TurnResult.GAME_OVER)
			{
				GameRender.RenderGameWhenGameFinished(game, uiStatusMessage);
				break;
			}
		}
		
	}

	private static GameDifficulty ReadDifficulty()
	{
		GameDifficulty[] difficulties = [GameDifficulty.EASY, GameDifficulty.MEDIUM, GameDifficulty.HARD];
		int selectedIndex = 0;

		while (true)
		{
			Console.Clear();
			Console.WriteLine("Choose difficulty before starting:");

			for (int i = 0; i < difficulties.Length; i++)
			{
				string selectionMarker = i == selectedIndex ? ">" : " ";
				Console.WriteLine($"{selectionMarker} {FormatDifficulty(difficulties[i])}");
			}

			ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);

			switch (keyInfo.Key)
			{
				case ConsoleKey.UpArrow:
					selectedIndex = selectedIndex == 0 ? difficulties.Length - 1 : selectedIndex - 1;
					break;
				case ConsoleKey.DownArrow:
					selectedIndex = selectedIndex == difficulties.Length - 1 ? 0 : selectedIndex + 1;
					break;
				case ConsoleKey.Enter:
					return difficulties[selectedIndex];
			}
		}
	}

	private static string FormatDifficulty(GameDifficulty difficulty)
	{
		return difficulty switch
		{
			GameDifficulty.EASY => "Easy",
			GameDifficulty.MEDIUM => "Medium",
			GameDifficulty.HARD => "Hard",
			_ => difficulty.ToString()
		};
	}
}