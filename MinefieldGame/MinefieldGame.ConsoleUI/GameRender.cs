using MinefieldGame.Core;

namespace MinefieldGame.ConsoleUI;

public static class GameRender
{
	public static void RenderGame(Game game, string statusMessage)
	{
		string board = BoardRenderer.Render(game, false);
		Console.Clear();
		Console.WriteLine(board);
		Console.WriteLine(statusMessage);
		Console.WriteLine("Play move with arrow keys.");		
	}
	
	public static void RenderGameWhenGameFinished(Game game, string statusMessage)
	{
		string board = BoardRenderer.Render(game, true);
		Console.Clear();
		Console.WriteLine(board);
		Console.WriteLine(statusMessage);
	}
}