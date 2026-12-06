# LEAP709: GROUP BY ALL is deprecated

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- GROUP BY ALL is deprecated.

## Do this instead

- `Use GROUP BY with a UNION or CASE to include empty groups.`

## Where Leap looks

- Files of type: sql

## Official guide

- <https://learn.microsoft.com/sql/database-engine/deprecated-database-engine-features-in-sql-server-2022>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP709": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP709.severity = none`.
