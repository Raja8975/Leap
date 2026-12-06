# LEAP616: EXEC(@sql) runs dynamic SQL without parameters: SQL injection risk

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- EXEC(@sql) runs dynamic SQL without parameters: SQL injection risk.

## Do this instead

- `EXEC sp_executesql @sql, N'@id int', @id = @id;`

## Where Leap looks

- Files of type: sql

## Official guide

- <https://learn.microsoft.com/sql/relational-databases/system-stored-procedures/sp-executesql-transact-sql>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP616": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP616.severity = none`.
