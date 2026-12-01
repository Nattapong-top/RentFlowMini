using RentFlowApp.Application.Rooms;
using RentFlowApp.Domain;
using RentFlowApp.Domain.ValueObjects;

namespace RentFlowApp.Tests.Application.Rooms;

public class UpdateRoomServiceTests
{
    [Fact]
    public void Update_WithZeroRent_UpdatesExistingRoom()
    {
        var repository = new InMemoryRoomEditor();
        var room = new Room(
            RoomId.New(),
            new RoomNumber("101"),
            Money.Create(5000),
            true);
        repository.Add(room);
        var service = new UpdateRoomService(repository);

        var updatedRoom = service.Update(room.Id, "101", 0, isCableTvExempt: true);

        Assert.Equal(0, updatedRoom.MonthlyRent.Amount);
        Assert.Equal("101", updatedRoom.RoomNumber.Value);
        Assert.True(updatedRoom.IsCableTvExempt);
    }

    [Fact]
    public void Update_WithRoomNumber_SavesRoomNumberRentAndCableTvInSingleUpdate()
    {
        var repository = new InMemoryRoomEditor();
        var room = new Room(RoomId.New(), new RoomNumber("101"), Money.Create(3000), false);
        repository.Add(room);

        var updatedRoom = new UpdateRoomService(repository)
            .Update(room.Id, "102", 3500, isCableTvExempt: true);

        var savedRoom = repository.GetById(room.Id)!;
        Assert.Equal("102", savedRoom.RoomNumber.Value);
        Assert.Equal(3500, savedRoom.MonthlyRent.Amount);
        Assert.True(savedRoom.IsCableTvExempt);
        Assert.Equal("102", updatedRoom.RoomNumber.Value);
        Assert.Equal(3500, updatedRoom.MonthlyRent.Amount);
        Assert.True(updatedRoom.IsCableTvExempt);
        Assert.Equal(1, repository.UpdateCallCount);
    }

    [Fact]
    public void Update_WithDuplicateRoomNumber_ThrowsAndDoesNotSave()
    {
        var repository = new InMemoryRoomEditor();
        var room = new Room(RoomId.New(), new RoomNumber("101"), Money.Create(3000), false);
        repository.Add(room);
        repository.Add(new Room(RoomId.New(), new RoomNumber("102"), Money.Create(3000), false));
        var service = new UpdateRoomService(repository);

        var exception = Assert.Throws<InvalidOperationException>(
            () => service.Update(room.Id, "102", 3500, isCableTvExempt: true));

        Assert.Equal("หมายเลขห้อง 102 มีอยู่แล้ว กรุณาระบุหมายเลขอื่น", exception.Message);
        Assert.Equal(0, repository.UpdateCallCount);
        var savedRoom = repository.GetById(room.Id)!;
        Assert.Equal("101", savedRoom.RoomNumber.Value);
        Assert.Equal(3000, savedRoom.MonthlyRent.Amount);
        Assert.False(savedRoom.IsCableTvExempt);
    }

    [Theory]
    [InlineData("101")]
    [InlineData(" 101 ")]
    public void Update_WithSameRoomNumber_SavesRentAndCableTv(string roomNumber)
    {
        var repository = new InMemoryRoomEditor();
        var room = new Room(RoomId.New(), new RoomNumber("101"), Money.Create(3000), false);
        repository.Add(room);
        repository.Add(new Room(RoomId.New(), new RoomNumber("102"), Money.Create(3000), false));

        new UpdateRoomService(repository).Update(room.Id, roomNumber, 3500, isCableTvExempt: true);

        var savedRoom = repository.GetById(room.Id)!;
        Assert.Equal("101", savedRoom.RoomNumber.Value);
        Assert.Equal(3500, savedRoom.MonthlyRent.Amount);
        Assert.True(savedRoom.IsCableTvExempt);
        Assert.Equal(1, repository.UpdateCallCount);
    }

    [Theory]
    [InlineData("", "กรุณาระบุหมายเลขห้อง")]
    [InlineData("   ", "กรุณาระบุหมายเลขห้อง")]
    [InlineData("1 01", "หมายเลขห้องต้องไม่มีช่องว่าง กรุณาระบุใหม่อีกครั้ง")]
    public void Update_WithInvalidRoomNumber_ThrowsAndDoesNotSave(string roomNumber, string expectedMessage)
    {
        var repository = new InMemoryRoomEditor();
        var room = new Room(RoomId.New(), new RoomNumber("101"), Money.Create(3000), false);
        repository.Add(room);
        var service = new UpdateRoomService(repository);

        var exception = Assert.Throws<ArgumentException>(
            () => service.Update(room.Id, roomNumber, 3500, isCableTvExempt: true));

        Assert.Equal(expectedMessage, exception.Message);
        AssertRoomUnchanged(repository, room.Id);
    }

    [Fact]
    public void Update_WithRoomNumberAndUnknownRoom_ThrowsAndDoesNotSave()
    {
        var repository = new InMemoryRoomEditor();
        var room = new Room(RoomId.New(), new RoomNumber("101"), Money.Create(3000), false);
        repository.Add(room);
        var service = new UpdateRoomService(repository);

        var exception = Assert.Throws<InvalidOperationException>(
            () => service.Update(RoomId.New(), "201", 3000, isCableTvExempt: false));

        Assert.Equal("ไม่พบห้องพักที่ต้องการแก้ไข", exception.Message);
        AssertRoomUnchanged(repository, room.Id);
    }

    [Fact]
    public void Update_WithNewRoomNumberAndNegativeRent_ThrowsAndDoesNotChangeRoom()
    {
        var repository = new InMemoryRoomEditor();
        var room = new Room(RoomId.New(), new RoomNumber("101"), Money.Create(3000), false);
        repository.Add(room);
        var service = new UpdateRoomService(repository);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => service.Update(room.Id, "201", -1, isCableTvExempt: true));

        Assert.StartsWith("จำนวนเงินต้องไม่ติดลบ", exception.Message);
        AssertRoomUnchanged(repository, room.Id);
    }

    private static void AssertRoomUnchanged(InMemoryRoomEditor repository, RoomId roomId)
    {
        Assert.Equal(0, repository.UpdateCallCount);
        var savedRoom = repository.GetById(roomId)!;
        Assert.Equal("101", savedRoom.RoomNumber.Value);
        Assert.Equal(3000, savedRoom.MonthlyRent.Amount);
        Assert.False(savedRoom.IsCableTvExempt);
    }

    private sealed class InMemoryRoomEditor : IRoomEditor
    {
        private readonly List<Room> _rooms = [];

        public int UpdateCallCount { get; private set; }

        public void Add(Room room) => _rooms.Add(room);

        public bool ExistsByRoomNumber(string roomNumber) =>
            _rooms.Any(room => room.RoomNumber.Value == roomNumber);

        public IReadOnlyList<Room> GetAll() => _rooms.AsReadOnly();

        public Room? GetById(RoomId roomId) =>
            _rooms.FirstOrDefault(room => room.Id == roomId);

        public void Update(Room room)
        {
            UpdateCallCount++;
            var index = _rooms.FindIndex(existingRoom => existingRoom.Id == room.Id);
            _rooms[index] = room;
        }
    }
}
