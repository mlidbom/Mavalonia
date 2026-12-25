# MarkdownView: showing markdown to be read, and copied out of

Why: Cloyt shows messages with LiveMarkdown, which copies only the displayed text. `MarkdownView` shows them with the model the editor has, in which each
char that is shown knows the markdown it stands for, so that what is selected is copied as markdown. Agreed with Magnus, 2026-11-25. Cloyt itself is changed by other aigents:
see [using the controls in an application](using-the-controls-in-an-application.md).

## Decisions

- **One control for each message**, a drop-in for LiveMarkdown's `MarkdownRenderer`. Selection across messages comes later, once this has proved itself.
- **`RenderedMarkdownView` is what reading and editing share:** the layout, the drawing, the selecting. `MarkdownView` and `RenderedEditorView` are it. Their models, `MarkdownToRead` and `RenderedEditor`, are both a `SelectableMarkdown`.
- **A dialect decides what is markup** (`MarkdownDialect`). Editing turns off what people type without meaning to. Reading is as GitHub reads it, but for the empty lines that the editor writes between blocks, as blank lines: reading shows them, so that a message looks as it did while it was written (Magnus, 2026-12-14). It parts from GitHub only where two or more blank lines are in a row. In plain text nothing is markup.
  - **A line break that a person makes in the editor has a `\` before it** (Magnus, 2026-12-24, in [Line breaks within a paragraph: \ at the end of the line](cloyt:topic?id=3ec0ac9776824659a66af8f053c7bf39)): a bare one is a space in the viewers that follow CommonMark. Bare ones are shown as line breaks too, as GitHub shows them in comments: the few that AIs write are meant as such. What is pasted keeps its own, since a `\` at the end of a line means something in a command. `ParagraphLineBreak.CanHaveBackslash` tells where it can't be.
  - **Every line that the caret can be on is shown** (Magnus agreed to it, 2026-12-23, in [soft-linebreak-issue-finally-has-one-easy-reproduction](cloyt:topic?id=ce83389ca2c846f3b642248cc298160d)). To markdown, a blank line only ends a paragraph, so the editor used to leave the caret on lines that it didn't show: Shift+Enter between two lines did nothing that could be seen, and what was typed next went on the line above.
    - **An empty line inside a paragraph is written as a `\` alone on its line,** which is a line break in standard markdown: `TextReplacement.EmptyLinesWritten`.
    - **At the end of a paragraph with something after it, the empty line is a second blank line.** The first of an even number of blank lines after a paragraph is its empty last line: `EmptyParagraphs`. So two blank lines between paragraphs show one empty line, where they used to show none.
    - **Between blocks that need no blank line, such as a heading and the line after it, one is written** where a line there would otherwise not be shown: `BlankLinesBeside`. After Shift+Enter in a list item right before another, that makes the list a loose one, which other viewers space out more.
    - `Editing_at_random.never_leaves_the_caret_on_a_line_that_is_not_shown` checks it after thousands of random edits. Only the markup of code and of a line across the page, such as a fence, has lines of its own that aren't shown.
  - **A fence typed before text makes that text code,** up to the end of the paragraph (Magnus agreed to it, 2026-12-24, in [soft-linebreak-issue-finally-has-one-easy-reproduction](cloyt:topic?id=ce83389ca2c846f3b642248cc298160d)): `MakingACodeBlock`. To markdown, that text is the language of the code, which isn't shown, and all that follows it is code. The code is the text as it's seen, without its markup.
  - **The third dash in a row that makes a line across the page goes past it,** to the paragraph after it (Magnus agreed to it, 2026-12-24, in [Starting a hr leaves the cursor on the hr](cloyt:topic?id=b52177a645fc453e8e97171ab12a2c63)): `GoingPastAThematicBreak`. On the line, what is typed next makes text of it.
    - In a list item written with a dash, the second dash typed makes one already, `- --`, but may be the start of text such as `--verbose`. So the caret stays on it until the third.
    - `***` and `___` may be the start of text too, such as `***both***`, so only Enter goes past those.
  - **The backslashes of a path on Windows are shown,** in reading and editing, though to CommonMark one before punctuation is an escape: `C:\Dev\_worktrees` was shown as `C:\Dev_worktrees`, pasted, typed or only read (Magnus agreed to it, 2026-12-23, in [Mavalonia: a backslash disappears from Windows paths such as C:\Dev\_worktrees](cloyt:topic?id=05fe85715833464787a2c4c500c880fe)). The other way, a second backslash that the editor writes, would have put that in what aigents read, and done nothing for what was written already.
    - `PathOnWindows` says what is a path, by what it starts with, and where it ends. `SeparatorsOfPathsParser` and `DelimitersAfterPathsParser` have Markdig read it, before Markdig's own parsers.
    - Only a backslash that stands alone departs from CommonMark. Two in a row are one, and a path whose first backslash is doubled was escaped by whoever wrote it, so all of it is read as CommonMark says.
    - A drive, a server, `%NAME%\` and `$env:NAME\` are written for nothing else, so they start a path in more places than `.\`, `..\` and `~\` do: `x=.\*` is more likely the regex `.*` with an escape. The colon of a drive doesn't come before a server: `C:\\my\_dir` is `C:\my_dir` with escapes.
    - `.\*` and `\\alpha\_1` are read as paths too, though they may be the regex `.*` and LaTeX's `\alpha_1`, escaped: a backslash too many is milder than one that is lost.
    - The editor writes a path as it is. A part of one, such as what is copied out of it or what is left when its start is deleted, may be read otherwise by itself, so it's written in the first of a few ways that is shown right: `FormattedText.WaysToWriteElsewhere`. Text that becomes a path again, as when a space is typed after `in` in `inC:\Dev\\_a`, loses those escapes, so that aigents read the path as it is.
  - **YAML front matter is read only where the application turns it on** (`ReadsFrontMatter`), as GitHub reads it in
    files but not in comments, so that a chat message that starts with a `---` line keeps it as a line across the page
    (Magnus, 2026-12-20, in [Mavalonia: YAML front matter in the controls](cloyt:topic?id=f12d119f09004cf380f319e5b1109ffc)).
    Inside, it's a dialect of its own: `MarkdownDialect.WithFrontMatter`. It's shown as a block of YAML code, its `---`
    lines hidden as fences are, and edited as code is.
  - **A line that includes code is read only where the application gives the files** (`CodeFiles`), as docfx reads it
    (Magnus, 2026-12-25, in [including c# files and fragments as code blocks](cloyt:topic?id=f32a06bd45aa40ffa6ff3fa3529d6873)):
    `MarkdownDialect.WithIncludedCode`.
    - **There is no setting for the syntax.** A pattern could find the line, but not say what is meant by what follows the
      `#`, which differs between documentation tools. `DocfxCodeInclusion` and `DocfxMarkedParts` alone know docfx's
      syntax, so that another can be read beside it.
    - **In the editor, the code is a part of the layout alone** (`BlockLayout.CodeBelow`): each char that is rendered stands
      for a char of the markdown, and none of the code does. The line is always shown, so nothing moves as the caret does.
    - **In a view, the code is in place of the line** (`IncludedCodeBlock`), as the label of a link is in place of its text:
      all of its chars stand for the line, so it's selected as a whole.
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
- **A line of text may be given a greatest length, in characters** (`MaxLineLength`), as Magnus lost his way back to the start of the next line in views as wide as his windows (Magnus, 2026-12-25, in [is newlines even the way to handle my problem/need](cloyt:topic?id=a3c4080828874ef48542949464d6be4a)). It's off by default, and each application decides.
  - **All text ends at the same place,** `DocumentLayoutBuilder.RightOfText`: a line in a list or a quote is that much shorter, rather than ending further to the right.
  - **Code, images and tables go on past it,** as they're no easier to read when they're wrapped or made smaller. A column of a table is text, so its lines are no longer than others.
  - **The width of a character is that of typical text** (`TypicalText`), not that of a `0` as CSS has it: a line has room for more characters of text than zeros.
  - **The source view is left out:** AvaloniaEdit wraps all lines at the same width, those of code and tables too.
