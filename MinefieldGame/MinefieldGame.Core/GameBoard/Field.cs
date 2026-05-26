namespace MinefieldGame.Core.GameBoard;

public record Field
{
	public BoardPosition BoardPosition { get; set; } = null!;
	public FieldType FieldType { get; set; }
	public FieldVisibility FieldVisibility { get; set; }
	public MineStatus MineStatus { get; set; }
	
	public bool IsMineField => FieldType == FieldType.MINE;
	public bool IsNormalField => FieldType == FieldType.NORMAL;
	public bool IsMineActive => MineStatus == MineStatus.ACTIVE;
	public bool IsMineInactive => MineStatus == MineStatus.INACTIVE;
	public bool IsActiveMineField => IsMineField && IsMineActive;
	public bool IsInactiveMineField => IsMineField && IsMineInactive;
	public bool IsFieldOpened => FieldVisibility == FieldVisibility.OPENED;
	public bool IsFieldClosed => FieldVisibility == FieldVisibility.CLOSED;

	private Field()
	{
	}
	
	public static Field InitializeNormalField(BoardPosition boardPosition)
	{
		return new Field
		{
			BoardPosition = boardPosition,
			FieldVisibility = FieldVisibility.CLOSED,
			FieldType = FieldType.NORMAL,
			MineStatus = MineStatus.INACTIVE
		};
	}

	public static Field InitializeMineField(BoardPosition boardPosition)
	{
		return new Field
		{
			BoardPosition = boardPosition,
			FieldVisibility = FieldVisibility.CLOSED,
			FieldType = FieldType.MINE,
			MineStatus = MineStatus.ACTIVE
		};
	}
	
	public void OpenField()
	{
		FieldVisibility = FieldVisibility.OPENED;
	}

	public void SetMineInactive()
	{
		MineStatus = MineStatus.INACTIVE;
	}
}