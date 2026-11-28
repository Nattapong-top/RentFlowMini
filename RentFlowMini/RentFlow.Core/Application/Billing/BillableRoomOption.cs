using RentFlowApp.Domain.ValueObjects;

namespace RentFlowApp.Application.Billing;

public sealed record BillableRoomOption(RoomId RoomId, string RoomNumber, decimal MonthlyRent, bool IsCableTvExempt);
