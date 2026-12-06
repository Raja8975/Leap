# LEAP524: X-UA-Compatible targets Internet Explorer, which is retired

**How urgent:** Same behaviour, safe to apply. The fix does the same thing as the old code. You can apply it without changing behaviour.

## What happened

- X-UA-Compatible targets Internet Explorer, which is retired.

## Do this instead

- `Remove the meta tag.`

## Where Leap looks

- HTML elements in .html, .cshtml, .razor, .aspx and Angular templates

## Official guide

- <https://learn.microsoft.com/lifecycle/announcements/internet-explorer-11-support-end-dates>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP524": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP524.severity = none`.
