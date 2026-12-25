---
name: what-waits-on-magnus
description: "Mavalonia's open items: publishing to nuget.org once his account there is unlocked, and the suppressed CA rules and a rename that he hasn't reviewed"
metadata:
  node_type: memory
  type: project
  originSessionId: 36672b16-179e-48ea-967c-5037e08970c0
  modified: 2026-12-25T16:14:00.000Z
---

- **nuget.org is paused, not left** (Magnus, 2026-12-12): his account there is locked since 2026-12-10, so the
  `nuget-org` job of every release fails, and nothing waits for it. On his "unlocked", publish only the newest version
  there. `dev_docs/releasing.md` says how.
- **Not yet reviewed by Magnus:** the CA rules suppressed with a `//review:` comment, 10 as of 2026-12-25
  (`grep -rn "pragma warning disable CA[0-9]* //review" --include=*.cs .`), and the rename
  `RenderedMarkdownView.LayOut` to `RenderedMarkdownView.LayOutAt`. He closed
  [Mavalonia at latest-all, zero warnings](cloyt:topic?id=f2bc15c3195340489045e65b5ecf2361), which lists the first 7,
  without answering.

**Why:** both wait on Magnus, and a clear would lose them otherwise.
**How to apply:** delete an item once nuget.org has the newest version, or he has reviewed them.
