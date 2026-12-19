[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Text.Formatting?style=flat-square&label=license&color=blue&logo=opensourceinitiative&logoColor=white)](https://github.com/SkyCD/SkyCD.Text.Formatting/blob/main/LICENSE)
[![Release](https://img.shields.io/github/v/tag/SkyCD/SkyCD.Text.Formatting?style=flat-square&sort=semver&logo=github&logoColor=white&label=release&color=brightgreen)](https://github.com/SkyCD/SkyCD.Text.Formatting/releases)
[![Build](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Text.Formatting/ci.yml?style=flat-square&branch=main&logo=github&logoColor=white&label=build)](https://github.com/SkyCD/SkyCD.Text.Formatting/actions/workflows/ci.yml?branch=main)
[![NuGet downloads](https://img.shields.io/nuget/dt/SkyCD.Text.Formatting?style=flat-square&logo=nuget&logoColor=white&label=NuGet%20downloads)](https://www.nuget.org/packages/SkyCD.Text.Formatting)
[![.NET](https://img.shields.io/badge/dynamic/xml?url=https%3A%2F%2Fraw.githubusercontent.com%2FSkyCD%2FSkyCD.Text.Formatting%2Fmain%2Fsrc%2FSkyCD.Text.Formatting%2FSkyCD.Text.Formatting.csproj&query=%2F%2FTargetFramework%5B1%5D&label=.NET&color=512BD4&logo=dotnet&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/core/versions/)

# SkyCD.Text.Formatting

SkyCD.Text.Formatting turns the size text a person types into a number a program can use, and turns numbers and dates back into text a reader understands. Typing `1054 GB` into a capacity field becomes 1131723882496 bytes, and a size can be shown again as `1.5 KB`. When a program writes rows out as text, such as a CSV or JSON export, the same library keeps amounts and timestamps in the format the reader expects instead of the format the machine stored.

## Why this library?

- Reading a size that a person typed is the awkward part, and the calls are already made here. The localized parse treats the last separator as the decimal point rather than trusting the current culture, so `1.054,4` and `1,054.4` both mean 1054.4 and `1,5` means 1.5, a unit can be written without a space, and a result too large for `long` is a failed parse unless you ask for it to saturate at the limit.
- The export helpers give every row the same shape. A missing value comes out as no value instead of an empty cell, numbers and dates round-trip when you pass no culture and group for a reader when you do, and timestamp text is reformatted only when it matches one of the formats you list, so ambiguous day-and-month input is passed through untouched instead of guessed.

## Installation

### From the SkyCD NuGet feed

The publish job in `.github/workflows/ci.yml` pushes the package to GitHub Packages on every `v*` tag. GitHub Packages needs a token with `read:packages` scope even for public packages, so add the feed and then supply credentials, for example in a `NuGet.config` under `<packageSourceCredentials><skycd>`, or with `dotnet nuget update source skycd --username <github-user> --password <token>`. Map the source to the `SkyCD.*` package identifiers with a `<packageSourceMapping>` entry so the token is never sent to nuget.org.

```powershell
dotnet nuget add source https://nuget.pkg.github.com/SkyCD/index.json --name skycd
dotnet add package SkyCD.Text.Formatting --version 1.1.0
```

`1.1.0` is the newest tag in the repository. The package is not listed on nuget.org.

### From source

Use the current .NET SDK; the repository has no `global.json` pinning one. The library project has no project reference and no platform-specific code, so restoring it needs nothing beyond [`Humanizer.Core`](https://github.com/Humanizr/Humanizer).

```sh
git clone https://github.com/SkyCD/SkyCD.Text.Formatting.git
cd SkyCD.Text.Formatting
dotnet restore SkyCD.Text.Formatting.slnx --locked-mode
dotnet pack src/SkyCD.Text.Formatting -c Release -o artifacts
dotnet nuget add source "$PWD/artifacts" --name skycd-text-formatting-local
```

Both projects commit a `packages.lock.json`, so keep `--locked-mode` until you add a dependency, which regenerates the lock files.

## Usage

Three entry points cover the package: parse a size, render a size, format values for export.

```csharp
using System.Globalization;
using SkyCD.Text.Formatting;

ByteSizeParser.TryParseLocalizedBytes("1054 GB", out var capacity);        // true, 1131723882496
ByteSizeParser.TryParseExactBytes("9007199254740993 Bytes", out var exact); // true, same digits
ByteSizeParser.TryParseBytes("1,5", "KiB", out var sized,                   // true, 1536
    formatProvider: CultureInfo.GetCultureInfo("lt-LT"));
```

```csharp
SizeFormatting.FormatBytes(1536);                                   // "1.5 KB"
SizeFormatting.FormatBytes(1536, removeSpace: true);                // "1.5KB"
SizeFormatting.FormatBytesInvariant(1536);                          // "1.5 KB", ignores CurrentCulture
SizeFormatting.TryParseBytes("1KB", out var raw);                   // true, 1024
```

```csharp
ExportValueFormatting.FormatNumber(" 001536 ", culture: null);      // "1536"
ExportValueFormatting.FormatNumber(long.MaxValue, culture: null);   // "9223372036854775807"
ExportValueFormatting.FormatTimestamp("02|01|2026", null,           // "2026-01-02T00:00:00.0000000+00:00"
    acceptedFormats: ["dd'|'MM'|'yyyy"]);
ExportValueFormatting.ToInvariantText(true);                        // "True"
```

- No type here is disposable and no member is asynchronous; the classes keep no mutable state a caller has to protect.
- `ByteSizeParser` and `SizeFormatting` return `false` and set `bytes` to `0` when the text is not a size, and `TryParseExactBytes` declares a non-nullable `string` without checking it.
- Overflow does not throw either: `TryParseBytes` returns `false` for a value above `long.MaxValue` unless you pass `clampOverflow: true`, which saturates at that limit.
- `TryParseBytes` reads the amount as a `double`, so use `TryParseExactBytes`, which computes in `decimal`, when whole-byte precision beyond 2^53 matters.
- Units are 1024-based; `KB` and `KiB` mean the same thing, `allowIecUnits: false` rejects the IEC spellings, and an unknown unit fails unless `unknownUnitAsBytes: true` treats it as one byte.
- The two `TryParseBytes` methods are different: `ByteSizeParser.TryParseBytes` takes amount and unit in separate arguments, while `SizeFormatting.TryParseBytes` takes one string and defers to Humanizer.
- For exports, `culture: null` means invariant output, round-trip `"R"` for doubles and ISO-8601 `"o"` for dates; a supplied `CultureInfo` produces grouped numbers and that culture's general date pattern. A missing value returns `null` rather than an empty string.
- Timestamp text is matched only against the `acceptedFormats` you pass, normalized to UTC, and returned trimmed when nothing matches.
- `SizeFormatting.FormatBytes` calls Humanizer without a provider when you leave `formatProvider` out, so it follows `CultureInfo.CurrentCulture`; pass `CultureInfo.InvariantCulture` or use `FormatBytesInvariant` for output that does not change with the machine.

## Testing & Quality

`.github/workflows/ci.yml`, display name "Formatting package", runs these steps in order:

```sh
dotnet restore SkyCD.Text.Formatting.slnx --locked-mode
dotnet format --verify-no-changes --no-restore --verbosity minimal
dotnet test SkyCD.Text.Formatting.slnx -c Release --no-restore
dotnet pack src/SkyCD.Text.Formatting -c Release --no-restore -o artifacts
```

The job runs on `ubuntu-latest` only, with no operating-system matrix, and the workflow installs the .NET SDK version it pins through `actions/setup-dotnet@v6`. `Directory.Build.props` sets `Nullable` and `RestorePackagesWithLockFile` for every project and fixes the single target framework, `src/SkyCD.Text.Formatting/SkyCD.Text.Formatting.csproj` and `tests/SkyCD.Text.Formatting.Tests/SkyCD.Text.Formatting.Tests.csproj` each repeat `Nullable` and set `ImplicitUsings` to `disable`, and the library project's one dependency is `Humanizer.Core` 3.0.10, whose resolved version and content hash are recorded in the committed lock files. Tests live in `tests/SkyCD.Text.Formatting.Tests` and use xUnit 2.9.3 with `Microsoft.NET.Test.Sdk` 18.11.0 and `coverlet.collector` 10.1.0: 17 test methods, 10 `[Fact]` and 7 `[Theory]` carrying 26 `[InlineData]` rows. There is no warnings-as-errors or analyzer configuration in the repository, so formatting and lock-mode restore are the only static gates. Pushing a `v*` tag adds two checks, that the tag equals `v$(PackageVersion)` and that `HEAD` is an ancestor of `origin/main`, then uploads the `.nupkg` as an artifact and publishes it to `https://nuget.pkg.github.com/SkyCD/index.json`. The workflow does not create a GitHub release, and there is no license or SBOM gate here.

## Contributing

- Report a bug at <https://github.com/SkyCD/SkyCD.Text.Formatting/issues/new> with the package version, the operating system, and a minimal repro. For symptoms inside SkyCD itself, file it on <https://github.com/SkyCD/SkyCD/issues> instead.
- Fix something: open an issue first when none covers it, then branch from `main` as `<issue>-<short-slug>` and keep one issue per branch.
- Commit messages begin with the issue number in brackets, for example `[12] Fix relative UNC path handling`.
- Pull requests target `main`, start with `Fixes #<issue-number>: <issue title>`, and list the commands you ran from [Testing & Quality](#testing--quality).
- Before committing, run `dotnet format SkyCD.Text.Formatting.slnx --verify-no-changes`; CI runs the same check without the solution path.
- New NuGet dependencies must pass the SkyCD license gate, which rejects GPL, LGPL, AGPL, SSPL-1.0 and CC-BY-NC: <https://github.com/SkyCD/SkyCD/blob/main/docs/legal/dependency-policy.md>.

The repository and the package are BSD-2-Clause; `LICENSE` covers the source and the file is packed into the `.nupkg` alongside `README.md`.

## Third-party licenses

| Component | Role here | License | Upstream |
| --- | --- | --- | --- |
| [Humanizer.Core](https://github.com/Humanizr/Humanizer) | the `Bytes().Humanize()` rendering in `SizeFormatting` and the `ByteSize` type its `TryParseBytes` parses with | MIT | Humanizr/Humanizer |

The MIT string was read from `license.txt` in the upstream repository, which holds the .NET Foundation MIT
grant for the library followed by the notices for the snippets it absorbed. Everything else in `src/` is
original work under the license above, the remaining types come from the base class library, and the test
packages named under [Testing & Quality](#testing--quality) are not shipped. This repository has no
`THIRD-PARTY-NOTICES` file, no bundled artwork, and no native asset.
