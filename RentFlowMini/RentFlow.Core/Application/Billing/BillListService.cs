using RentFlowApp.Application.Reports;
using RentFlowApp.Application.Rooms;
using RentFlowApp.Domain.Billing;
using RentFlowApp.Domain.ValueObjects;

namespace RentFlowApp.Application.Billing;

public sealed class BillListService
{
    private readonly IBillRepository _bills;
    private readonly IRoomRepository _rooms;

    public BillListService(IBillRepository bills, IRoomRepository rooms)
    {
        ArgumentNullException.ThrowIfNull(bills);
        ArgumentNullException.ThrowIfNull(rooms);
        _bills = bills;
        _rooms = rooms;
    }

    // มุมมองค้างชำระดูข้ามทุกรอบ จึงไม่กรองตามรอบบิลที่เลือก
    public BillList GetBills(BillingPeriod? billingPeriod, bool outstandingOnly, DateOnly today)
    {
        var bills = _bills.GetAll()
            .Where(bill => outstandingOnly
                ? !bill.IsPaid
                : billingPeriod is null || bill.BillingPeriod == billingPeriod)
            .ToList();
        var roomNumbers = _rooms.GetAll().ToDictionary(room => room.Id, room => room.RoomNumber.Value);

        // เรียงตามวันครบกำหนดก่อน เพื่อให้มุมมองข้ามเดือนเห็นบิลที่ค้างนานที่สุดเป็นแถวแรก
        var items = bills
            .OrderBy(bill => bill.DueDate)
            .ThenBy(bill => roomNumbers.GetValueOrDefault(bill.RoomId, ""), RoomNumber.DisplayOrder)
            .Select((bill, index) => new BillListItem(
                BillId: bill.Id,
                Sequence: index + 1,
                InvoiceNumber: bill.InvoiceNumber,
                RoomNumber: roomNumbers.GetValueOrDefault(bill.RoomId, "-"),
                TenantName: bill.Tenant?.FullName ?? "-",
                BillingPeriod: bill.BillingPeriod,
                CreatedAt: bill.CreatedAt,
                DueDate: bill.DueDate,
                PaymentStatus: FormatPaymentStatus(bill, today),
                IsOverdue: bill.IsOverdue(today),
                Meters: bill.Meters,
                Rent: bill.Rent.Amount,
                Water: bill.Water.Amount,
                Electricity: bill.Electricity.Amount,
                MotorcycleParking: bill.MotorcycleParking.Amount,
                CarParking: bill.CarParking.Amount,
                CableTv: bill.CableTv.Amount,
                Total: bill.Total.Amount))
            .ToList();

        return new BillList(items, Summarize(bills, today));
    }

    private static string FormatPaymentStatus(Bill bill, DateOnly today)
    {
        if (bill.Payment is { } payment)
        {
            return $"จ่ายแล้ว {ThaiCalendar.FormatDate(payment.PaidOn)} ({payment.MethodName})";
        }

        return bill.IsOverdue(today)
            ? $"เกินกำหนด {bill.GetOverdueDays(today)} วัน"
            : "ยังไม่จ่าย";
    }

    private static OutstandingSummary Summarize(IEnumerable<Bill> bills, DateOnly today)
    {
        var unpaidBills = bills.Where(bill => !bill.IsPaid).ToList();

        return new OutstandingSummary(
            unpaidBills.Count,
            unpaidBills.Sum(bill => bill.Total.Amount),
            unpaidBills.Count(bill => bill.IsOverdue(today)));
    }
}
