using RentFlowApp.Application.Billing;
using RentFlowApp.Application.Rooms;
using RentFlowApp.Domain.Billing;
using RentFlowApp.Domain.ValueObjects;
using RentFlowApp.Infrastructure.Billing;
using RentFlowApp.Infrastructure.Rooms;

namespace RentFlowApp.Tests.Application.Billing;

public class BillListServiceTests
{
    private static readonly BillingPeriod September = BillingPeriod.Create("2026-09");
    private static readonly BillingPeriod October = BillingPeriod.Create("2026-10");

    // บิลรอบกันยายนครบกำหนด 5 ต.ค. 2026 และรอบตุลาคมครบกำหนด 5 พ.ย. 2026
    private static readonly DateOnly SeptemberDueDate = new(2026, 10, 5);

    private readonly InMemoryBillRepository _bills = new();
    private readonly InMemoryRoomRepository _rooms = new();

    private BillListService CreateService() => new(_bills, _rooms);

    private RoomId AddRoom(string roomNumber) =>
        new CreateRoomService(_rooms).Create(roomNumber, 3000m, false).Id;

    private Bill AddBill(
        RoomId roomId,
        BillingPeriod period,
        decimal total = 3300m,
        BillMeterSnapshot? meters = null,
        BillTenantSnapshot? tenant = null)
    {
        var bill = Bill.Create(
            roomId,
            period,
            new BillingCalculationResult(
                Money.Create(3000m),
                Money.Create(100m),
                Money.Create(total - 3160m),
                Money.Create(0m),
                Money.Create(0m),
                Money.Create(60m),
                Money.Create(total)),
            meters: meters,
            tenant: tenant ?? TestTenants.Snapshot());
        _bills.Add(bill);
        return bill;
    }

    [Fact]
    public void GetBills_ReturnsOnlyBillsOfSelectedPeriod()
    {
        var room = AddRoom("101");
        var september = AddBill(room, September);
        AddBill(room, October);

        var list = CreateService().GetBills(September, outstandingOnly: false, SeptemberDueDate);

        Assert.Equal([september.Id], list.Items.Select(item => item.BillId));
    }

    [Fact]
    public void GetBills_WhenPeriodIsMissing_ReturnsBillsOfAllPeriods()
    {
        var room = AddRoom("101");
        AddBill(room, September);
        AddBill(room, October);

        var list = CreateService().GetBills(null, outstandingOnly: false, SeptemberDueDate);

        Assert.Equal(2, list.Items.Count);
    }

    [Fact]
    public void GetBills_WhenOutstandingOnly_ReturnsUnpaidBillsOfEveryPeriod()
    {
        var room = AddRoom("101");
        var unpaidSeptember = AddBill(room, September);
        var unpaidOctober = AddBill(AddRoom("102"), October);
        AddBill(AddRoom("103"), September).RecordPayment(SeptemberDueDate, PaymentMethod.Cash);

        var list = CreateService().GetBills(October, outstandingOnly: true, SeptemberDueDate);

        Assert.Equal([unpaidSeptember.Id, unpaidOctober.Id], list.Items.Select(item => item.BillId));
    }

    [Fact]
    public void GetBills_SortsByDueDateThenRoomNumberAndNumbersRows()
    {
        var room10 = AddRoom("10");
        var room9 = AddRoom("9");
        var october = AddBill(room9, October);
        var september10 = AddBill(room10, September);
        var september9 = AddBill(room9, September);

        var list = CreateService().GetBills(null, outstandingOnly: false, SeptemberDueDate);

        Assert.Equal([september9.Id, september10.Id, october.Id], list.Items.Select(item => item.BillId));
        Assert.Equal([1, 2, 3], list.Items.Select(item => item.Sequence));
    }

