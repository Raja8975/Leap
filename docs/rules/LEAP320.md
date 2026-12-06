# LEAP320: BinaryFormatter throws at runtime since .NET 9

**How urgent:** Works, but check the behaviour. The fix works, but it behaves differently in some cases. Test the affected feature after applying it.

## What happened

- BinaryFormatter throws at runtime since .NET 9. Use System.Text.Json or another safe serializer.

## Do this instead

- `JsonSerializer.Serialize(value) / JsonSerializer.Deserialize<T>(json)`

## Example

Before:

```
var formatter = new BinaryFormatter();
formatter.Serialize(stream, order);
```

After:

```
await JsonSerializer.SerializeAsync(stream, order);
```

## Where Leap looks

- C# code, including Razor views and Blazor components

## Official guide

- <https://learn.microsoft.com/dotnet/standard/serialization/binaryformatter-security-guide>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP320": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP320.severity = none`.
