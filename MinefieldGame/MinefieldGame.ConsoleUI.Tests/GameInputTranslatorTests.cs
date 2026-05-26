using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.ConsoleUI.Tests;

public class GameInputTranslatorTests
{
	[Theory]
	[InlineData(ConsoleKey.UpArrow, GameInput.UP)]
	[InlineData(ConsoleKey.RightArrow, GameInput.RIGHT)]
	[InlineData(ConsoleKey.DownArrow, GameInput.DOWN)]
	[InlineData(ConsoleKey.LeftArrow, GameInput.LEFT)]
	public void Parse_ShouldReturnExpectedGameInput_ForArrowKeys(ConsoleKey key, GameInput expectedInput)
	{
		ConsoleKeyInfo keyInfo = new('\0', key, false, false, false);

		GameInput result = GameInputTranslator.Parse(keyInfo);

		Assert.Equal(expectedInput, result);
	}

	[Theory]
	[InlineData(ConsoleKey.Enter)]
	[InlineData(ConsoleKey.Spacebar)]
	[InlineData(ConsoleKey.A)]
	public void Parse_ShouldReturnInvalid_ForUnsupportedKeys(ConsoleKey key)
	{
		ConsoleKeyInfo keyInfo = new('\0', key, false, false, false);

		GameInput result = GameInputTranslator.Parse(keyInfo);

		Assert.Equal(GameInput.INVALID, result);
	}

	[Theory]
	[InlineData(GameInput.UP, MovementDirection.UP)]
	[InlineData(GameInput.RIGHT, MovementDirection.RIGHT)]
	[InlineData(GameInput.DOWN, MovementDirection.DOWN)]
	[InlineData(GameInput.LEFT, MovementDirection.LEFT)]
	public void Translate_ShouldReturnExpectedMovementDirection_ForDirectionalInput(GameInput input, MovementDirection expectedDirection)
	{
		MovementDirection result = GameInputTranslator.Translate(input);

		Assert.Equal(expectedDirection, result);
	}

	[Theory]
	[InlineData(GameInput.INVALID)]
	[InlineData((GameInput)999)]
	public void Translate_ShouldThrowArgumentOutOfRangeException_ForInvalidInput(GameInput input)
	{
		ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
			GameInputTranslator.Translate(input));

		Assert.Equal("input", exception.ParamName);
	}
}

