---
name: what-waits-on-magnus
description: "Mavalonia's open items as of 2026-12-14: the nuget.org pause with the release runs to rerun, rich-text copying of empty paragraphs, and the suppressions and rename he hasn't reviewed"
metadata:
  node_type: memory
  type: project
  originSessionId: 36672b16-179e-48ea-967c-5037e08970c0
  modified: 2026-12-14T04:22:13.804Z
---

As of 2026-12-14, 0.16.0 is released (on the shared feed; consumers told).

- **nuget.org is paused, not left** (Magnus, 2026-12-12, topic b31487ed146f4a018724239fe21d2bc7): his account there
  is locked since 2026-12-10, so publish.yml's `nuget-org` job fails, and nothing waits for it. Add each such release
  run to the list in `dev_docs/releasing.md` (0.15.0's and 0.16.0's are there), and on his "unlocked" rerun them
  (`gh run rerun <run> --failed`).
- **Rich text copied from either control loses the empty paragraphs** (topic 3a58e711adc349d58cfc8d0954f411e7, adopted
  from haigent blank-lines-show-as-typed): a `<p><br></p>` for each, about a day; I recommended the backlog. On his word,
  either add it to `dev_docs/backlog.md` or start a haigent.
- **Copying puts what is seen in plain text** (topic a26e33ed3a6b48168a4cb0d97b11981a, 2026-12-14): plain text = the
  shown text, markdown in the `Mavalonia.Markdown` format, HTML unchanged, a "Copy as markdown" menu item; source view
  unchanged. He said yes (2026-12-14): haigent copying-puts-what-is-seen-in-plain-text (aigent:2410f315680e4b0d8ed80e8542cbddbd),
  then release 0.17.0, tell cloyt-owner-rep, and tell machine-manager when the haigent ends.
- **Not yet reviewed by Magnus:** 7 `//review:` suppressions (`grep -rn "pragma warning disable CA[0-9]* //review" .`)
  and the rename `RenderedMarkdownView.LayOut` to `LayOutAt` (`review-naming:`). Listed on topic
  f2bc15c3195340489045e65b5ecf2361, which he closed without answering.

**Why:** both wait on Magnus; a clear loses them otherwise.
**How to apply:** delete this memory once nuget.org has every release and he has reviewed them.
