# LEAP411: Newtonsoft.Json below 13.0.1 can be crashed by deeply nested JSON (CVE-2024-21907)

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- Newtonsoft.Json below 13.0.1 can be crashed by deeply nested JSON (CVE-2024-21907). (package: Newtonsoft.Json, nuget, below 13.0.1)

## Do this instead

- `Upgrade Newtonsoft.Json to 13.0.1 or later.`

## Where Leap looks

- NuGet references (.csproj, Directory.Packages.props, packages.config)

## Official guide

- <https://github.com/advisories/GHSA-5crp-9r3c-p9vr>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP411": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP411.severity = none`.
