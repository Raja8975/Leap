# LEAP565: CanLoad is deprecated in favour of CanMatch

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- CanLoad is deprecated in favour of CanMatch.

## Do this instead

- `Use a CanMatch guard (canMatch: [...]).`

## Where Leap looks

- Files of type: script

## Official guide

- <https://angular.dev/api/router/CanMatchFn>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP565": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP565.severity = none`.
