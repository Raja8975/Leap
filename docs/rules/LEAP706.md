# LEAP706: Table hint without WITH, e.g

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- Table hint without WITH, e.g. FROM t (NOLOCK), is deprecated.

## Do this instead

- `FROM t WITH (NOLOCK) — and check whether NOLOCK (dirty reads) is really wanted.`

## Where Leap looks

- Files of type: sql

## Official guide

- <https://learn.microsoft.com/sql/t-sql/queries/hints-transact-sql-table>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP706": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP706.severity = none`.
