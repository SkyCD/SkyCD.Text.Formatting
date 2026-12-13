using System;
using System.Globalization;
using Xunit;

namespace SkyCD.Text.Formatting.Tests;

public class ExportValueFormattingTests
{
    [Theory]
    [InlineData(" 001536 ", "1536")]
    [InlineData("1.2345678901234567", "1.2345678901234567")]
    [InlineData("  unknown  ", "unknown")]
    [InlineData(" ", null)]
    public void FormatNumber_NormalizesInvariantInput(string input, string? expected)
    {
        Assert.Equal(expected, ExportValueFormatting.FormatNumber(input, culture: null));
    }

    [Fact]
    public void FormatNumber_LocalizesOutputAndKeepsIntegerPrecision()
    {
        var culture = new CultureInfo("de-DE") { NumberFormat = { NumberDecimalDigits = 2 } };

        Assert.Equal("1.536,50", ExportValueFormatting.FormatNumber("1536.5", culture));
        Assert.Equal("9223372036854775807", ExportValueFormatting.FormatNumber(long.MaxValue, culture: null));
    }

    [Fact]
    public void FormatTimestamp_UsesCallerFormatsAndPreservesTypedOffset()
    {
        var timestamp = new DateTimeOffset(2026, 1, 2, 3, 0, 0, TimeSpan.FromHours(2));

        Assert.Equal("2026-01-02T03:00:00.0000000+02:00",
            ExportValueFormatting.FormatTimestamp(timestamp, null, ["o"]));
        Assert.Equal("2026-01-02T01:00:00.0000000+00:00",
            ExportValueFormatting.FormatTimestamp("2026-01-02T03:00:00.0000000+02:00", null, ["o"]));
        Assert.Equal("2026-01-02T00:00:00.0000000+00:00",
            ExportValueFormatting.FormatTimestamp("02|01|2026", null, ["dd'|'MM'|'yyyy"]));
        Assert.Equal("02|01|2026",
            ExportValueFormatting.FormatTimestamp(" 02|01|2026 ", null, ["yyyy-MM-dd"]));
    }

    [Fact]
    public void ToInvariantText_KeepsTextAndFormatsValuesInvariantly()
    {
        Assert.Equal("  text\t", ExportValueFormatting.ToInvariantText("  text\t"));
        Assert.Equal("True", ExportValueFormatting.ToInvariantText(true));
        Assert.Equal("1.5", ExportValueFormatting.ToInvariantText(1.5m));
        Assert.Null(ExportValueFormatting.ToInvariantText(null));
    }
}
