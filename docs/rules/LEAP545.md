# LEAP545: jQuery.parseJSON is deprecated since jQuery 3.0

**How urgent:** Same behaviour, safe to apply. The fix does the same thing as the old code. You can apply it without changing behaviour.

## What happened

- jQuery.parseJSON is deprecated since jQuery 3.0.

## Do this instead

- `JSON.parse(text)`

## Where Leap looks

- Files of type: script, html, razor, webforms

## Official guide

- <https://jquery.com/upgrade-guide/3.0/>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP545": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP545.severity = none`.
