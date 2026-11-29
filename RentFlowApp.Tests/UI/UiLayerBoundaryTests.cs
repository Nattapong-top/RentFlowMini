namespace RentFlowApp.Tests.UI;

// compiler ไม่กันหน้าจอจากการอ้าง Infrastructure เพราะ RentFlowApp อ้าง RentFlow.Core ได้ทั้งโปรเจ็กต์
// เทสต์นี้จึงเฝ้ากติกา ADR-004 ว่าไฟล์ในโฟลเดอร์ UI ต้องเรียกผ่าน service เท่านั้น
// ส่วน Program.cs อยู่นอกโฟลเดอร์ UI และเป็นจุดประกอบระบบ จึงอ้าง Infrastructure ได้
public class UiLayerBoundaryTests
{
    private const string SolutionFileName = "RentFlowMini.slnx";
    private const string ForbiddenNamespace = "RentFlowApp.Infrastructure";

    [Fact]
    public void UiFiles_DoNotReferenceInfrastructure()
    {
        string repositoryRoot = FindRepositoryRoot();
        string uiDirectory = Path.Combine(repositoryRoot, "RentFlowMini", "RentFlowApp", "UI");
        Assert.True(Directory.Exists(uiDirectory), $"ไม่พบโฟลเดอร์ UI ที่ {uiDirectory}");

        var offendingFiles = Directory
            .EnumerateFiles(uiDirectory, "*.cs", SearchOption.AllDirectories)
            .Where(path => File.ReadAllText(path).Contains(ForbiddenNamespace, StringComparison.Ordinal))
            .Select(path => Path.GetRelativePath(repositoryRoot, path).Replace('\\', '/'))
            .Order(StringComparer.Ordinal)
            .ToList();

        // ใช้ Assert.True พร้อมข้อความเอง เพราะ Assert.Empty ตัดชื่อไฟล์ที่ยาวจนอ่านไม่ครบ
        Assert.True(
            offendingFiles.Count == 0,
            $"ไฟล์ใน UI อ้าง {ForbiddenNamespace} ({offendingFiles.Count} ไฟล์):{Environment.NewLine}"
                + string.Join(Environment.NewLine, offendingFiles));
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, SolutionFileName)))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        Assert.Fail($"ไม่พบไฟล์ {SolutionFileName} เมื่อเดินขึ้นจาก {AppContext.BaseDirectory}");
        return string.Empty;
    }
}
