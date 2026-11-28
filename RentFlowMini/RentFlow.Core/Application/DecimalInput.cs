using System.Globalization;

namespace RentFlowApp.Application;

// ช่องกรอกตัวเลขใช้จุดเป็นทศนิยมเสมอ ไม่ว่าเครื่องจะตั้งภาษาอะไร
// เพราะถ้าอ่านตามภาษาของเครื่อง "18.5" บนเครื่อง de-DE จะกลายเป็น 185
public static class DecimalInput
{
    public static bool TryParse(string? text, out decimal value) =>
        decimal.TryParse(text?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out value);

    // ค่าที่เติมกลับลงช่องกรอกต้องอ่านกลับด้วย TryParse ได้ค่าเดิม
    public static string Format(decimal value) =>
        value.ToString("0.##", CultureInfo.InvariantCulture);
}
