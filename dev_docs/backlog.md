# Backlog

What Magnus has decided to do later, with what was worked out about it so far. An item leaves this file when it's
built, or when he drops it.

## A formatting bar above selected text in `MarkdownEditor`

Deferred by Magnus, 2026-11-27. A bar like ChatGPT's, which shows over text a person selects in the rendered view and
formats it with a click. This is the design as it stood when deferred. Nothing of it is built.

- **What's on it, left to right:**
  - **Block dropdown:** Text, Heading 1, Heading 2, Heading 3, Bulleted list, Numbered list, Task list. It shows what the
    selected blocks are, or is blank when they differ. Tasks are in a bulleted or a numbered list too, and shown as tasks.
  - **B, I, `</>` (code), ~~S~~:** each shows pressed when it's on.
  - **Link:** opens a small address box in the bar itself. Enter makes the selection a link. On a link, the box shows
    its address, with a button that removes the link.
- **When it shows:**
  - **Mouse:** when the button is released over a selection.
  - **Keyboard:** when Shift+arrows stop for a moment, about 300 ms, so that it doesn't flicker on every step.
- **When it hides:** when the selection is emptied, on typing, on Escape, when the editor loses the focus, and in the
  source view.
- **Where:** centred over the first line of the selection, inside the editor's edges, and below the selection when
  there's no room above. It floats over the text and moves nothing. It never takes the focus, so keys keep going to the
  editor.
- **Reuse:** each item calls the same `MarkdownEditor.ToggleFormat`, `MarkdownEditor.ToggleList` and
  `MarkdownEditor.ToggleTaskList` as the menu, and shows the same on and off state (`HasFormat`, `IsInAList`,
  `IsInATaskList`).
- **For applications:** `MarkdownEditor.ShowsTheFormattingBar`, true by default. False turns it off, as
  `ContextFlyout = null` turns off the menu.
- **New edits it needs:**
  - Changing a block between text and a heading of a level. No such edit exists yet; `TogglingAList` does it for lists, and
    `TogglingATaskList` for tasks.
  - Writing a link around the selection, and removing one.
- **Calls made in the design, open to change:** strikethrough is on the bar, though ChatGPT's has fewer formats; level 3
  is the deepest heading in the dropdown.
- **What it costs:** the link is about a third of the work. Its address box needs focus handling of its own, since
  nothing else on the bar takes the focus. The options were to build it all at once, or the bar first and the link as a
  step of its own.

## Rendered-view edits that change only what differs

Deferred by Magnus, 2026-12-20, as polishing for if it ever becomes annoying: "having to refresh the search for edited
text to be search does not sound too bad to me". Topic: [Mavalonia: rendered-view edits replace more text than they
change](cloyt:topic?id=9151ea0dbd044a8d9320a3cba38ad68d).

- **What is built:** the edits that move text, such as those of lists, retain it: `Changes.SourceChange` knows which
  `Changes.MarkdownPart`s are text that was there, and says so in the `OffsetChangeMap` of its one `Document.Replace`.
- **What is left:** where `Writing.InlineMarkdownWriter` writes text with its markup, as for bold, and for Enter or Backspace
  in formatted text, all of it is new to the document. So is text that becomes code or a table. Making `two` bold replaces
  `two` with `**two**`, so to the document the text `two` was removed.
- **What that costs:** a `MarkdownEditor.Highlights` entry over `two` goes away until the application searches anew
  (`Highlighting_in_the_editor.that_is_over_a_word.goes_away_as_all_of_it_is_made_bold` pins it). A
  `MarkdownEditor.Links` entry goes away in the same way (`A_link_over_text_that_is_edited.goes_away_as_it_is_made_bold`),
  until the application finds links anew. So do `TextSegment`s that an application tracks, and the caret of another
  editor of the document jumps out of the text.
- **The idea:** have the writer say which text it retains, as `Changes.MarkdownPart`s: `**`, then `two` as it was, and
  `**`. A `Writing.FormattedChar` would have to know which char of the source it was read from. How undo groups the edits
  stays as it is.

## The visual diagram editor in the looks of Mavalonia's own diagrams

Deferred by Magnus, 2026-12-28: "It is polish not needed to start with". Topic: [Make the visual diagram editor look like
the diagrams in Mavalonia](cloyt:topic?id=f575730ae891444d91a17cd189d07cfe). It needs the window that is proposed on [Edit a
Mermaid diagram visually, in a window opened from Mavalonia's editor](cloyt:topic?id=91c4db1c2508426989eae2f01970377b), which
isn't built yet.

- **What it's about:** Mermaid itself draws the diagram in that window, and Mermaider in Mavalonia. So the same diagram has
  other colours, fonts and sizes there. The trial saw it with class, sequence, state and ER diagrams.
- **The idea:** give Mermaid the colours and fonts that Mavalonia draws diagrams with, in the light and the dark theme, and
  again when the theme changes while the window is open. Give the same colours to what Visimer adds, such as its small menus
  and the marking of what is selected. Nobody has tried it.
- **Who does what:** Mavalonia says which colours and fonts, and [our fork of Visimer](https://github.com/mlidbom/visimer)
  draws with them, as Magnus decided on [What belongs in our fork of Visimer, and what in
  Mavalonia?](cloyt:topic?id=74dbae7e1d044d52a2b6d3f741e5eef2).
- **What would still differ:** where things are placed, since two programs work out the layout, and some shapes, such as the
  figure for a person in sequence diagrams and how the members of a class are lined up.
