using RentFlowApp.Application.Billing;
using RentFlowApp.Application.Reports;
using RentFlowApp.Application.Rooms;
using RentFlowApp.Application.Settings;
using RentFlowApp.Application.Tenants;
using RentFlowApp.Forms;
using RentFlowApp.Infrastructure.Billing;
using RentFlowApp.Infrastructure.Reports;
using RentFlowApp.Infrastructure.Tenants;

namespace RentFlowApp.Tests.UI;

// MainForm ไม่เลือกค่าเริ่มต้นจาก Infrastructure เอง (ADR-004)
// helper นี้เติม InMemory และตัวส่งออก Excel จริงให้เทสต์ ส่งเฉพาะสิ่งที่เทสต์สนใจก็พอ
internal static class TestMainForm
{
    public static MainForm Create(
        CreateRoomService createRoomService,
        IRoomEditor roomRepository,
        CreateMonthlyBillService? createMonthlyBillService = null,
        CreateTenantService? createTenantService = null,
        ITenantRepository? tenantRepository = null,
        IMonthlyMeterReadingRepository? monthlyMeterReadingRepository = null,
        IBillRepository? billRepository = null,
        IBillingSettingsRepository? billingSettingsRepository = null,
        UpdateBillingSettingsService? updateBillingSettingsService = null,
        IInvoiceSettingsRepository? invoiceSettingsRepository = null,
        IBackupService? backupService = null,
        Func<string, bool>? confirmBillRevision = null,
        AppearanceModeService? appearanceModeService = null,
        Action<YearlyReport, string>? exportExcel = null,
        Action<MonthlyReport, string>? exportMonthlyExcel = null) =>
        new(
            createRoomService,
            roomRepository,
            tenantRepository ?? new InMemoryTenantRepository(),
            monthlyMeterReadingRepository ?? new InMemoryMonthlyMeterReadingRepository(),
            billRepository ?? new InMemoryBillRepository(),
            billingSettingsRepository ?? new InMemoryBillingSettingsRepository(),
            invoiceSettingsRepository ?? new InMemoryInvoiceSettingsRepository(),
            exportExcel ?? YearlyReportExcelExporter.Export,
            exportMonthlyExcel ?? MonthlyReportExcelExporter.Export,
            createMonthlyBillService,
            createTenantService,
            updateBillingSettingsService,
            backupService,
            confirmBillRevision,
            appearanceModeService);
}
