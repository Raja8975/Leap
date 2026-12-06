# LEAP532: CSS behavior: url(*.htc) only worked in old Internet Explorer

**How urgent:** Same behaviour, safe to apply. The fix does the same thing as the old code. You can apply it without changing behaviour.

## What happened

- CSS behavior: url(*.htc) only worked in old Internet Explorer.

## Do this instead

- `Remove it; use standard CSS or JavaScript for the effect.`

## Where Leap looks

- Files of type: css

## Official guide

- <https://developer.mozilla.org/docs/Web/CSS>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP532": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP532.severity = none`.
