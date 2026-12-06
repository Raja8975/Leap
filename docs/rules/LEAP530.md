# LEAP530: IE-only filter (progid / -ms-filter) has no effect in current browsers

**How urgent:** Same behaviour, safe to apply. The fix does the same thing as the old code. You can apply it without changing behaviour.

## What happened

- IE-only filter (progid / -ms-filter) has no effect in current browsers.

## Do this instead

- `Remove it, or use standard CSS filter / opacity.`

## Where Leap looks

- Files of type: css

## Official guide

- <https://developer.mozilla.org/docs/Web/CSS/filter>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP530": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP530.severity = none`.
