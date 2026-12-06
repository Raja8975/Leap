# LEAP432: Bootstrap below 3.4.1 has a cross-site scripting flaw in tooltips and popovers (CVE-2019-8331)

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- Bootstrap below 3.4.1 has a cross-site scripting flaw in tooltips and popovers (CVE-2019-8331). (package: bootstrap, nuget, below 3.4.1)
- Bootstrap 4 below 4.3.1 has a cross-site scripting flaw in tooltips and popovers (CVE-2019-8331). (package: bootstrap, nuget, below 4.3.1)
- Bootstrap below 3.4.1 has a cross-site scripting flaw in tooltips and popovers (CVE-2019-8331). (package: bootstrap, npm, below 3.4.1)
- Bootstrap 4 below 4.3.1 has a cross-site scripting flaw in tooltips and popovers (CVE-2019-8331). (package: bootstrap, npm, below 4.3.1)
- Bootstrap below 3.4.1 has a cross-site scripting flaw in tooltips and popovers (CVE-2019-8331). (script: bootstrap below 3.4.1)
- Bootstrap 4 below 4.3.1 has a cross-site scripting flaw in tooltips and popovers (CVE-2019-8331). (script: bootstrap below 4.3.1)

## Do this instead

- `Upgrade Bootstrap to 3.4.1 or later.`
- `Upgrade Bootstrap to 4.3.1 or later.`
- `Reference Bootstrap 3.4.1 or later.`
- `Reference Bootstrap 4.3.1 or later.`

## Where Leap looks

- NuGet references (.csproj, Directory.Packages.props, packages.config)

## Official guide

- <https://nvd.nist.gov/vuln/detail/CVE-2019-8331>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP432": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP432.severity = none`.
