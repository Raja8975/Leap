# LEAP612: document.write is discouraged: browsers may block it and it can wipe the page

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- document.write is discouraged: browsers may block it and it can wipe the page.

## Do this instead

- `Create elements with the DOM API.`

## Where Leap looks

- Files of type: script, html, razor, webforms

## Official guide

- <https://developer.mozilla.org/docs/Web/API/Document/write>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP612": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP612.severity = none`.
