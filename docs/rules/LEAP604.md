# LEAP604: javascript: URL in a link: blocked by a Content Security Policy and a common XSS vector

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- javascript: URL in a link: blocked by a Content Security Policy and a common XSS vector.

## Do this instead

- `Use a <button> with an event listener.`

## Where Leap looks

- HTML elements in .html, .cshtml, .razor, .aspx and Angular templates

## Official guide

- <https://developer.mozilla.org/docs/Web/URI/Schemes/javascript>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP604": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP604.severity = none`.
