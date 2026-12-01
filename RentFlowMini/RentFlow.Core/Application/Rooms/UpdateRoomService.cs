using RentFlowApp.Domain;
using RentFlowApp.Domain.ValueObjects;

namespace RentFlowApp.Application.Rooms;

public sealed class UpdateRoomService
{
    private readonly IRoomEditor _repository;

    public UpdateRoomService(IRoomEditor repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public Room Update(RoomId roomId, string roomNumber, decimal monthlyRent, bool isCableTvExempt)
    {
        var room = GetExistingRoom(roomId);
        var newNumber = new RoomNumber(roomNumber);
        var rent = Money.Create(monthlyRent);
        if (newNumber.Value != room.RoomNumber.Value
            && _repository.ExistsByRoomNumber(newNumber.Value))
        {
            throw new InvalidOperationException(
                RoomNumber.DuplicateMessage(newNumber.Value));
        }

        room.ChangeRoomNumber(newNumber);
        room.ChangeMonthlyRent(rent);
        room.ChangeCableTvExemption(isCableTvExempt);
        _repository.Update(room);

        return room;
    }

    private Room GetExistingRoom(RoomId roomId)
    {
        ArgumentNullException.ThrowIfNull(roomId);

        return _repository.GetById(roomId)
            ?? throw new InvalidOperationException("ไม่พบห้องพักที่ต้องการแก้ไข");
    }
}
