# Leap privacy promise

Leap is built so that you never have to trust us: you can check every point below yourself.

| Promise | How it is kept | How you can check |
|---|---|---|
| Your code never leaves your machine | Phase 1 contains no network code at all | `leap scan --show-network` prints the request plan (0). CI fails the build if network APIs appear in `src/` (privacy guard step). |
| No account, API key, licence key or sign-in | Nothing to configure; installs from NuGet like any package | Install it on an offline machine: it works. |
| No telemetry | No usage data is collected. `privacy.telemetry` is `false` and Phase 1 ignores `true` | Search the source for any telemetry: there is none. |
| Logs stay local and hold no source code | The diagnostic log is written only when you ask (`--log`) or after a crash, to your disk | Open the log: environment, Leap messages, rule ids and paths only. `--redact-paths` hides folder names. |
| Reports stay where you put them | Written to the console or the `--out` file | |
| Later phases stay opt-in | Vulnerability data (Phase 2+) will need `privacy.network` set to `mirror` (your own server) or `public`; only package names and versions would be sent, never code | `leap scan --show-network` will list every request before it is made. |

If you find anything that contradicts this page, treat it as a security issue: see SECURITY.md.
