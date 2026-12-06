# LEAP426: Create React App (react-scripts) is deprecated

**How urgent:** Works, but check the behaviour. The fix works, but it behaves differently in some cases. Test the affected feature after applying it.

## What happened

- Create React App (react-scripts) is deprecated. (package: react-scripts, npm)

## Do this instead

- `Migrate the build to Vite, or to a framework such as Next.js.`

## Where Leap looks

- package.json and package-lock.json

## Official guide

- <https://react.dev/blog/2025/02/14/sunsetting-create-react-app>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP426": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP426.severity = none`.
