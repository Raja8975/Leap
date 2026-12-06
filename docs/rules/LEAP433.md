# LEAP433: moment below 2.29.4 has a regular expression denial-of-service flaw (CVE-2022-31129); moment is also in maintenance mode

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- moment below 2.29.4 has a regular expression denial-of-service flaw (CVE-2022-31129); moment is also in maintenance mode. (package: moment, npm, below 2.29.4)

## Do this instead

- `Upgrade to 2.29.4+ now; for new code consider date-fns, Luxon or Day.js.`

## Where Leap looks

- package.json and package-lock.json

## Official guide

- <https://nvd.nist.gov/vuln/detail/CVE-2022-31129>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP433": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP433.severity = none`.
