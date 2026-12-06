# LEAP701: text / ntext / image data types are deprecated

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- text / ntext / image data types are deprecated.

## Do this instead

- `Use varchar(max), nvarchar(max) or varbinary(max).`

## Where Leap looks

- Files of type: sql

## Official guide

- <https://learn.microsoft.com/sql/t-sql/data-types/ntext-text-and-image-transact-sql>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP701": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP701.severity = none`.
