---
name: what-waits-on-magnus
description: "Mavalonia's open items as of 2026-12-14: the nuget.org pause with the release runs to rerun, and the suppressions and rename he hasn't reviewed"
metadata:
  node_type: memory
  type: project
  originSessionId: 36672b16-179e-48ea-967c-5037e08970c0
  modified: 2026-12-14T04:22:13.804Z
---

As of 2026-12-14, 0.15.0 is released (on the shared feed; consumers told), and nothing of Mavalonia's is running.

- **nuget.org is paused, not left** (Magnus, 2026-12-12, topic b31487ed146f4a018724239fe21d2bc7): his account there
  is locked since 2026-12-10, so publish.yml's `nuget-org` job fails, and nothing waits for it. Add each such release
  run to the list in `dev_docs/releasing.md` (0.15.0's is there), and on his "unlocked" rerun them
  (`gh run rerun <run> --failed`).
- **Blank lines of a sent message** (topic 38014aa469e841f8a267505182f71c28, moved to me 2026-12-14): the editor saves
  an empty paragraph as extra blank lines, and the ForReading view collapses them. I recommended the view showing them
  between blocks by `EmptyParagraphs`' rule, released as 0.16.0. He said go to both (2026-12-14): haigent
  blank-lines-show-as-typed, then release 0.16.0 and tell cloyt-owner-rep and the Cloyt haigent
  blank-lines-in-a-message-stay-as-typed (aigent:980b54e9e1714ee5bafeb6e1cb894ca0), which has the failing fact for it.
- **Not yet reviewed by Magnus:** 7 `//review:` suppressions (`grep -rn "pragma warning disable CA[0-9]* //review" .`)
  and the rename `RenderedMarkdownView.LayOut` to `LayOutAt` (`review-naming:`). Listed on topic
  f2bc15c3195340489045e65b5ecf2361, which he closed without answering.

**Why:** both wait on Magnus; a clear loses them otherwise.
**How to apply:** delete this memory once nuget.org has every release and he has reviewed them.
