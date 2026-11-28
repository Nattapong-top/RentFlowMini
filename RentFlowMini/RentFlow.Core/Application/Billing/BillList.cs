namespace RentFlowApp.Application.Billing;

public sealed record BillList(IReadOnlyList<BillListItem> Items, OutstandingSummary Summary);

public sealed record OutstandingSummary(int UnpaidCount, decimal UnpaidTotal, int OverdueCount)
{
    public string Text => UnpaidCount == 0
        ? "ไม่มีบิลค้างชำระ"
        : $"ค้างชำระ {UnpaidCount} บิล รวม {UnpaidTotal:N2} บาท (เกินกำหนด {OverdueCount} บิล)";
}
