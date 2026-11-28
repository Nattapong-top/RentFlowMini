using RentFlowApp.Application.Rooms;
using RentFlowApp.Application.Tenants;
using RentFlowApp.Domain.Billing;
using RentFlowApp.Domain.ValueObjects;

namespace RentFlowApp.Application.Billing;

public sealed class MonthlyBillEntryService
{
    private readonly IRoomRepository _rooms;
    private readonly IBillRepository _bills;
    private readonly ITenantRepository _tenants;

    public MonthlyBillEntryService(IRoomRepository rooms, IBillRepository bills, ITenantRepository tenants)
    {
        ArgumentNullException.ThrowIfNull(rooms);
        ArgumentNullException.ThrowIfNull(bills);
        ArgumentNullException.ThrowIfNull(tenants);
        _rooms = rooms;
        _bills = bills;
        _tenants = tenants;
    }

    // ห้องว่างออกบิลไม่ได้ และห้องที่ออกบิลรอบนี้แล้วไม่ต้องให้เลือกซ้ำ
    // ยกเว้นห้องที่ผู้ใช้เปิดบิลเก่าจากตารางมาแก้ไข ซึ่งต้องแสดงเสมอแม้ผู้เช่าย้ายออกไปแล้ว
    public IReadOnlyList<BillableRoomOption> GetBillableRooms(BillingPeriod? billingPeriod, RoomId? forceIncludeRoomId = null)
    {
        var billedRoomIds = billingPeriod is null
            ? []
            : _bills.GetAll()
                .Where(bill => bill.BillingPeriod == billingPeriod)
                .Select(bill => bill.RoomId)
                .ToHashSet();

        return _rooms.GetAll()
            .Where(room => room.Id == forceIncludeRoomId ||
                (_tenants.ExistsByRoomId(room.Id) && !billedRoomIds.Contains(room.Id)))
            .Select(room => new BillableRoomOption(
                room.Id,
                room.RoomNumber.Value,
                room.MonthlyRent.Amount,
                room.IsCableTvExempt))
            .ToList();
    }

    // เก็บผู้เช่าปัจจุบันไว้ในบิล เพื่อไม่ให้บิลเก่าเปลี่ยนชื่อตามผู้เช่าคนใหม่ของห้อง
    public BillTenantSnapshot? FindTenantSnapshot(RoomId roomId)
    {
        ArgumentNullException.ThrowIfNull(roomId);

        return _tenants.GetAll().FirstOrDefault(tenant => tenant.RoomId == roomId) is { } tenant
            ? BillTenantSnapshot.From(tenant)
            : null;
    }
}
