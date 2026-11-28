using RentFlowApp.Application.Billing;
using RentFlowApp.Domain.Billing;

namespace RentFlowApp.Tests.Application.Billing;

public class MeterReadingInputTests
{
    [Theory]
    [InlineData("120", 120)]
    [InlineData(" 12.5 ", 12.5)]
    [InlineData("0", 0)]
    public void Parse_WithNumber_ReturnsMeterReading(string text, decimal expected)
    {
        Assert.Equal(expected, MeterReadingInput.Parse(text, "มิเตอร์น้ำปัจจุบัน").Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Parse_WithBlankText_RejectsWithMeterName(string? text)
    {
        var exception = Assert.Throws<InvalidMeterReadingException>(
            () => MeterReadingInput.Parse(text, "มิเตอร์น้ำปัจจุบัน"));

        Assert.Equal("ข้อมูลมิเตอร์น้ำปัจจุบันไม่ถูกต้อง: ต้องระบุค่ามิเตอร์", exception.Message);
    }

    [Fact]
    public void Parse_WithText_RejectsAsInvalidNumber()
    {
        var exception = Assert.Throws<InvalidMeterReadingException>(
            () => MeterReadingInput.Parse("abc", "มิเตอร์ไฟฟ้าก่อนหน้า"));

        Assert.Equal("ข้อมูลมิเตอร์ไฟฟ้าก่อนหน้าไม่ถูกต้อง: ต้องระบุเป็นตัวเลขที่ถูกต้อง", exception.Message);
    }

    [Fact]
    public void Parse_WithNegativeNumber_RejectsLikeMeterReading()
    {
        var exception = Assert.Throws<InvalidMeterReadingException>(
            () => MeterReadingInput.Parse("-1", "มิเตอร์น้ำปัจจุบัน"));

        Assert.Equal("ข้อมูลมิเตอร์ไม่ถูกต้อง: ค่ามิเตอร์ต้องไม่ติดลบ", exception.Message);
    }

    // ISSUE-003: เครื่องที่ใช้จุลภาคเป็นจุดทศนิยมเคยอ่าน 12.5 เป็น 125
    [Theory]
    [InlineData("de-DE")]
    [InlineData("fr-FR")]
    public void Parse_OnCultureWithCommaDecimal_StillReadsDotAsDecimalPoint(string culture)
    {
        TestCulture.Use(culture, () =>
            Assert.Equal(12.5m, MeterReadingInput.Parse("12.5", "มิเตอร์น้ำปัจจุบัน").Value));
    }
}
