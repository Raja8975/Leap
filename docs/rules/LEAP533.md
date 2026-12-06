# LEAP533: Deep selectors (/deep/, >>>, ::ng-deep) are deprecated

**How urgent:** Works, but check the behaviour. The fix works, but it behaves differently in some cases. Test the affected feature after applying it.

## What happened

- Deep selectors (/deep/, >>>, ::ng-deep) are deprecated.

## Do this instead

- `Prefer component inputs, CSS custom properties, or global styles for the child component.`

## Where Leap looks

- Files of type: css

## Official guide

- <https://angular.dev/guide/components/styling>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP533": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP533.severity = none`.
