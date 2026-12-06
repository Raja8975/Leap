# LEAP702: Old outer join syntax (*= / =*) is not supported (compatibility level 90+)

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- Old outer join syntax (*= / =*) is not supported (compatibility level 90+).

## Do this instead

- `Use LEFT / RIGHT OUTER JOIN ... ON ...`

## Where Leap looks

- Files of type: sql

## Official guide

- <https://learn.microsoft.com/sql/database-engine/discontinued-database-engine-functionality-in-sql-server>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP702": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP702.severity = none`.
