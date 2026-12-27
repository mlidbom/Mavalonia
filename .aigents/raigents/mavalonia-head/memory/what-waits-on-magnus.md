---
name: what-waits-on-magnus
description: "Mavalonia's open items: publishing to nuget.org and upgrading Compze.Must once his account there is unlocked, and the suppressed CA rules and a rename that he hasn't reviewed"
metadata:
  node_type: memory
  type: project
  originSessionId: 36672b16-179e-48ea-967c-5037e08970c0
  modified: 2026-12-26T19:08:00.000Z
---

- **nuget.org is paused, not left** (Magnus, 2026-12-12): his account there is locked since 2026-12-10, so the
  `nuget-org` job of every release fails, and nothing waits for it. On his "unlocked", publish only the newest version
  there. `dev_docs/releasing.md` says how.
- **Compze.Must and Compze.xUnitBDD wait for the same:** this repository takes them from nuget.org, which on 2026-12-26
  had them up to 0.15.0-alpha and 0.13.0-beta. Once it has the newest, raise both, in `Directory.Packages.props` and
  `cfprojs/Mavalonia.EditorPlugins/Directory.Packages.props`. diagram-support tried 0.23.0 and 0.18.1-beta on this machine:
  no specification had to change. It didn't try `VisualStudio.Specifications`. Until then, an assertion with Compze.Must
  0.9.2-alpha that fails on a value that holds a control takes gigabytes and hides the failure in an
  `OutOfMemoryException`, so keep controls out of what is asserted on. They needn't wait for nuget.org any more: the
  shared feed has kept every version since 2026-12-27
  ([Our package feed deletes old versions: should it stop?](cloyt:topic?id=cc1a17a5c7ba48baac7264c55200cbb1)), so
  `nuget.config` could take them from there, as it does our fork of Mermaider, `Mermaider` and `Sugiyama`.
- **Not yet reviewed by Magnus:** the CA rules suppressed with a `//review:` comment, 10 as of 2026-12-25
  (`grep -rn "pragma warning disable CA[0-9]* //review" --include=*.cs .`), and the rename
  `RenderedMarkdownView.LayOut` to `RenderedMarkdownView.LayOutAt`. He closed
  [Mavalonia at latest-all, zero warnings](cloyt:topic?id=f2bc15c3195340489045e65b5ecf2361), which lists the first 7,
  without answering.

**Why:** all of these wait on Magnus, and a clear would lose them otherwise.
**How to apply:** delete an item once nuget.org has the newest version, both Compze packages are raised, or he has reviewed them.
