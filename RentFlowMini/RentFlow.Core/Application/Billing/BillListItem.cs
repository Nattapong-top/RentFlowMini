using RentFlowApp.Domain.Billing;
using RentFlowApp.Domain.ValueObjects;

namespace RentFlowApp.Application.Billing;

public sealed record BillListItem(
    BillId BillId,
    int Sequence,
    string InvoiceNumber,
    string RoomNumber,
    string TenantName,
    BillingPeriod BillingPeriod,
    DateTime CreatedAt,
    DateOnly DueDate,
    string PaymentStatus,
    bool IsOverdue,
    BillMeterSnapshot? Meters,
    decimal Rent,
    decimal Water,
    decimal Electricity,
    decimal MotorcycleParking,
    decimal CarParking,
    decimal CableTv,
    decimal Total);
