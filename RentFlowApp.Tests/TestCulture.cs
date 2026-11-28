using System.Globalization;

namespace RentFlowApp.Tests;

// ใช้จำลองเครื่องที่ตั้งภาษาอื่น เช่น de-DE ใช้จุลภาคเป็นจุดทศนิยม และ fr-FR คั่นหลักพันด้วยช่องว่าง
internal static class TestCulture
{
    public static void Use(string cultureName, Action action)
    {
        var originalCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo(cultureName);
        try
        {
            action();
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }
}
