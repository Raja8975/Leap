# LEAP431: lodash below 4.17.21 has a command injection flaw in template (CVE-2021-23337)

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- lodash below 4.17.21 has a command injection flaw in template (CVE-2021-23337). (package: lodash, npm, below 4.17.21)

## Do this instead

- `Upgrade lodash to 4.17.21 or later.`

## Where Leap looks

- package.json and package-lock.json

## Official guide

- <https://nvd.nist.gov/vuln/detail/CVE-2021-23337>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP431": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP431.severity = none`.
