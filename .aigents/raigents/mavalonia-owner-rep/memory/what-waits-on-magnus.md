---
name: what-waits-on-magnus
description: "Mavalonia's open items as of 2026-12-11: the unreleased 0.15.0, and the suppressions and rename he hasn't reviewed"
metadata:
  node_type: memory
  type: project
  originSessionId: 36672b16-179e-48ea-967c-5037e08970c0
  modified: 2026-12-11T19:01:37.421Z
---

As of 2026-12-11, nothing of Mavalonia's is running, and `main` (69ab002) is clean and pushed.

- **0.15.0 is unreleased.** `CHANGELOG.md`'s `[Unreleased]` holds one breaking change: `MarkdownView.OpenCodeBlockRequested`
  passes an `OpenCodeBlockRequestedEventArgs` whose `CodeBlock` is the block. I recommended releasing it on topic
  f2bc15c3195340489045e65b5ecf2361; Magnus closed the topic without answering, so it goes out with the next release he
  approves. Tell cloyt-owner-rep when the shared feed serves it: Cloyt's handler changes in one line.
- **Not yet reviewed by Magnus:** 7 `//review:` suppressions (`grep -rn "pragma warning disable CA[0-9]* //review" .`)
  and the rename `RenderedMarkdownView.LayOut` to `LayOutAt` (`review-naming:`). Listed on the same topic.

**Why:** both wait on Magnus; a clear loses them otherwise.
**How to apply:** delete this memory once 0.15.0 is released and he has reviewed them.
