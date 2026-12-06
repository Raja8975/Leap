# LEAP574: Legacy lifecycle method (componentWillMount / componentWillReceiveProps / componentWillUpdate) is unsafe

**How urgent:** Works, but check the behaviour. The fix works, but it behaves differently in some cases. Test the affected feature after applying it.

## What happened

- Legacy lifecycle method (componentWillMount / componentWillReceiveProps / componentWillUpdate) is unsafe.

## Do this instead

- `Move logic to componentDidMount / componentDidUpdate / getDerivedStateFromProps, or to hooks.`

## Where Leap looks

- Files of type: script

## Official guide

- <https://react.dev/reference/react/Component#unsafe_componentwillmount>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP574": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP574.severity = none`.
