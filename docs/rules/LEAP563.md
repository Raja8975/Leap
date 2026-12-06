# LEAP563: entryComponents is no longer needed with Ivy (Angular 9+)

**How urgent:** Same behaviour, safe to apply. The fix does the same thing as the old code. You can apply it without changing behaviour.

## What happened

- entryComponents is no longer needed with Ivy (Angular 9+).

## Do this instead

- `Remove entryComponents.`

## Where Leap looks

- Files of type: script

## Official guide

- <https://angular.dev/reference/releases>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP563": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP563.severity = none`.
