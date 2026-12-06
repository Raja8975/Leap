# LEAP504: Html.Partial / Html.RenderPartial render synchronously and can deadlock in ASP.NET Core

**How urgent:** Works, but check the behaviour. The fix works, but it behaves differently in some cases. Test the affected feature after applying it.

## What happened

- Html.Partial / Html.RenderPartial render synchronously and can deadlock in ASP.NET Core.

## Do this instead

- `Use <partial name="..." /> or @await Html.PartialAsync("...").`

## Example

Before:

```
@Html.Partial("_Nav")
```

After:

```
<partial name="_Nav" />
```

## Where Leap looks

- Files of type: razor

## Official guide

- <https://learn.microsoft.com/aspnet/core/mvc/views/partial>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP504": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP504.severity = none`.
