---
name: what-waits-on-magnus
description: "Mavalonia's open items as of 2026-12-14: the unreleased 0.15.0 and who waits for it, the label haigent, the nuget.org pause, and the suppressions and rename he hasn't reviewed"
metadata:
  node_type: memory
  type: project
  originSessionId: 36672b16-179e-48ea-967c-5037e08970c0
  modified: 2026-12-12T19:50:49.308Z
---

As of 2026-12-11, nothing of Mavalonia's is running, and `main` (69ab002) is clean and pushed.

- **0.15.0 is unreleased.** `CHANGELOG.md`'s `[Unreleased]` holds one breaking change: `MarkdownView.OpenCodeBlockRequested`
  passes an `OpenCodeBlockRequestedEventArgs` whose `CodeBlock` is the block. I recommended releasing it on topic
  f2bc15c3195340489045e65b5ecf2361; Magnus closed the topic without answering, so it goes out with the next release he
  approves. Tell cloyt-owner-rep when the shared feed serves it: Cloyt's handler changes in one line.
- **0.15.0 also has the label of a markdown link** (`TextLink.Label` over a link's whole text, `PlainText.Links`,
  `PlainText.RangeOf`), merged 2026-12-14 (90fc55e), for Cloyt's aigent chips (Magnus approved them on topic
  f1b978d93ca24ef1b11bd797459bf44a). I asked Magnus to release 0.15.0 on topic 3786a6f222e44a858bedea58894f287e.
  When the shared feed serves it, tell both cloyt-owner-rep and the Codex haigent a-topic-names-an-aigent-by-its-title
  (aigent:2192f77cdbc742f681a47eb81413f823). Tell machine-manager when haigent a-markdown-link-takes-a-label has ended.
- **nuget.org is paused, not left** (Magnus, 2026-12-12, topic b31487ed146f4a018724239fe21d2bc7): his account there
  is locked since 2026-12-10, so publish.yml's `nuget-org` job fails, and nothing waits for it. Add each such release
  run to the list in `dev_docs/releasing.md`, and on his "unlocked" rerun them (`gh run rerun <run> --failed`).
  The `github-release` job, now apart from the nuget.org one, first runs with 0.15.0: watch that run to its end.
- **Not yet reviewed by Magnus:** 7 `//review:` suppressions (`grep -rn "pragma warning disable CA[0-9]* //review" .`)
  and the rename `RenderedMarkdownView.LayOut` to `LayOutAt` (`review-naming:`). Listed on the same topic.

**Why:** both wait on Magnus; a clear loses them otherwise.
**How to apply:** delete this memory once 0.15.0 is released and he has reviewed them.
