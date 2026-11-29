using Microsoft.Data.Sqlite;
using RentFlowApp.Application.Billing;
using RentFlowApp.Application.Rooms;
using RentFlowApp.Application.Settings;
using RentFlowApp.Application.Tenants;
using RentFlowApp.Forms;
using RentFlowApp.Infrastructure.Reports;
using RentFlowApp.Infrastructure.Settings;
using RentFlowApp.Infrastructure.Sqlite;

namespace RentFlowApp;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var appearanceModeService = new AppearanceModeService(
            new JsonFileAppearanceSettings(Path.Combine(GetDataFolder(), JsonFileAppearanceSettings.FileName)));
        // ต้องตั้งก่อนสร้างหน้าต่างแรก ไม่อย่างนั้นหน้าต่างจะไม่เปลี่ยนสีตามโหมดที่เลือก
        System.Windows.Forms.Application.SetColorMode(ToColorMode(appearanceModeService.AppliedMode));

        // กล่อง error มาตรฐานของ WinForms แสดง stack trace ให้ผู้ใช้เห็น จึงต้องดักไว้ก่อน
        System.Windows.Forms.Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        System.Windows.Forms.Application.ThreadException += (_, e) =>
        {
            System.Diagnostics.Trace.TraceError(e.Exception.ToString());
            MessageBox.Show(
                BaseTabControl.UnexpectedErrorMessage,
                AppInfo.Name,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        };

        MainForm mainForm;
        try
        {
            var storage = SqliteAppStorage.Open(GetDataFolder());

            if (storage.SettingsImportFailed)
            {
                MessageBox.Show(
                    "ไม่สามารถอ่านไฟล์ตั้งค่าเดิมได้ ระบบจะใช้ค่าเริ่มต้นชั่วคราว กรุณาตรวจสอบข้อมูลในแท็บตั้งค่าพื้นฐาน ไฟล์เดิมยังเก็บไว้ที่เดิมโดยไม่มีการแก้ไข",
                    AppInfo.Name,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            BackUpIfNoneToday(storage.Backups);

            mainForm = new MainForm(
                createRoomService: new CreateRoomService(storage.Rooms),
                roomRepository: storage.Rooms,
                tenantRepository: storage.Tenants,
                monthlyMeterReadingRepository: storage.MeterReadings,
                billRepository: storage.Bills,
                billingSettingsRepository: storage.Settings,
                invoiceSettingsRepository: storage.Settings,
                exportExcel: YearlyReportExcelExporter.Export,
                exportMonthlyExcel: MonthlyReportExcelExporter.Export,
                createMonthlyBillService: new CreateMonthlyBillService(storage.Bills, storage.MeterReadings),
                createTenantService: new CreateTenantService(storage.Tenants),
                backupService: storage.Backups,
                appearanceModeService: appearanceModeService);
        }
        catch (InvalidOperationException ex)
        {
            ShowStartupError(ex, ex.Message);
            return;
        }
        // แท็บบางแท็บอ่านข้อมูลตั้งแต่ตอนสร้าง ถ้าไม่ดักตรงนี้แอปจะปิดไปโดยไม่มีข้อความบอกผู้ใช้
        catch (SqliteException ex)
        {
            ShowStartupError(ex, SqliteAppStorage.DescribeOpenFailure(ex));
            return;
        }

        System.Windows.Forms.Application.Run(mainForm);
    }

    // สำรองไม่สำเร็จไม่ควรกันไม่ให้ใช้งาน จึงแค่เตือนแล้วเปิดแอปต่อ
    private static void BackUpIfNoneToday(SqliteBackupService backups)
    {
        try
        {
            backups.BackUpIfNoneToday();
        }
        catch (InvalidOperationException ex)
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());
            MessageBox.Show(
                $"{ex.Message}\n\nยังใช้งานโปรแกรมต่อได้ และกดสำรองเองได้ที่แท็บตั้งค่าพื้นฐาน",
                AppInfo.Name,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private static SystemColorMode ToColorMode(AppearanceMode mode) => mode switch
    {
        AppearanceMode.Light => SystemColorMode.Classic,
        AppearanceMode.Dark => SystemColorMode.Dark,
        _ => SystemColorMode.System
    };

    private static void ShowStartupError(Exception exception, string message)
    {
        System.Diagnostics.Trace.TraceError(exception.ToString());
        MessageBox.Show(message, AppInfo.Name, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    // เก็บนอกโฟลเดอร์โปรเจ็กต์ เพื่อไม่ให้ข้อมูลหอพัก ผู้เช่า และเลขบัญชีติดไปกับ git
    private static string GetDataFolder() =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            AppInfo.Name);
}
