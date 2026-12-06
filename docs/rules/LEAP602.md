# LEAP602: External stylesheet without Subresource Integrity

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- External stylesheet without Subresource Integrity.

## Do this instead

- `Add integrity="sha384-..." crossorigin="anonymous" for static CDN files, or serve the file yourself.`

## Where Leap looks

- HTML elements in .html, .cshtml, .razor, .aspx and Angular templates

## Official guide

- <https://developer.mozilla.org/docs/Web/Security/Subresource_Integrity>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP602": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP602.severity = none`.
