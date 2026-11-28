using RentFlowApp.Application.Billing;
using RentFlowApp.Application.Rooms;
using RentFlowApp.Application.Tenants;
using RentFlowApp.Domain.Billing;
using RentFlowApp.Domain.ValueObjects;
using RentFlowApp.Infrastructure.Billing;
using RentFlowApp.Infrastructure.Rooms;
using RentFlowApp.Infrastructure.Tenants;

namespace RentFlowApp.Tests.Application.Billing;

public class MonthlyBillEntryServiceTests
{
    private static readonly BillingPeriod September = BillingPeriod.Create("2026-09");
    private static readonly BillingPeriod October = BillingPeriod.Create("2026-10");

    private readonly InMemoryRoomRepository _rooms = new();
    private readonly InMemoryBillRepository _bills = new();
    private readonly InMemoryTenantRepository _tenants = new();

    private MonthlyBillEntryService CreateService() => new(_rooms, _bills, _tenants);

    private RoomId AddRoom(string roomNumber, decimal monthlyRent = 3000m, bool isCableTvExempt = false) =>
        new CreateRoomService(_rooms).Create(roomNumber, monthlyRent, isCableTvExempt).Id;

    private RoomId AddOccupiedRoom(string roomNumber)
    {
        var roomId = AddRoom(roomNumber);
        TestTenants.MoveInto(_tenants, roomId);
        return roomId;
    }

    private void AddBill(RoomId roomId, BillingPeriod period) =>
        _bills.Add(Bill.Create(
            roomId,
            period,
            new BillingCalculationResult(
                Money.Create(3000m), Money.Create(0m), Money.Create(0m), Money.Create(0m),
                Money.Create(0m), Money.Create(0m), Money.Create(3000m)),
            tenant: TestTenants.Snapshot()));

    [Fact]
    public void GetBillableRooms_ReturnsOnlyRoomsWithTenant()
    {
        var occupied = AddOccupiedRoom("101");
        AddRoom("102");

        var rooms = CreateService().GetBillableRooms(September);

        Assert.Equal([occupied], rooms.Select(room => room.RoomId));
    }

    [Fact]
    public void GetBillableRooms_HidesRoomsAlreadyBilledForPeriodOnly()
    {
        var billedInSeptember = AddOccupiedRoom("101");
        var billedInOctober = AddOccupiedRoom("102");
        AddBill(billedInSeptember, September);
        AddBill(billedInOctober, October);

        var rooms = CreateService().GetBillableRooms(September);

        Assert.Equal([billedInOctober], rooms.Select(room => room.RoomId));
    }

    [Fact]
    public void GetBillableRooms_WhenPeriodIsMissing_HidesNoRoomForBeingBilled()
    {
        var room = AddOccupiedRoom("101");
        AddBill(room, September);

        var rooms = CreateService().GetBillableRooms(null);

        Assert.Equal([room], rooms.Select(option => option.RoomId));
    }

    [Fact]
    public void GetBillableRooms_KeepsForcedRoomEvenIfBilledOrVacant()
    {
        var billed = AddOccupiedRoom("101");
        AddBill(billed, September);
        var vacant = AddRoom("102");

        var service = CreateService();

        Assert.Equal([billed], service.GetBillableRooms(September, billed).Select(room => room.RoomId));
        Assert.Equal([vacant], service.GetBillableRooms(September, vacant).Select(room => room.RoomId));
    }

    [Fact]
    public void GetBillableRooms_CopiesRoomDefaults()
    {
        var roomId = AddRoom("101", monthlyRent: 3500.5m, isCableTvExempt: true);
        TestTenants.MoveInto(_tenants, roomId);

        var room = Assert.Single(CreateService().GetBillableRooms(September));

        Assert.Equal(new BillableRoomOption(roomId, "101", 3500.5m, true), room);
    }

    [Fact]
    public void FindTenantSnapshot_ReturnsCurrentTenantOfRoom()
    {
        AddOccupiedRoom("101");
        var roomId = AddRoom("102");
        var tenant = new CreateTenantService(_tenants)
            .Create("สมชาย", "ใจดี", null, roomId);

        var snapshot = CreateService().FindTenantSnapshot(roomId);

        Assert.Equal(BillTenantSnapshot.From(tenant), snapshot);
    }

    [Fact]
    public void FindTenantSnapshot_WhenRoomIsVacant_ReturnsNull()
    {
        var roomId = AddRoom("101");

        Assert.Null(CreateService().FindTenantSnapshot(roomId));
    }
}
