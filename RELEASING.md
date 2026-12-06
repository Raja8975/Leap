# Releasing Leap (maintainers)

## What is needed, and what is not

| Item | Needed? | Where it lives |
|---|---|---|
| API key / secret to **run** Leap | **No.** Leap works offline with no key, account or licence. | n/a |
| NuGet API key to **publish** | **No stored key.** nuget.org *Trusted Publishing* issues a short-lived key per release job. | n/a |
| `NUGET_USER` | Yes: your nuget.org **profile name** (not an email, not a secret value) | GitHub → Settings → Secrets and variables → Actions |
| Trusted Publishing policy | Yes, once | nuget.org → your name → *Trusted Publishing* → owner, repo, workflow `release.yml`, environment `nuget` |
| GitHub environment `nuget` | Yes, once, with **required reviewers** | GitHub → Settings → Environments |
| Code-signing certificate | Optional. nuget.org repository-signs every package already. Only for author signing; store it as an environment secret, never in the repo | `nuget` environment secrets |

## Steps

1. Update `eng/Versions.props` (MAJOR/MINOR/PATCH) and move **Unreleased** in CHANGELOG.md under the new version.
2. Merge to `main` with green CI.
3. Tag: `git tag v0.1.0 && git push origin v0.1.0`.
4. The **release** workflow builds, tests, packs with the version from the tag, waits for a reviewer to approve the `nuget`
   environment, exchanges a GitHub OIDC token for a short-lived NuGet key (`NuGet/login@v1`) and pushes both packages.
5. Check the packages on nuget.org and `dotnet nuget verify` one of them.

If a key was ever stored by mistake: revoke it on nuget.org immediately, delete the secret, and note it in the security log.
