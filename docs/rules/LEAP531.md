# LEAP531: CSS expression() ran script in old Internet Explorer and is not supported anywhere now

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- CSS expression() ran script in old Internet Explorer and is not supported anywhere now.

## Do this instead

- `Replace with plain CSS (calc(), media queries) or JavaScript.`

## Where Leap looks

- Files of type: css

## Official guide

- <https://learn.microsoft.com/previous-versions/windows/internet-explorer/ie-developer/compatibility/ms537634(v=vs.85)>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP531": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP531.severity = none`.
