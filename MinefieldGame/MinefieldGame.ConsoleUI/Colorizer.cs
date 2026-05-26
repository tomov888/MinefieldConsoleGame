namespace MinefieldGame.ConsoleUI;

public static class Colorizer
{
	private const string Reset = "\u001b[0m";
	private const string Green = "\u001b[32m";
	private const string Red = "\u001b[31m";

	public static string Colorize(char symbol)
	{
		return symbol switch
		{
			'P' => $"{Green}{symbol}{Reset}",
			'X' or '*' => $"{Red}{symbol}{Reset}",
			_ => symbol.ToString()
		};
	}	
}