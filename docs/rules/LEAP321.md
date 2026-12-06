# LEAP321: WebRequest is obsolete (SYSLIB0014)

**How urgent:** Works, but check the behaviour. The fix works, but it behaves differently in some cases. Test the affected feature after applying it.

## What happened

- WebRequest is obsolete (SYSLIB0014). Use HttpClient, ideally through IHttpClientFactory.

## Do this instead

- `var response = await httpClient.GetAsync(url, ct);`

## Example

Before:

```
var request = WebRequest.Create(url);
using var response = request.GetResponse();
```

After:

```
using var response = await httpClient.GetAsync(url, ct);
```

## Where Leap looks

- C# code, including Razor views and Blazor components

## Official guide

- <https://learn.microsoft.com/dotnet/fundamentals/syslib-diagnostics/syslib0014>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP321": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP321.severity = none`.
