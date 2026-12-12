# Releasing the package Mavalonia

The package `Mavalonia`, packed from `Mavalonia.Markdown.Controls` with `Mavalonia.Markdown` inside it, is published to
the shared Lidbom Solutions feed, `https://nuget.deskmancer.com/index.json`, by `.github/workflows/publish.yml` when a
tag such as `v0.8.0` is pushed. Its version is the tag's, by MinVer; untagged builds are versioned as prereleases of the
next one.

Publishing is Magnus's to decide: an aigent pushes a version tag only on his word.

1. In `CHANGELOG.md`, move what is to be released from `## [Unreleased]` into a section `## [<version>] - <date>`. The
   publish fails without that section, whose text becomes the GitHub release's notes.
2. Commit, push, and see CI pass.
3. `git tag v<version>`, then `git push origin v<version>`.
4. When the shared feed serves the version, as `https://nuget.deskmancer.com/flatcontainer/mavalonia/index.json` shows,
   tell whoever waits for it.

The workflow builds and runs the specifications, then packs once. The shared-feed job pushes the package, and passes
once consumers can restore it. The GitHub release job then creates the release, with the package attached.

The shared feed workflow uses Mavalonia's write-enabled deploy key on `mlidbom/nuget-feed`.
Its private half is Mavalonia's Actions secret `NUGET_FEED_DEPLOY_KEY`.

## Not on nuget.org

Versions up to 0.14.3 are on nuget.org too, and stay there. Magnus stopped publishing to nuget.org on 2026-12-12, after
it locked the account Mavalonia and Compze published on. The shared feed deletes old versions daily, and keeps at least
each package's newest 3: see [nuget-feed](https://github.com/mlidbom/nuget-feed).
