using System;
using System.Globalization;

namespace SkyCD.Text.Formatting;

/// <summary>Formats scalar values for text exports.</summary>
public static class ExportValueFormatting
{
    /// <summary>
    /// Formats a raw numeric value. Integers render invariantly as plain digits, or
    /// grouped when a culture is supplied; floating-point values use round-trip or
    /// grouped output; text is parsed invariantly and re-rendered, falling back to the
    /// trimmed text when it is not numeric.
    /// </summary>
    /// <param name="value">The raw value, possibly a number or numeric text.</param>
    /// <param name="culture">The output culture, or <see langword="null"/> for invariant output.</param>
    /// <returns>The formatted number, or <see langword="null"/> when the value is missing.</returns>
    public static string? FormatNumber(object? value, CultureInfo? culture)
    {
        if (value is null)
        {
            return null;
        }

        if (value is long integer)
        {
            return FormatInteger(integer, culture);
        }

        if (value is int small)
        {
            return FormatInteger(small, culture);
        }

        if (value is double number)
        {
            return FormatDouble(number, culture);
        }

        var text = Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim();
        if (string.IsNullOrEmpty(text))
        {
            return null;
        }

        if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedLong))
        {
            return FormatInteger(parsedLong, culture);
        }

        if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedDouble))
        {
            return FormatDouble(parsedDouble, culture);
        }

        return text;
    }

    /// <summary>
    /// Formats a timestamp value. Date values render in round-trip ISO-8601 format, or with the
    /// culture's general date/time pattern when a culture is supplied; text is parsed
    /// against the supplied timestamp formats and re-rendered, falling back to the
    /// trimmed text when it is not a recognizable timestamp.
    /// </summary>
    /// <param name="value">The raw timestamp value, possibly a date or date text.</param>
    /// <param name="culture">The output culture, or <see langword="null"/> for invariant output.</param>
    /// <param name="acceptedFormats">Exact formats accepted for string inputs. Parsed text is normalized to UTC.</param>
    /// <returns>The formatted timestamp, or <see langword="null"/> when the value is missing.</returns>
    public static string? FormatTimestamp(object? value, CultureInfo? culture, string[] acceptedFormats) => value switch
    {
        null => null,
        DateTimeOffset offset => FormatDateTimeOffset(offset, culture),
        DateTime dateTime => FormatDateTime(dateTime, culture),
        _ => FormatTimestampText(Convert.ToString(value, CultureInfo.InvariantCulture), culture, acceptedFormats)
    };

    /// <summary>
    /// Renders a value for display. Text passes through, booleans use their invariant
    /// names, and everything else formats invariantly.
    /// </summary>
    /// <param name="value">The raw value.</param>
    /// <returns>The display text, or <see langword="null"/> when the value is null.</returns>
    public static string? ToInvariantText(object? value) => value switch
    {
        null => null,
        string text => text,
        bool flag => flag ? bool.TrueString : bool.FalseString,
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
        _ => Convert.ToString(value, CultureInfo.InvariantCulture)
    };

    private static string? FormatTimestampText(string? text, CultureInfo? culture, string[] acceptedFormats)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var trimmed = text.Trim();
        return DateTimeOffset.TryParseExact(trimmed, acceptedFormats, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsed)
            ? FormatDateTimeOffset(parsed, culture)
            : trimmed;
    }

    private static string FormatDateTime(DateTime dateTime, CultureInfo? culture)
    {
        var zoned = dateTime.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(dateTime, DateTimeKind.Utc)
            : dateTime;
        return culture is null
            ? new DateTimeOffset(zoned).ToString("o", CultureInfo.InvariantCulture)
            : zoned.ToString(culture);
    }

    private static string FormatDateTimeOffset(DateTimeOffset value, CultureInfo? culture) =>
        culture is null
            ? value.ToString("o", CultureInfo.InvariantCulture)
            : value.ToString(culture);

    private static string FormatInteger(long value, CultureInfo? culture) =>
        culture is null
            ? value.ToString(CultureInfo.InvariantCulture)
            : value.ToString("N0", culture);

    private static string FormatDouble(double value, CultureInfo? culture) =>
        culture is null
            ? value.ToString("R", CultureInfo.InvariantCulture)
            : value.ToString("N", culture);
}
