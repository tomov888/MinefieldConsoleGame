namespace MinefieldGame.Core.GameBoard;

public enum MovementResult
{
	NORMAL_FIELD_OPENED = 0,
	MINE_FIELD_OPENED = 1,
	NORMAL_FIELD_REVISITED = 2,
	INVALID_MOVEMENT = 3
}