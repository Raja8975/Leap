# LEAP707: Deprecated security / database procedure

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- Deprecated security / database procedure.

## Do this instead

- `Use CREATE/ALTER/DROP LOGIN, CREATE/DROP USER, ALTER ROLE or ALTER DATABASE.`

## Where Leap looks

- Files of type: sql

## Official guide

- <https://learn.microsoft.com/sql/database-engine/deprecated-database-engine-features-in-sql-server-2022>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP707": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP707.severity = none`.
