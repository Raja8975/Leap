# LEAP610: dangerouslySetInnerHTML injects raw HTML: an XSS risk if the value can contain user input

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- dangerouslySetInnerHTML injects raw HTML: an XSS risk if the value can contain user input.

## Do this instead

- `Render as text, or sanitize first (e.g. DOMPurify).`

## Where Leap looks

- Files of type: script

## Official guide

- <https://react.dev/reference/react-dom/components/common#dangerously-setting-the-inner-html>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP610": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP610.severity = none`.
