# LEAP708: DBCC DBREINDEX / INDEXDEFRAG / SHOWCONTIG are deprecated

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- DBCC DBREINDEX / INDEXDEFRAG / SHOWCONTIG are deprecated.

## Do this instead

- `ALTER INDEX ... REBUILD / REORGANIZE; sys.dm_db_index_physical_stats.`

## Where Leap looks

- Files of type: sql

## Official guide

- <https://learn.microsoft.com/sql/database-engine/deprecated-database-engine-features-in-sql-server-2022>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP708": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP708.severity = none`.
