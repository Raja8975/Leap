# LEAP615: FromSqlRaw with an interpolated string does not parameterize: SQL injection risk

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- FromSqlRaw with an interpolated string does not parameterize: SQL injection risk.

## Do this instead

- `Use FromSql($"...") / FromSqlInterpolated, which turn values into parameters.`

## Where Leap looks

- Files of type: csharp

## Official guide

- <https://learn.microsoft.com/ef/core/querying/sql-queries#passing-parameters>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP615": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP615.severity = none`.
