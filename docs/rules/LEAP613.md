# LEAP613: Assigning innerHTML is an XSS sink if the value can contain user input

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- Assigning innerHTML is an XSS sink if the value can contain user input.

## Do this instead

- `Use textContent for text, or sanitize HTML first.`

## Where Leap looks

- Files of type: script, html, razor, webforms

## Official guide

- <https://developer.mozilla.org/docs/Web/API/Element/innerHTML#security_considerations>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP613": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP613.severity = none`.
