# MarkdownView: showing markdown to be read, and copied out of

Why: Cloyt shows messages with LiveMarkdown, which copies only the displayed text. `MarkdownView` shows them with the model the editor has, in which each
char that is shown knows the markdown it stands for, so that what is selected is copied as markdown. Agreed with Magnus, 2026-11-25. Cloyt itself is changed by other aigents:
see [using the controls in an application](using-the-controls-in-an-application.md).

## Decisions

- **One control for each message**, a drop-in for LiveMarkdown's `MarkdownRenderer`. Selection across messages comes later, once this has proved itself.
- **`RenderedMarkdownView` is what reading and editing share:** the layout, the drawing, the selecting. `MarkdownView` and `RenderedEditorView` are it. Their models, `MarkdownToRead` and `RenderedEditor`, are both a `SelectableMarkdown`.
- **A dialect decides what is markup** (`MarkdownDialect`). Editing turns off what people type without meaning to. Reading is as GitHub reads it, but for the empty paragraphs that the editor writes between blocks, as blank lines: reading shows them, so that a message looks as it did while it was written (Magnus, 2026-12-14). It parts from GitHub only where three or more blank lines are in a row. In plain text nothing is markup.
  - **The backslashes of a path on Windows are shown,** in reading and editing, though to CommonMark one before punctuation is an escape: `C:\Dev\_worktrees` was shown as `C:\Dev_worktrees`, pasted, typed or only read (Magnus agreed to it, 2026-12-23, in [Mavalonia: a backslash disappears from Windows paths such as C:\Dev\_worktrees](cloyt:topic?id=05fe85715833464787a2c4c500c880fe)). The other way, a second backslash that the editor writes, would have put that in what aigents read, and done nothing for what was written already.
    - `PathOnWindows` says what is a path, by what it starts with, and where it ends. `SeparatorsOfPathsParser` and `DelimitersAfterPathsParser` have Markdig read it, before Markdig's own parsers.
    - Only a backslash that stands alone departs from CommonMark. Two in a row are one, and a path whose first backslash is doubled was escaped by whoever wrote it, so all of it is read as CommonMark says.
    - A drive, a server, `%NAME%\` and `$env:NAME\` are written for nothing else, so they start a path in more places than `.\`, `..\` and `~\` do: `x=.\*` is more likely the regex `.*` with an escape. The colon of a drive doesn't come before a server: `C:\\my\_dir` is `C:\my_dir` with escapes.
    - `.\*` and `\\alpha\_1` are read as paths too, though they may be the regex `.*` and LaTeX's `\alpha_1`, escaped: a backslash too many is milder than one that is lost.
    - The editor writes a path as it is. A part of one, such as what is copied out of it or what is left when its start is deleted, may be read otherwise by itself, so it's written in the first of a few ways that is shown right: `FormattedText.WaysToWriteElsewhere`.
  - **YAML front matter is read only where the application turns it on** (`ReadsFrontMatter`), as GitHub reads it in
    files but not in comments, so that a chat message that starts with a `---` line keeps it as a line across the page
    (Magnus, 2026-12-20, in [Mavalonia: YAML front matter in the controls](cloyt:topic?id=f12d119f09004cf380f319e5b1109ffc)).
    Inside, it's a dialect of its own: `MarkdownDialect.WithFrontMatter`. It's shown as a block of YAML code, its `---`
    lines hidden as fences are, and edited as code is.
- **Copying puts the text that is seen on the clipboard as text,** as web pages and Word do, for the programs that know nothing of markdown, such as an IDE that a name of code is pasted into (Magnus, 2026-12-14: "The number of times I have pasted into anywhere other than the mavalonia edit box and I have been happy that what was pasted was markdown: Zero"). Beside it go the markdown, in a format of our own, so that pasting in our editor takes the markdown as it is and not the HTML converted back, and HTML for programs that take rich text. Copy as markdown (Ctrl+Shift+C) puts the markdown as the text instead, for programs that take markdown as text, such as a terminal. The same goes for the rendered view of the editor; its source view copies the markdown as text, since that's what is seen there.
  - **The text** (`TextOfASelection`): within one block, it's the chars that are selected, as they're shown: code without its backticks, a link as its text, an image as its description, a char without the backslash that escapes it, and a label of the application's in place of the link it's over. Across blocks, each block is on lines of its own, as a browser copies a page:
    - a blank line between blocks, as between paragraphs, and one more for each empty paragraph;
    - the items of a list one to a line, each after its marker as it's shown, such as `1.` or `•`, and a space, and its other lines indented as far. The list items that all of it is inside show nothing, and neither is shown before a line that is selected from its middle;
    - the rows of a table one to a line, and a tab between cells, so that a table pastes into a spreadsheet. A line break in a cell is a space;
    - a code block as its code, and quotes without their marks.
  - **The markdown** leaves out the containers that all of it is inside, except where something means nothing outside them: the title of an alert, the box of a task. It keeps the blank lines of empty paragraphs. The HTML has no space for them, as when copying from the editor.
  - **The format of the markdown is `Mavalonia.CopiedMarkdown`.** Until 0.17.0, the text was the markdown, and an empty format, `Mavalonia.Markdown`, said so. Pasting takes that as markdown still, since applications upgrade at different times. The markdown isn't the value of that format, as a Mavalonia before 0.17.0 would then paste the text as markdown; beside a format it doesn't know, it pastes the HTML.
- **A small menu that the application replaces as a whole,** rather than one that it adds items to: simpler, for the cost of making the standard items again. The application knows what else belongs in it, such as quoting into its writing box.
- **Images are loaded only by what the application gives the view to load them with.** A reply of an AI can hold an image whose URL carries what it knows to somebody else, so loading them unasked is unsafe.
- **Code is coloured off the UI thread,** once it's drawn, and drawn in the colours of code that starts the same until then, so that they stay while it's written. What it was before it was written on isn't coloured.
- **Colours change no sizes:** code is laid out without them, and then drawn in them line by line. Avalonia wraps the stretch of each colour alone, so laid out with them, long lines would be wrapped elsewhere.
- **The application can show text as links where the markdown has none** (`Links`), such as names in code, which Cloyt opens in the IDE. The markdown stays as it is, so that what is copied or quoted holds no links of the application's. They look as the markdown's links do, in the colour of links and underlined, in code too, over its colours (Magnus, 2026-11-26: "The styling that the old symbollinker java code had was fine, go with that", and "Why would code not link symbols?"). Like the colours of code, they are drawn on the lines laid out without them, so setting them, as the application learns of more names, lays out nothing and moves no line's end. Where one overlaps a link of the markdown, that of the markdown is clicked.
  - **Each can be underlined dotted rather than solid** (`TextLink.Underline`), such as the part of a name of code that Cloyt finds whole only in another worktree: in `NewOrder.Save`, `NewOrder.` dotted and `Save` solid (Magnus approved it in [Changes](cloyt:topic?id=132d0b5e1f3b4c859ccc325a58b90c45)). Links side by side keep their own underlines. Where they overlap, the last one's is drawn, as the last is the one clicked there. Over a link of the markdown, the application's underline takes the place of the markdown's.
  - **Each is found in the blocks that it's in once,** when the links or the text change (`PartsByBlock`), and so is each highlight. A frame then looks at the blocks that are drawn alone, and a move of the pointer at the block under it, whatever the length of the text and the number of links. Before, each frame and each move of the pointer found every link in every block: with 6,000 links in 1,400 blocks, 90 ms a frame and as much a move. `PlainText.PartsOf` finds the first block of a range by a binary search.
  - **Labels the same as those shown are left as they are** when the links are set again, as text with labels is read from the markdown anew, and laid out anew: 50 ms more for 400k characters.
  - **The dots are the font's underline,** at its thickness and place, with dots as long as the line is thick and gaps twice as long, so a dotted part and a solid part beside it read as one underline. Gaps as long as the dots blur into a faint solid line at 100%, and longer dots read as dashes from 150%.
- **Blocks are spaced as browsers and GitHub space them:** 1 em apart, and 1.5 em above a heading, so that markdown looks the same here as where it's read elsewhere (Magnus, 2026-12-19). At 8/14 em, a new paragraph looked almost like a line break here and like a blank line elsewhere.
- **A table that is too wide** has its narrow columns as wide as their text. The others share the rest.
- **What nobody writes doesn't fail:** what is inside one another too deep is shown as its source, and NULs as the character that replaces them.
- **Streaming is setting the markdown again.** Blocks that look the same keep their layouts, and the selection stays when the text before its end is the same.
- **A text that fits keeps its layout at other widths.** Avalonia's `TextRunCache` would make width changes faster still, for long histories. It's a preview API, and saves about 15 ms at 100 messages, so it isn't used.
- **Scrolling draws nothing anew** but what comes within 1,200 pixels of being seen.

## Not done

- Horizontal scrolling, so code and wide tables wrap.
- Selection across messages.
- Rich text on the clipboard of other systems than Windows.
- The alignment of the columns of tables.
