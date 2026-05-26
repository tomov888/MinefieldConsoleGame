namespace MinefieldGame.Core.GameBoard;

public static class RandomBoardPositionsGenerator
{
	public static List<BoardPosition> GenerateRandomBoardPositions(int numberOfRandomPositionsToGenerate)
	{
		HashSet<int> result = new();

		while (result.Count < numberOfRandomPositionsToGenerate)
		{
			int next = Random.Shared.Next(11, 99);
			if (next % 10 != 0) result.Add(next);
		}

		List<BoardPosition> generateRandomBoardPositions = result
			.Select(x =>
			{
				string coordinatesAsString = x.ToString();
				int row = int.Parse(coordinatesAsString[0].ToString());
				int column = int.Parse(coordinatesAsString[1].ToString());
				return new BoardPosition(row, column); 
			})
			.ToList();
		
		return generateRandomBoardPositions;
	}
}