# Releasing the packages Mavalonia and Mavalonia.Markdown

The package `Mavalonia`, packed from `Mavalonia.Markdown.Controls` with `Mavalonia.Markdown.Editing` inside it, and the package
`Mavalonia.Markdown` are published to the shared Lidbom Solutions feed and nuget.org by `.github/workflows/publish.yml` when a tag such
as `v0.8.0` is pushed. The version of both is the tag's, by MinVer, and `Mavalonia` depends on exactly that version of
`Mavalonia.Markdown`. Untagged builds are versioned as prereleases of the next one.

A change Magnus agreed on, and a simple bug fix, are released as soon as they're merged, without asking him (Magnus,
2026-12-18). He is told of a fix on a topic.

1. On the branch, in `CHANGELOG.md`, move what is to be released from `## [Unreleased]` into a section
   `## [<version>] - <date>`. The publish fails without that section, whose text becomes the GitHub release's notes. A
   commit of its own for it on `main` would have CI run everything once more before the release.
2. Commit, push, and see CI pass on the branch.
3. Merge the branch into `main`. When that moves `main` to the commit that has passed, CI doesn't test it again. When it makes
   a new commit, see CI pass for that.
4. `git tag v<version>`, then `git push origin v<version>`. Never before CI has passed: if it then found a fault, there
   would be a tag for a version that was never published.
5. When the shared feed serves the version, as `https://nuget.compze.net/flatcontainer/mavalonia/index.json` shows,
   tell whoever waits for it. Don't wait for nuget.org.
6. See that the plugins for Rider and Visual Studio are published too, 5 to 20 minutes later:
   `gh run list --workflow editor-plugins.yml --limit 5` shows a run named `Editor plugins <version>, published`. Nobody
   else is told when it fails: see [the plugins](#the-plugins-for-rider-and-visual-studio).

The workflow doesn't run the specifications again. It looks up the CI runs of the tagged commit that a push started, and
publishes only if one has passed. It waits for one that hasn't ended. If CI failed by chance, or its run was cancelled, rerun
CI, and then the publish: `gh run rerun <run> --failed`.

The workflow packs once. The shared feed and nuget.org jobs download the same artifact. Consumers can restore as soon as
the shared-feed job passes. Add the source
`https://nuget.compze.net/index.json` beside nuget.org and map `Mavalonia` and `Mavalonia.Markdown` to both. The GitHub release job then
creates the release, with the packages attached. The nuget.org job obtains a short-lived API key and pushes the
packages. Nothing waits for it, so a release goes ahead when it fails, and the failed job is rerun later with
`gh run rerun <run> --failed`.

The shared feed keeps every version: see [nuget-feed](https://github.com/mlidbom/nuget-feed). The shared-feed job
uses the feed's key, which can write to the feed's storage at Cloudflare and nothing else, from Mavalonia's Actions
secret `NUGET_FEED_KEY`.

## The plugins for Rider and Visual Studio

The plugins in `cfprojs/Mavalonia.EditorPlugins` are published with every release of the package, at the same version, and
the IDEs update them by themselves. What the IDEs do is in its
[README](../cfprojs/Mavalonia.EditorPlugins/README.md#updates).

- **The last job of `publish.yml` starts `.github/workflows/editor-plugins.yml` at the release's tag.** That's a run of its
  own: the package doesn't wait for it, and stays released when it fails.
- **The run builds both plugins and runs their specifications.** Then it puts both on the release's page on GitHub, and
  last pushes what the IDEs read to the branch `ide-plugin-updates`: `updatePlugins.xml` and `visual-studio.json`. So when
  anything fails, the IDEs keep what they have.
- **The addresses of those two files must never change,** nor may the branch be deleted. Installed plugins look there, and
  Rider takes updates of a plugin from no other address than the first.

**When the run fails:**

- **By chance,** such as when a download failed: `gh run rerun <run> --failed`.
- **Because of a fault in the plugins:** fix it on `main`, and publish the plugins alone, as below. It's no reason for
  another release of the package.

**To publish a fix in the plugins alone,** give the version of the package's last release a fourth number:

`gh workflow run editor-plugins.yml --field version=0.35.0.1 --field publish=true`

It builds what is on `main`, and the files go on the page of the release `v0.35.0`. The next one is `0.35.0.2`. The run
refuses a version that isn't higher than the published one, since the IDEs would ignore it. For the same reason, to go back
to how the plugins were, publish the old code at a higher version.

**To see what would be published,** leave out `--field publish=true`, and add `--ref <branch>` for a branch. The run then
keeps the plugins and the two files as its artifacts, and publishes nothing.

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