- **The box of code goes no further to the right than it needs to** (Magnus, 2026-12-25, in [code-blocks-use-only-the-space-they-need](cloyt:topic?id=1dd6a185dc4d40a29682d2c0dbb9c133)): `DocumentLayoutBuilder.EndTheBoxesOfCode`. It ends where the widest line of text does, or after its own longest line when that's further to the right. As wide as the view, it went far past text whose lines a file breaks itself.
  - **Once text wraps, that's where its lines wrap,** not where the longest of them happens to end: the boxes would move by a few pixels as text is written.
  - **Tables don't count as text here,** so a wide table makes no box wider.
  - **The pointer shows the buttons to the right of the box too:** they go on past code that is narrower than they are, and would be hidden on the way to them.
- **The room for Copy and Open is kept while they're hidden too,** above the code and to the right, so that neither the code nor the bubble of a chat message moves as the pointer comes and goes: `CodeBlockButtons.HeightNeeded` and `CodeBlockButtons.WidthNeededFor`.
  - **There is room for whatever Copy says,** "Copied" too, which is wider than "Copy".
  - **`SizesOfAButton` measures a button that is never shown,** once for each text. Avalonia measures nothing in a hidden control, so the sizes of the hidden buttons themselves stayed those of the font that they had when they were last measured.
- **A table that is too wide** has its narrow columns as wide as their text. The others share the rest.
- **What nobody writes doesn't fail:** what is inside one another too deep is shown as its source, and NULs as the character that replaces them.
- **Streaming is setting the markdown again.** Blocks that look the same keep their layouts, and the selection stays when the text before its end is the same.
- **A text that fits keeps its layout at other widths.** Avalonia's `TextRunCache` would make width changes faster still, for long histories. It's a preview API, and saves about 15 ms at 100 messages, so it isn't used.
- **Scrolling draws nothing anew** but what comes within 1,200 pixels of being seen.

## Not done

- Horizontal scrolling, so code and wide tables wrap.
- Selecting a part of the code that a line includes from a file.
- Selection across messages.
- Rich text on the clipboard of other systems than Windows.
- The alignment of the columns of tables.
