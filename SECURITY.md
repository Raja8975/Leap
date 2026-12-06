# Security policy

## Supported versions

| Version | Supported |
|---|---|
| Latest MINOR of the current MAJOR (e.g. 0.1.x) | Yes: security fixes are released as a PATCH |
| Older versions | No: upgrade to the latest |

## Reporting a vulnerability

Please **do not open a public issue**. Use GitHub's private vulnerability reporting
(repository → Security → *Report a vulnerability*). You will get an answer within 5 working days.
Include the Leap version (`leap --version`) and, if useful, a diagnostic log (`--log`, `--redact-paths`).

## How Leap protects its users

- **No secrets needed to run.** Leap needs no API key, token, licence key or account. Nobody should ever ask you for one "for Leap".
- **No network in Phase 1**, enforced by a CI check on every pull request.
- **Publishing without stored keys.** Releases go to nuget.org through *Trusted Publishing* (GitHub OIDC): a short-lived key is
  created for each release job and expires within the hour. No long-lived NuGet API key exists in the repository or in CI secrets.
- **Signed packages.** nuget.org repository-signs every package; verify with `dotnet nuget verify <package>.nupkg`.
- **Traceable builds.** Deterministic builds with SourceLink: every DLL records the exact commit it was built from.
- **Pinned dependencies.** All versions live in `Directory.Packages.props`; Dependabot proposes updates as reviewable pull requests.
- **Repository settings maintainers must keep on:** secret scanning with push protection, private vulnerability reporting,
  branch protection on `main` (review + green CI required), and the `nuget` environment with required reviewers.
