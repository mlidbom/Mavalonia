---
name: what-waits-on-magnus
description: "Mavalonia's open items as of 2026-12-14: the nuget.org pause with the release runs to rerun, rich-text copying of empty paragraphs, and the suppressions and rename he hasn't reviewed"
metadata:
  node_type: memory
  type: project
  originSessionId: 36672b16-179e-48ea-967c-5037e08970c0
  modified: 2026-12-14T04:22:13.804Z
---

As of 2026-12-19, 0.21.0 is released (on the shared feed; consumers told), by Magnus's haigent newline-vs-blank-line-in-markdown (pow 9a28220babb341c299c07f0a8d89b4be), which also owns the open Shift+Enter question (topic 3ec0ac9776824659a66af8f053c7bf39)., 

- **nuget.org is paused, not left** (Magnus, 2026-12-12, topic b31487ed146f4a018724239fe21d2bc7): his account there
  is locked since 2026-12-10, so publish.yml's `nuget-org` job fails, and nothing waits for it. Add each such release
  run to the list in `dev_docs/releasing.md` (0.15.0 to 0.21.0 are there), and on his "unlocked" rerun them
  (`gh run rerun <run> --failed`).
- **Rich text copied from either control loses the empty paragraphs** (topic 3a58e711adc349d58cfc8d0954f411e7, adopted
  from haigent blank-lines-show-as-typed): a `<p><br></p>` for each, about a day; I recommended the backlog. On his word,
  either add it to `dev_docs/backlog.md` or start a haigent.
- **0.20.0 (a text colour per `TextLink`) is released 2026-12-18,** adopt-loynks-0-3 told. Its haigent archives its pow;
  tell machine-manager once it has.
- **Not yet reviewed by Magnus:** 7 `//review:` suppressions (`grep -rn "pragma warning disable CA[0-9]* //review" .`)
  and the rename `RenderedMarkdownView.LayOut` to `LayOutAt` (`review-naming:`). Listed on topic
  f2bc15c3195340489045e65b5ecf2361, which he closed without answering.

**Why:** both wait on Magnus; a clear loses them otherwise.
**How to apply:** delete this memory once nuget.org has every release and he has reviewed them.
