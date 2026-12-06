# LEAP712: The ::fn_ syntax for system functions is deprecated

**How urgent:** Same behaviour, safe to apply. The fix does the same thing as the old code. You can apply it without changing behaviour.

## What happened

- The ::fn_ syntax for system functions is deprecated.

## Do this instead

- `Use sys.fn_... instead.`

## Where Leap looks

- Files of type: sql

## Official guide

- <https://learn.microsoft.com/sql/database-engine/deprecated-database-engine-features-in-sql-server-2022>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP712": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP712.severity = none`.
