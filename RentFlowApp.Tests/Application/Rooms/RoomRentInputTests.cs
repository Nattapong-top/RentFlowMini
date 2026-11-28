using RentFlowApp.Application.Rooms;

namespace RentFlowApp.Tests.Application.Rooms;

public class RoomRentInputTests
{
    private const string InvalidRentMessage = "กรุณาระบุค่าเช่ารายเดือนเป็นจำนวนเงินที่ถูกต้อง";

    [Theory]
    [InlineData("3000", 3000)]
    [InlineData(" 3500.50 ", 3500.50)]
    [InlineData("0", 0)]
    // ตอนแก้ค่าเช่า หน้าจอใส่ค่าเดิมกลับในรูปแบบ N2 ซึ่งมีจุลภาคคั่นหลักพัน
    [InlineData("3,000.00", 3000)]
    public void TryParse_WithValidRent_ReturnsRentWithoutError(string text, decimal expected)
    {
        var isValid = RoomRentInput.TryParse(text, out var monthlyRent, out var error);

        Assert.True(isValid);
        Assert.Equal(expected, monthlyRent);
        Assert.Null(error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    [InlineData("abc")]
    [InlineData("-1")]
    public void TryParse_WithInvalidOrNegativeRent_ReturnsError(string? text)
    {
        var isValid = RoomRentInput.TryParse(text, out _, out var error);

        Assert.False(isValid);
        Assert.Equal(InvalidRentMessage, error);
    }

    // ISSUE-003: เครื่องที่ใช้จุลภาคเป็นจุดทศนิยมเคยอ่าน 3500.50 เป็น 350,050 บาท
    [Theory]
    [InlineData("de-DE")]
    [InlineData("fr-FR")]
    public void TryParse_OnCultureWithCommaDecimal_StillReadsDotAsDecimalPoint(string culture)
    {
        TestCulture.Use(culture, () =>
        {
            Assert.True(RoomRentInput.TryParse("3500.50", out var monthlyRent, out _));
            Assert.Equal(3500.50m, monthlyRent);
        });
    }
}
