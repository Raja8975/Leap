# LEAP711: SET ANSI_NULLS OFF is deprecated and will become an error

**How urgent:** Works, but check the behaviour. The fix works, but it behaves differently in some cases. Test the affected feature after applying it.

## What happened

- SET ANSI_NULLS OFF is deprecated and will become an error.

## Do this instead

- `Use SET ANSI_NULLS ON and compare with IS NULL / IS NOT NULL.`

## Where Leap looks

- Files of type: sql

## Official guide

- <https://learn.microsoft.com/sql/database-engine/deprecated-database-engine-features-in-sql-server-2022>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP711": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP711.severity = none`.
