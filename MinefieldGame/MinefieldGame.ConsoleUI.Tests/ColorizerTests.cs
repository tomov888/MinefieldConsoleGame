namespace MinefieldGame.ConsoleUI.Tests;

public class ColorizerTests
{
	private const string Reset = "\u001b[0m";
	private const string Green = "\u001b[32m";
	private const string Red = "\u001b[31m";

	[Fact]
	public void Colorize_ShouldReturnGreenWrappedPlayerSymbol_ForPlayer()
	{
		string result = Colorizer.Colorize('P');

		Assert.Equal($"{Green}P{Reset}", result);
	}

	[Theory]
	[InlineData('X')]
	[InlineData('*')]
	public void Colorize_ShouldReturnRedWrappedSymbol_ForMineSymbols(char symbol)
	{
		string result = Colorizer.Colorize(symbol);

		Assert.Equal($"{Red}{symbol}{Reset}", result);
	}

	[Theory]
	[InlineData('.')]
	[InlineData('O')]
	[InlineData(' ')]
	public void Colorize_ShouldReturnOriginalSymbol_ForUnmappedSymbols(char symbol)
	{
		string result = Colorizer.Colorize(symbol);

		Assert.Equal(symbol.ToString(), result);
	}
}
