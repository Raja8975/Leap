# Contributing to Leap

Thank you! Leap is open source (MIT) and privacy-first. These rules keep it that way.

## Ground rules

1. **No network code** in Phase 1 (`HttpClient`, `WebClient`, `Socket`, …). CI rejects it.
2. **No telemetry, ever,** unless a future opt-in design is agreed in an issue first.
3. **No secrets in the repository.** Never commit API keys, certificates (`.pfx`, `.snk`), tokens or `.env` files.
   Leap itself needs none; releases use Trusted Publishing.
4. **Only MIT-compatible dependencies**, added to `Directory.Packages.props` and `THIRD-PARTY-NOTICES.md` in the same PR.
5. **Rule content is your own words.** Summarise release notes and link to them; do not paste vendor documentation.

## Code structure (keep it loosely coupled)

- `Leap.Core`: models, rules, settings, versions, time, exception breakdown. netstandard2.0, **no dependencies**.
- `Leap.Engine`: scanning, checks, reports, logs, behind the interfaces in `Abstractions/Contracts.cs`.
- `Leap.Cli` and `Leap.Analyzers`: hosts only. They wire parts together; they do not contain logic.
- New capability = a new `IScanCheck` or `IReportWriter` registered in `LeapServices`. Do not edit the scanner for it.

## Error handling

- Every failure that can affect one item is caught and reported as a `ScanIssue` with a code from `ErrorCodes`; the scan continues.
- Never swallow an exception silently. Never catch `OperationCanceledException` without rethrowing.
- New error code? Add it to `ErrorCodes.All` with meaning and what to do. Codes are never reused.

## Before you open a pull request

```
dotnet build -c Release
dotnet test
```

Add a line under **Unreleased** in `CHANGELOG.md`. If you change a file format (leap.json, rules, report), follow VERSIONING.md.

## Conduct

Be kind, assume good intent, keep discussions technical. Harassment of any kind is not tolerated; maintainers may remove
comments or contributors that break this. Report problems privately to the maintainers.
