# LEAP614: SQL command built from strings: SQL injection risk if any part comes from input

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- SQL command built from strings: SQL injection risk if any part comes from input.

## Do this instead

- `Use parameters: cmd.Parameters.AddWithValue("@id", id) (or Dapper / EF Core parameters).`

## Example

Before:

```
var cmd = new SqlCommand("SELECT * FROM Orders WHERE Id=" + id, cn);
```

After:

```
var cmd = new SqlCommand("SELECT * FROM Orders WHERE Id=@id", cn);
cmd.Parameters.AddWithValue("@id", id);
```

## Where Leap looks

- Files of type: csharp

## Official guide

- <https://learn.microsoft.com/sql/relational-databases/security/sql-injection>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP614": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP614.severity = none`.
