# LEAP505: The 'names' attribute of the environment Tag Helper is obsolete

**How urgent:** Same behaviour, safe to apply. The fix does the same thing as the old code. You can apply it without changing behaviour.

## What happened

- The 'names' attribute of the environment Tag Helper is obsolete.

## Do this instead

- `Rename names="..." to include="...".`

## Where Leap looks

- HTML elements in .html, .cshtml, .razor, .aspx and Angular templates

## Official guide

- <https://learn.microsoft.com/aspnet/core/mvc/views/tag-helpers/built-in/environment-tag-helper>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP505": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP505.severity = none`.
