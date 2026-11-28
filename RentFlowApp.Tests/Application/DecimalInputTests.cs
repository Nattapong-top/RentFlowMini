using RentFlowApp.Application;

namespace RentFlowApp.Tests.Application;

// ช่องกรอกตัวเลขให้พิมพ์ได้แค่ "." เป็นจุดทศนิยมและ "," คั่นหลักพัน จึงต้องแปลงแบบเดียวกันทุกเครื่องไม่ว่าตั้งภาษาอะไร
public class DecimalInputTests
{
    public static readonly TheoryData<string> Cultures = new() { "th-TH", "en-US", "de-DE", "fr-FR" };

    [Theory]
    [MemberData(nameof(Cultures))]
    public void TryParse_ReadsDotAsDecimalPointOnEveryCulture(string culture)
    {
        TestCulture.Use(culture, () =>
        {
            Assert.True(DecimalInput.TryParse(" 3500.50 ", out var value));
            Assert.Equal(3500.50m, value);
        });
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void TryParse_ReadsCommaAsThousandsSeparatorOnEveryCulture(string culture)
    {
        TestCulture.Use(culture, () =>
        {
            Assert.True(DecimalInput.TryParse("3,500.50", out var value));
            Assert.Equal(3500.50m, value);
        });
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    [InlineData("abc")]
    public void TryParse_WithBlankOrText_ReturnsFalse(string? text)
    {
        Assert.False(DecimalInput.TryParse(text, out _));
    }

    [Fact]
    public void TryParse_AllowsNegativeNumber_SoCallersDecideTheirOwnRule()
    {
        Assert.True(DecimalInput.TryParse("-1", out var value));
        Assert.Equal(-1m, value);
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void Format_WritesDotDecimalWithoutThousandsSeparatorOnEveryCulture(string culture)
    {
        TestCulture.Use(culture, () =>
        {
            Assert.Equal("3500.5", DecimalInput.Format(3500.50m));
            Assert.Equal("18", DecimalInput.Format(18m));
        });
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void Format_ThenTryParse_ReturnsTheSameValueOnEveryCulture(string culture)
    {
        TestCulture.Use(culture, () =>
        {
            Assert.True(DecimalInput.TryParse(DecimalInput.Format(1234.56m), out var value));
            Assert.Equal(1234.56m, value);
        });
    }
}
