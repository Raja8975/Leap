# LEAP710: The FASTFIRSTROW hint was removed

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- The FASTFIRSTROW hint was removed.

## Do this instead

- `OPTION (FAST 1)`

## Where Leap looks

- Files of type: sql

## Official guide

- <https://learn.microsoft.com/sql/database-engine/discontinued-database-engine-functionality-in-sql-server>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP710": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP710.severity = none`.
