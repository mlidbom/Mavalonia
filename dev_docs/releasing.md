# Releasing the package Mavalonia

The package `Mavalonia`, packed from `Mavalonia.Markdown.Controls` with `Mavalonia.Markdown` inside it, is published to
the shared Lidbom Solutions feed and nuget.org by `.github/workflows/publish.yml` when a tag such as `v0.8.0` is pushed. Its version is the tag's, by MinVer;
untagged builds are versioned as prereleases of the next one.

Publishing is Magnus's to decide: an agent pushes a version tag only on his word.

1. In `CHANGELOG.md`, move what is to be released from `## [Unreleased]` into a section `## [<version>] - <date>`. The
   publish fails without that section, whose text becomes the GitHub release's notes.
2. Commit, push, and see CI pass.
3. `git tag v<version>`, then `git push origin v<version>`.
4. When the shared feed serves the version, as `https://nuget.deskmancer.com/flatcontainer/mavalonia/index.json` shows,
   tell whoever waits for it. Don't wait for nuget.org.

The workflow builds and runs the specifications, then packs once. The shared feed and nuget.org jobs download the
same artifact. Consumers can restore as soon as the shared-feed job passes. Add the source
`https://nuget.deskmancer.com/index.json` beside nuget.org and map `Mavalonia` to both. The nuget.org job obtains
a short-lived API key, pushes the package and creates the GitHub release. The prune job removes the shared copy
once nuget.org lists and serves it.

The shared feed workflows use Mavalonia's write-enabled deploy key on `mlidbom/nuget-feed`.
Its private half is Mavalonia's Actions secret `NUGET_FEED_DEPLOY_KEY`.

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
