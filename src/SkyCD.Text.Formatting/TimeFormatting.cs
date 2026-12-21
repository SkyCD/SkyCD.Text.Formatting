using System;
using System.Globalization;
using Humanizer;

namespace SkyCD.Text.Formatting;

public static class TimeFormatting
{
    public static string FormatDuration(TimeSpan duration, CultureInfo? culture = null)
    {
        if (duration < TimeSpan.Zero)
        {
            duration = TimeSpan.Zero;
        }

        var precision = duration.TotalHours >= 1 ? 3
            : duration.TotalMinutes >= 1 ? 2
            : 1;
        var minUnit = duration.TotalDays >= 1
            ? TimeUnit.Minute
            : TimeUnit.Second;

        return duration.Humanize(
            precision: precision,
            minUnit: minUnit,
            maxUnit: TimeUnit.Day,
            collectionSeparator: " ",
            culture: culture ?? CultureInfo.CurrentUICulture);
    }
}
