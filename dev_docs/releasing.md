# Releasing the package Mavalonia

The package `Mavalonia`, packed from `Mavalonia.Markdown.Controls` with `Mavalonia.Markdown` inside it, is published to
the shared Lidbom Solutions feed and nuget.org by `.github/workflows/publish.yml` when a tag such as `v0.8.0` is pushed. Its version is the tag's, by MinVer;
untagged builds are versioned as prereleases of the next one.

A change Magnus agreed on, and a simple bug fix, are released as soon as they're merged, without asking him (Magnus,
2026-12-18). He is told of a fix on a topic.

1. In `CHANGELOG.md`, move what is to be released from `## [Unreleased]` into a section `## [<version>] - <date>`. The
   publish fails without that section, whose text becomes the GitHub release's notes.
2. Commit, push, and see CI pass.
3. `git tag v<version>`, then `git push origin v<version>`.
4. When the shared feed serves the version, as `https://nuget.compze.net/flatcontainer/mavalonia/index.json` shows,
   tell whoever waits for it. Don't wait for nuget.org.

The workflow builds and runs the specifications, then packs once. The shared feed and nuget.org jobs download the
same artifact. Consumers can restore as soon as the shared-feed job passes. Add the source
`https://nuget.compze.net/index.json` beside nuget.org and map `Mavalonia` to both. The GitHub release job then
creates the release, with the package attached. The nuget.org job obtains a short-lived API key and pushes the
package. Nothing waits for it, so a release goes ahead when it fails, and the failed job is rerun later with
`gh run rerun <run> --failed`.

The shared feed deletes old versions daily, and keeps at least each package's newest 3: see
[nuget-feed](https://github.com/mlidbom/nuget-feed). The shared-feed job uses the feed's key, which can
write to the feed's storage at Cloudflare and nothing else, from Mavalonia's Actions secret `NUGET_FEED_KEY`.

## While nuget.org keeps the account locked

nuget.org has kept Magnus's account locked since 2026-12-10, so the nuget.org job fails. Magnus paused publishing there
until it's unlocked, not for good (2026-12-12). Each release whose nuget.org job failed is listed here, to rerun on his
word that the account is unlocked:

- 0.15.0, 2026-12-14: `gh run rerun 49211210532 --failed`
- 0.16.0, 2026-12-14: `gh run rerun 49250058202 --failed`
- 0.17.0, 2026-12-14: `gh run rerun 49258799633 --failed`
- 0.18.0, 2026-12-14: `gh run rerun 49273294526 --failed`
- 0.19.0, 2026-12-18: `gh run rerun 50258256707 --failed`
- 0.19.1, 2026-12-18: `gh run rerun 50264148656 --failed`
- 0.20.0, 2026-12-18: `gh run rerun 50266937390 --failed`
- 0.20.1, 2026-12-18: `gh run rerun 50274749541 --failed`
- 0.21.0, 2026-12-19: `gh run rerun 50462721336 --failed`
- 0.21.1, 2026-12-20: `gh run rerun 50664931673 --failed`
- 0.22.0, 2026-12-20: `gh run rerun 50678238387 --failed`
- 0.23.0, 2026-12-20: `gh run rerun 50679125787 --failed`
- 0.24.0, 2026-12-20: `gh run rerun 50680386665 --failed`
- 0.25.0, 2026-12-20: `gh run rerun 50684836261 --failed`
- 0.26.0, 2026-12-21: `gh run rerun 50767945983 --failed`
- 0.26.1, 2026-12-22: `gh run rerun 51074896821 --failed`
- 0.26.2, 2026-12-22: `gh run rerun 51079655051 --failed`
- 0.27.0, 2026-12-23: `gh run rerun 51226027870 --failed`
- 0.28.0, 2026-12-23: `gh run rerun 51316231574 --failed`
- 0.29.0, 2026-12-24: `gh run rerun 51463020106 --failed`
- 0.29.1, 2026-12-24: `gh run rerun 51468877024 --failed`

## Trusted Publishing

For nuget.org, no API key is stored. GitHub gives the workflow a signed token that says which repository and workflow file it
is. nuget.org checks that against a policy of Magnus's account, and gives the workflow an API key that is good for one
hour. The policy, under Trusted Publishing on nuget.org:

| Field | Value |
| --- | --- |
| Package owner | MagnusLidbom |
| Repository owner | mlidbom |
| Repository | Mavalonia |
| Workflow file | publish.yml |
| Environment | (none) |

Renaming the workflow file or the repository stops publishing until the policy is changed to match.
