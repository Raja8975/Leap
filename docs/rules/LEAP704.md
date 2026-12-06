# LEAP704: SET ROWCOUNT is deprecated for INSERT, UPDATE and DELETE

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- SET ROWCOUNT is deprecated for INSERT, UPDATE and DELETE.

## Do this instead

- `Use TOP (n) in the statement.`

## Where Leap looks

- Files of type: sql

## Official guide

- <https://learn.microsoft.com/sql/database-engine/deprecated-database-engine-features-in-sql-server-2022>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP704": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP704.severity = none`.
