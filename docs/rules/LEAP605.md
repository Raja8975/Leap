# LEAP605: Html.Raw writes HTML without encoding: if the value can contain user input, this is an XSS risk

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- Html.Raw writes HTML without encoding: if the value can contain user input, this is an XSS risk.

## Do this instead

- `Output @value (encoded by default), or sanitize with an HTML sanitizer before Html.Raw.`

## Where Leap looks

- Files of type: razor

## Official guide

- <https://learn.microsoft.com/aspnet/core/security/cross-site-scripting>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP605": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP605.severity = none`.
