using MinefieldGame.Core.GameBoard;

namespace MinefieldGame.Core.Tests;

public class FieldTests
{
	[Fact]
	public void InitializeNormalField_ShouldCreateClosedNormalFieldWithInactiveMineStatus()
	{
		BoardPosition boardPosition = new(3, 4);

		Field field = Field.InitializeNormalField(boardPosition);

		Assert.Equal(boardPosition, field.BoardPosition);
		Assert.Equal(FieldType.NORMAL, field.FieldType);
		Assert.Equal(FieldVisibility.CLOSED, field.FieldVisibility);
		Assert.Equal(MineStatus.INACTIVE, field.MineStatus);
		Assert.True(field.IsNormalField);
		Assert.False(field.IsMineField);
		Assert.True(field.IsMineInactive);
		Assert.False(field.IsMineActive);
		Assert.False(field.IsActiveMineField);
		Assert.False(field.IsInactiveMineField);
		Assert.True(field.IsFieldClosed);
		Assert.False(field.IsFieldOpened);
	}

	[Fact]
	public void InitializeMineField_ShouldCreateClosedMineFieldWithActiveMineStatus()
	{
		BoardPosition boardPosition = new(4, 5);

		Field field = Field.InitializeMineField(boardPosition);

		Assert.Equal(boardPosition, field.BoardPosition);
		Assert.Equal(FieldType.MINE, field.FieldType);
		Assert.Equal(FieldVisibility.CLOSED, field.FieldVisibility);
		Assert.Equal(MineStatus.ACTIVE, field.MineStatus);
		Assert.True(field.IsMineField);
		Assert.False(field.IsNormalField);
		Assert.True(field.IsMineActive);
		Assert.False(field.IsMineInactive);
		Assert.True(field.IsActiveMineField);
		Assert.False(field.IsInactiveMineField);
		Assert.True(field.IsFieldClosed);
		Assert.False(field.IsFieldOpened);
	}

	[Fact]
	public void OpenField_ShouldMarkFieldAsOpened()
	{
		Field field = Field.InitializeNormalField(new BoardPosition(1, 1));

		field.OpenField();

		Assert.Equal(FieldVisibility.OPENED, field.FieldVisibility);
		Assert.True(field.IsFieldOpened);
		Assert.False(field.IsFieldClosed);
	}

	[Fact]
	public void SetMineInactive_ShouldMarkMineAsInactive()
	{
		Field field = Field.InitializeNormalField(new BoardPosition(2, 2));
		field.FieldType = FieldType.MINE;
		field.MineStatus = MineStatus.ACTIVE;

		field.SetMineInactive();

		Assert.Equal(MineStatus.INACTIVE, field.MineStatus);
		Assert.True(field.IsMineField);
		Assert.False(field.IsNormalField);
		Assert.False(field.IsMineActive);
		Assert.True(field.IsMineInactive);
		Assert.False(field.IsActiveMineField);
		Assert.True(field.IsInactiveMineField);
	}
}

