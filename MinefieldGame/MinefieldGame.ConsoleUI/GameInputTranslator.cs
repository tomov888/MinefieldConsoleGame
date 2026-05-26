using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.ConsoleUI;

public static class GameInputTranslator
{
	public static GameInput Parse(ConsoleKeyInfo keyInfo)
	{
		return keyInfo.Key switch
		{
			ConsoleKey.UpArrow => GameInput.UP,
			ConsoleKey.RightArrow => GameInput.RIGHT,
			ConsoleKey.DownArrow => GameInput.DOWN,
			ConsoleKey.LeftArrow => GameInput.LEFT,
			_ => GameInput.INVALID
		};
	}

	public static MovementDirection Translate(GameInput input)
	{
		return input switch
		{
			GameInput.UP => MovementDirection.UP,
			GameInput.RIGHT => MovementDirection.RIGHT,
			GameInput.DOWN => MovementDirection.DOWN,
			GameInput.LEFT => MovementDirection.LEFT,
			_ => throw new ArgumentOutOfRangeException(nameof(input), input, null)
		};
	}
}