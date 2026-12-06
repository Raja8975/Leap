# LEAP301: AddVersionedApiExplorer() was removed

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- AddVersionedApiExplorer() was removed. Chain .AddApiExplorer(...) after AddApiVersioning(...).AddMvc().

## Do this instead

- `builder.Services.AddApiVersioning(o => { ... }).AddMvc().AddApiExplorer(o => { ... });`

## Example

Before:

```
builder.Services.AddVersionedApiExplorer(o => o.GroupNameFormat = "'v'VVV");
```

After:

```
builder.Services.AddApiVersioning()
    .AddMvc()
    .AddApiExplorer(o => o.GroupNameFormat = "'v'VVV");
```

## Where Leap looks

- C# code, including Razor views and Blazor components

## Official guide

- <https://github.com/dotnet/aspnet-api-versioning/wiki>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP301": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP301.severity = none`.
