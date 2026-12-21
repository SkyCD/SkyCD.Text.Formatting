using System;
using System.Globalization;
using SkyCD.Text.Formatting;
using Xunit;

namespace SkyCD.Text.Formatting.Tests;

public class TimeFormattingTests
{
    [Fact]
    public void FormatDuration_NegativeValue_IsClampedToZero()
    {
        WithCulture("en", () =>
        {
            var text = TimeFormatting.FormatDuration(TimeSpan.FromMinutes(-1));

            Assert.Equal("0 seconds", text);
        });
    }

    [Fact]
    public void FormatDuration_UsesCompositeUnits_ForLongDurations()
    {
        WithCulture("en", () =>
        {
            var text = TimeFormatting.FormatDuration(
                TimeSpan.FromDays(1) + TimeSpan.FromHours(2) + TimeSpan.FromMinutes(3));

            Assert.Equal("1 day 2 hours 3 minutes", text);
        });
    }

    [Fact]
    public void FormatDuration_Zero_ReturnsZeroSeconds()
    {
        WithCulture("en", () =>
        {
            Assert.Equal("0 seconds", TimeFormatting.FormatDuration(TimeSpan.Zero));
        });
    }

    [Fact]
    public void FormatDuration_SecondsOnly_ReturnsSeconds()
    {
        WithCulture("en", () =>
        {
            Assert.Equal("45 seconds", TimeFormatting.FormatDuration(TimeSpan.FromSeconds(45)));
        });
    }

    [Fact]
    public void FormatDuration_MinutesAndSeconds_ReturnsBothUnits()
    {
        WithCulture("en", () =>
        {
            var text = TimeFormatting.FormatDuration(TimeSpan.FromSeconds(90));

            Assert.Equal("1 minute 30 seconds", text);
        });
    }

    [Fact]
    public void FormatDuration_HoursAndMinutes_OmitsZeroSeconds()
    {
        WithCulture("en", () =>
        {
            var text = TimeFormatting.FormatDuration(
                TimeSpan.FromHours(2) + TimeSpan.FromMinutes(30));

            Assert.Equal("2 hours 30 minutes", text);
        });
    }

    private static void WithCulture(string name, Action action)
    {
        var previousCulture = CultureInfo.CurrentCulture;
        var previousUICulture = CultureInfo.CurrentUICulture;
        try
        {
            var culture = CultureInfo.GetCultureInfo(name);
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
            action();
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
            CultureInfo.CurrentUICulture = previousUICulture;
        }
    }
}
