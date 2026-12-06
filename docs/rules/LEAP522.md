# LEAP522: <marquee> and <blink> are non-standard

**How urgent:** Works, but check the behaviour. The fix works, but it behaves differently in some cases. Test the affected feature after applying it.

## What happened

- <marquee> and <blink> are non-standard.

## Do this instead

- `Use a CSS animation (and respect prefers-reduced-motion).`

## Where Leap looks

- HTML elements in .html, .cshtml, .razor, .aspx and Angular templates

## Official guide

- <https://html.spec.whatwg.org/multipage/obsolete.html>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP522": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP522.severity = none`.
