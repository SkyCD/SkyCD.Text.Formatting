# SkyCD.Text.Formatting

Parse and format byte sizes in .NET 10 applications. The package uses Humanizer.Core and has no dependency on the SkyCD application or plugin SDK.

```csharp
using SkyCD.Text.Formatting;

if (ByteSizeParser.TryParseLocalizedBytes("1054 GB", out var capacity))
{
    Console.WriteLine(capacity); // 1131723882496
}
```

The parser accepts binary byte units such as KB and GiB. Use `TryParseBytes` for amounts and units in separate fields or to specify a culture, rounding mode, and overflow handling. Use `TryParseExactBytes` when whole-byte precision beyond the range of a double is required.

The package is published to the SkyCD GitHub Packages feed. Releases are built from version tags on the default branch.
