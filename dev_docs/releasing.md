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

nuget.org has kept Magnus's account locked since 2026-12-10, so the nuget.org job of every release from 0.15.0 on has
failed. Magnus paused publishing there until it's unlocked, not for good (2026-12-12).

When he says that it's unlocked, publish only the newest version there: he doesn't need the ones between (2026-12-12, in
[Compze's release checks: what they caught and what they cost](cloyt:topic?id=b31487ed146f4a018724239fe21d2bc7&entry=15)).
Find its run with `gh run list --workflow publish.yml --limit 1`, and rerun that with `gh run rerun <run> --failed`. GitHub
reruns a run for 30 days. After that, the next release publishes there by itself.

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
