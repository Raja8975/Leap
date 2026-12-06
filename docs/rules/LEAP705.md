# LEAP705: COMPUTE / COMPUTE BY was removed in SQL Server 2012

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- COMPUTE / COMPUTE BY was removed in SQL Server 2012.

## Do this instead

- `Use GROUP BY ... WITH ROLLUP or GROUPING SETS.`

## Where Leap looks

- Files of type: sql

## Official guide

- <https://learn.microsoft.com/sql/database-engine/discontinued-database-engine-functionality-in-sql-server>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP705": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP705.severity = none`.
