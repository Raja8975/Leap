# LEAP703: RAISERROR without parentheses (RAISERROR 50001 'msg') was removed in SQL Server 2012

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- RAISERROR without parentheses (RAISERROR 50001 'msg') was removed in SQL Server 2012.

## Do this instead

- `THROW 50001, 'msg', 1;  or  RAISERROR('msg', 16, 1);`

## Where Leap looks

- Files of type: sql

## Official guide

- <https://learn.microsoft.com/sql/database-engine/discontinued-database-engine-functionality-in-sql-server>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP703": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP703.severity = none`.
