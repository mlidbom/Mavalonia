---
name: what-waits-on-magnus
description: "Mavalonia's open items as of 2026-12-14: the nuget.org pause with the release runs to rerun, rich-text copying of empty paragraphs, and the suppressions and rename he hasn't reviewed"
metadata:
  node_type: memory
  type: project
  originSessionId: 36672b16-179e-48ea-967c-5037e08970c0
  modified: 2026-12-14T04:22:13.804Z
---

As of 2026-12-14, 0.18.0 is released (on the shared feed; consumers told).

- **nuget.org is paused, not left** (Magnus, 2026-12-12, topic b31487ed146f4a018724239fe21d2bc7): his account there
  is locked since 2026-12-10, so publish.yml's `nuget-org` job fails, and nothing waits for it. Add each such release
  run to the list in `dev_docs/releasing.md` (0.15.0 to 0.18.0 are there), and on his "unlocked" rerun them
  (`gh run rerun <run> --failed`).
- **Rich text copied from either control loses the empty paragraphs** (topic 3a58e711adc349d58cfc8d0954f411e7, adopted
  from haigent blank-lines-show-as-typed): a `<p><br></p>` for each, about a day; I recommended the backlog. On his word,
  either add it to `dev_docs/backlog.md` or start a haigent.
- **Dotted `TextLink` underlines for Cloyt's code links** (asked by Codex haigent adopt-loynks-0-3,
  aigent:0b2675d167ab8fc4901e8f8d48786128, 2026-12-18; Magnus approved the display on topic 132d0b5e1f3b4c859ccc325a58b90c45):
  pow a-text-link-can-be-underlined-dotted (2fe7823453d133a48d3cc43a4fc809e4). Its haigent sends adopt-loynks-0-3 a trial
  package under %TEMP%. Magnus said go to release 0.19.0 once merged (topic cec20d2c49464d878b295a31f029c8b5). Tell machine-manager when it ends.
- **Drawing thousands of links stalls the UI** (adopt-loynks-0-3's finding on 0.18.0, 2026-12-18: 161-284 ms stalls,
  DocumentLayout.Draw maps every link via PlainText.PartsOf on each draw). Brief written at
  C:\Dev\AgentTMP\aigent_mavalonia-owner-rep_aefb5063\mavalonia-owner-rep\drawing-many-links-stays-fast.md; start it
  once Peers is back and machine-manager gives a place, then answer adopt-loynks-0-3. Release needs Magnus's word.
- **Not yet reviewed by Magnus:** 7 `//review:` suppressions (`grep -rn "pragma warning disable CA[0-9]* //review" .`)
  and the rename `RenderedMarkdownView.LayOut` to `LayOutAt` (`review-naming:`). Listed on topic
  f2bc15c3195340489045e65b5ecf2361, which he closed without answering.

**Why:** both wait on Magnus; a clear loses them otherwise.
**How to apply:** delete this memory once nuget.org has every release and he has reviewed them.