    [Fact]
    public void GetBills_CopiesBillDetailsWithRoomNumberAndTenantName()
    {
        var room = AddRoom("101");
        var meters = new BillMeterSnapshot(
            MeterReading.Create(10m),
            MeterReading.Create(15m),
            MeterReading.Create(100m),
            MeterReading.Create(120m),
            19m,
            8m);
        var bill = AddBill(room, September, total: 3500m, meters: meters);

        var item = Assert.Single(CreateService().GetBills(September, false, SeptemberDueDate).Items);

        Assert.Equal("101", item.RoomNumber);
        Assert.Equal("ผู้เช่า ทดสอบ", item.TenantName);
        Assert.Equal(bill.InvoiceNumber, item.InvoiceNumber);
        Assert.Equal(September, item.BillingPeriod);
        Assert.Equal(bill.CreatedAt, item.CreatedAt);
        Assert.Equal(SeptemberDueDate, item.DueDate);
        Assert.Equal(meters, item.Meters);
        Assert.Equal(3000m, item.Rent);
        Assert.Equal(100m, item.Water);
        Assert.Equal(340m, item.Electricity);
        Assert.Equal(0m, item.MotorcycleParking);
        Assert.Equal(0m, item.CarParking);
        Assert.Equal(60m, item.CableTv);
        Assert.Equal(3500m, item.Total);
    }

    [Fact]
    public void GetBills_WhenRoomOrTenantIsMissing_ShowsDash()
    {
        var bill = Bill.Create(
            RoomId.New(),
            September,
            new BillingCalculationResult(
                Money.Create(0m), Money.Create(0m), Money.Create(0m), Money.Create(0m),
                Money.Create(0m), Money.Create(0m), Money.Create(0m)));
        _bills.Add(bill);

        var item = Assert.Single(CreateService().GetBills(September, false, SeptemberDueDate).Items);

        Assert.Equal("-", item.RoomNumber);
        Assert.Equal("-", item.TenantName);
    }

    [Fact]
    public void GetBills_PaidBill_ShowsPaymentDateAndMethod()
    {
        AddBill(AddRoom("101"), September).RecordPayment(new DateOnly(2026, 10, 3), PaymentMethod.BankTransfer);

        var item = Assert.Single(CreateService().GetBills(September, false, new DateOnly(2026, 12, 1)).Items);

        Assert.Equal("จ่ายแล้ว 03/10/2569 (โอนเข้าบัญชี)", item.PaymentStatus);
        Assert.False(item.IsOverdue);
    }

    [Fact]
    public void GetBills_UnpaidBillOnDueDate_IsNotOverdue()
    {
        AddBill(AddRoom("101"), September);

        var item = Assert.Single(CreateService().GetBills(September, false, SeptemberDueDate).Items);

        Assert.Equal("ยังไม่จ่าย", item.PaymentStatus);
        Assert.False(item.IsOverdue);
    }

    [Fact]
    public void GetBills_UnpaidBillAfterDueDate_ShowsOverdueDays()
    {
        AddBill(AddRoom("101"), September);

        var item = Assert.Single(
            CreateService().GetBills(September, false, SeptemberDueDate.AddDays(3)).Items);

        Assert.Equal("เกินกำหนด 3 วัน", item.PaymentStatus);
        Assert.True(item.IsOverdue);
    }

    [Fact]
    public void GetBills_SummarizesUnpaidAndOverdueBillsInList()
    {
        AddBill(AddRoom("101"), September, total: 3200m);
        AddBill(AddRoom("102"), October, total: 3300.5m);
        AddBill(AddRoom("103"), September, total: 9999m).RecordPayment(SeptemberDueDate, PaymentMethod.Cash);

        var summary = CreateService().GetBills(null, false, SeptemberDueDate.AddDays(1)).Summary;

        Assert.Equal(2, summary.UnpaidCount);
        Assert.Equal(6500.5m, summary.UnpaidTotal);
        Assert.Equal(1, summary.OverdueCount);
        Assert.Equal("ค้างชำระ 2 บิล รวม 6,500.50 บาท (เกินกำหนด 1 บิล)", summary.Text);
    }

    [Fact]
    public void GetBills_WhenNothingIsUnpaid_SummaryTextSaysSo()
    {
        AddBill(AddRoom("101"), September).RecordPayment(SeptemberDueDate, PaymentMethod.Cash);

        var summary = CreateService().GetBills(September, false, SeptemberDueDate).Summary;

        Assert.Equal(0, summary.UnpaidCount);
        Assert.Equal(0, summary.OverdueCount);
        Assert.Equal("ไม่มีบิลค้างชำระ", summary.Text);
    }
}
