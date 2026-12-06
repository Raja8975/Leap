# LEAP305: Namespace moved: use 'Asp.Versioning'

**How urgent:** Same behaviour, safe to apply. The fix does the same thing as the old code. You can apply it without changing behaviour.

## What happened

- Namespace moved: use 'Asp.Versioning'.
- IApiVersionDescriptionProvider moved: use 'Asp.Versioning.ApiExplorer'.

## Do this instead

- `using Asp.Versioning;`
- `using Asp.Versioning.ApiExplorer;`

## Example

Before:

```
using Microsoft.AspNetCore.Mvc.Versioning;
```

After:

```
using Asp.Versioning;
```

## Where Leap looks

- C# code, including Razor views and Blazor components

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP305": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP305.severity = none`.
