# LEAP617: xp_cmdshell runs operating-system commands from SQL Server

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- xp_cmdshell runs operating-system commands from SQL Server.

## Do this instead

- `Move OS work to an application or SQL Agent job with least privilege; keep xp_cmdshell disabled.`

## Where Leap looks

- Files of type: sql

## Official guide

- <https://learn.microsoft.com/sql/relational-databases/system-stored-procedures/xp-cmdshell-transact-sql>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP617": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP617.severity = none`.
