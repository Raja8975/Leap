# LEAP520: Presentational HTML element is obsolete

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- Presentational HTML element is obsolete.

## Do this instead

- `Use CSS instead (text-align, font-*, text-decoration).`

## Where Leap looks

- HTML elements in .html, .cshtml, .razor, .aspx and Angular templates

## Official guide

- <https://html.spec.whatwg.org/multipage/obsolete.html>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP520": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP520.severity = none`.
