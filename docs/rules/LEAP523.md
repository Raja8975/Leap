# LEAP523: The bgcolor attribute is obsolete

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- The bgcolor attribute is obsolete.

## Do this instead

- `Use CSS background-color.`

## Where Leap looks

- HTML elements in .html, .cshtml, .razor, .aspx and Angular templates

## Official guide

- <https://html.spec.whatwg.org/multipage/obsolete.html>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP523": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP523.severity = none`.
