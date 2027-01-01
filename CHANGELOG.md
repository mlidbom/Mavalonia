# Changelog

All notable changes to the package Mavalonia are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/). Publishing a version needs a section of its own
here: see [releasing](dev_docs/releasing.md).

## [Unreleased]

## [0.57.1] - 2027-01-01

### Fixed

- **In a `MarkdownEditor`, edits of a list that is indented with tabs do the same as in one that is indented with spaces.** Until now, many put items in the wrong
  list. For example, after Enter in such a list, the items below the new one ended up inside it. It was so with Enter, Tab, Shift+Tab, Backspace, Delete and the
  buttons for lists and tasks. The editor counted a tab as a single space.
  - **Text that isn't edited keeps its tabs,** and a new or a moved line gets tabs where the lines beside it have them.
  - **Tables, quotes and code in such lists** keep their tabs too, and what is pasted there gets them.
  - **A list with tabs that is copied from inside another, pasted into another or quoted** keeps its levels.
- **Code in a list that is indented with tabs is shown.** In a list in a list, it was shown as empty, in a `MarkdownView` too.
- **In a `MarkdownEditor`, Enter in a list puts the new item right below the one before it, also when the list is further in than it has to be,** such as by four
  spaces. So far, the new bullet was further out, and a blank line could follow it. Pressing Enter once more could then make plain text of the next item.
- **In a `MarkdownEditor`, an empty line with spaces on it right before a list is no longer shown as part of that list.** The commands for lists and tasks did nothing
  there, or changed the wrong item.
- **A list with other lists in it that is pasted into an indented paragraph of a `MarkdownEditor` keeps its levels.**

## [0.57.0] - 2027-01-01

### Added

- **`MarkdownView.GetOffsetAt(point)`,** where in the markdown the caret goes when a person clicks at a point of the view to write there: for an application that
  shows a text, and puts a `MarkdownEditor` in its place once the person clicks in it. See
  [Writing where a person clicks in a `MarkdownView`](dev_docs/using-the-controls-in-an-application.md#writing-where-a-person-clicks-in-a-markdownview).
  - **It's the offset that a click at the same place in a `MarkdownEditor` puts its caret at,** and always a place in the text: beside or below it, the nearest one.
  - **It's an offset in `Markdown`,** not in `PlainText`. At the end of a bold word, it's before the `**`, so that what is typed there is bold too.
  - **What is shown as a whole has only its start and its end,** such as a diagram, an image, included code or the label of a link: it's the nearer one.

### Fixed

- **In a `MarkdownView`, a paragraph that starts with a box written as an entity,** such as `&#9744; a`, is no longer shown as a task.

## [0.56.3] - 2027-01-01

### Fixed

- **In a `MarkdownEditor`, some edits changed text that the person didn't touch.** All of these were rare:
  - **A list inside a list item became plain text,** or ended up a level too deep, when the item was outdented or its bullet was deleted. That happened in lists
    that are indented with tabs, or with different numbers of spaces. So it did with a list right after the item.
  - **Deleting a line across the page (`---`) moved the text after it into a list, or out of one:**
    - After a list, an indented paragraph became a part of the last item of the list. Now it stays below the list.
    - In a list item that starts with the line, all of the item left the list when an empty paragraph came after the line. Now only the empty paragraph does, and
      the rest stays an item.
  - **Asterisks appeared, or a backslash disappeared, beside bold, italic or struck through text that starts or ends with punctuation,** such as a bracket or the
    backslash of a path. Typing a letter over `a C:\Dev` where `C:\Dev\_a` is italic did it, and so did pasting, deleting and breaking the line there.
    - **All text stays as it is now, but its formatting can't always.** Markdown has no way to start bold text with a bracket right after a letter, nor to end it with
      one right before a letter. What is typed or pasted there becomes bold too, then. After deleting, the bracket is no longer bold, and the rest still is.
  - **A backslash disappeared when the text between it and punctuation was deleted or replaced,** such as `main` in `src\main.cs`.
- **A space typed over text in a `MarkdownEditor` could leave the caret after the next character,** so that what was typed next ended up in the wrong place. It
  happened right before bold, italic or struck through text at the start of a line.
- **Bold and the other formats did nothing in a `MarkdownEditor`** when the selected text ends with a backslash, unless that's the end of a path.
- **Edits in a long document in a `MarkdownEditor` are quicker.** In a document of 5,500 lines, Enter in ordinary text took 0.17 seconds, and takes less than a
  tenth of that now. Edits beside bold or italic text, or of lists in lists, took up to 2 seconds.
  - **Not so inside a single list item that is thousands of lines long,** or a list of thousands of items that are all written with the same number, such as `1.`.
    There, deleting the bullet of an item or outdenting it can take some seconds when it has other lists in it or after it.

## [0.56.2] - 2027-01-01

### Fixed

- **In the window for editing a diagram, a name that is undone in the source no longer comes back.** Until now, a person who renamed something in the
  diagram, and then pressed Ctrl+Z in the source beside it, got the new name again by OK, and it was put in the document.
  - **That was so in** flowcharts, state diagrams, swimlane diagrams and agent flows, for boxes and some of the arrows.

## [0.56.1] - 2027-01-01

### Fixed

- **In the window for editing a diagram, the Esc key closes a dialog that is open in the diagram first, wherever it's pressed.** That's the dialog for the name of
  a new property in JSON and YAML. Until now, Esc closed the whole window when the person had clicked in the source meanwhile, and the name was lost without a
  question. Another press closes the window.
  - **A text in the diagram that can't be used is dropped first too,** such as the coordinate `7` in a Wardley map.

## [0.56.0] - 2027-01-01

### Added

- **Insert diagram in the menu of `MarkdownEditor` has all types of diagrams that Mermaid has.** 11 are new under More types: agent flow, Cynefin framework,
  event model, fishbone diagram, JSON, railroad diagram, swimlane diagram, Wardley map, YAML, ZenUML sequence diagram, and C4 diagram in Mermaid's newer
  syntax.
  - **On Windows, a person can edit each of these examples in the diagram itself,** as far as that goes for its type: see 0.55.0.
  - **On a low screen, More types is scrolled,** with the mouse wheel, the arrows at its ends or the keys, as not all 31 types fit there.

## [0.55.0] - 2027-01-01

### Added

- **In the window for editing a diagram, 14 more types can be edited in the diagram itself,** on Windows. Until now, only their source could: swimlane diagrams,
  use case diagrams, event models, C4 diagrams in Mermaid's newer syntax, JSON, YAML, tree views, fishbone diagrams, Venn diagrams, Wardley maps, Cynefin
  frameworks, railroad diagrams, agent flows and ZenUML sequence diagrams.
  - **A person renames and adds things** by the buttons beside what is selected.
  - **Connect, above the diagram,** is for swimlane, use case and newer C4 diagrams and for Wardley maps too, and the direction for swimlane diagrams.
  - **Nothing can be deleted there** but the arrows of a swimlane diagram, nor can the text on a connection in a C4 diagram be changed. That's done in the source.
  - **Many of these types take no special characters in a label,** such as `"`, `#` and `<`. The diagram then says that it can't be written, and the person can
    correct it.
  - **Some diagrams of these types can still be edited only in the source:**
    - A railroad diagram with more in it than texts and choices between them, such as `"a" | "b"`.
    - A ZenUML diagram that has calls with a body, such as `A->B.save() { … }`, or a label with letters such as `å` for a participant.
    - A Wardley map that has a name in quotes, which one with letters such as `å` needs.
- **In a flowchart with several statements on a line,** the boxes can be renamed in the diagram too.

### Fixed

- **In the window for editing a diagram, a person can go on typing when what they type in the diagram can't be used as they click OK.** Until now, OK kept the
  keyboard focus, so that the Esc key closed the window, though the diagram says that it only ends the typing.

## [0.54.1] - 2026-12-31

### Fixed

- **In a `MarkdownEditor`, the box of an error in a diagram had a step at its lower left** when the diagram that there was before is hardly higher than the error,
  such as a flowchart of a single row. Now the error covers a diagram of which less than half would be seen. 0.53.0 had it too, but seldom, as its errors were
  shorter.
- **Three backticks typed in code in a `MarkdownEditor` made code of all the text after it,** as they ended the code before the fence that the editor had written.
  - **On an empty last line of code, they end the code now,** as a person expects who is used to writing markdown: the caret goes to a new paragraph after it, as
    with the Enter key there.
  - **Anywhere else in code, and when they're pasted, they're code like any other.** The fences around the code are longer then, so that nothing after it changes.

## [0.54.0] - 2026-12-31

### Added

- **`MarkdownValidator` finds the errors in a markdown text,** each with its line, its column and often how to correct it: for an application to refuse a text
  with a diagram that can't be drawn before it's stored or shown. It needs no UI. See
  [Finding errors in a text](dev_docs/using-the-controls-in-an-application.md#finding-errors-in-a-text).
- **The package `Mavalonia.Markdown`,** which has that, and which the package `Mavalonia` depends on. A program without a UI can reference it alone, without
  getting Avalonia.
- **All types of diagrams that Mermaid 13 has are drawn,** such as use case diagrams, which Insert diagram has too, and in flowcharts also `click`,
  `a@{ shape: ... }`, `a e1@--> b` and several statements on a line.
- **The caption of a diagram knows ten more types,** such as fishbone diagrams, Wardley maps and swimlane diagrams, with links to pages on reading and writing
  them.
- **In the window for editing a diagram, a selected item has buttons to add another beside it,** in flowcharts, mind maps, Gantt charts, kanban boards and
  timelines.

### Changed

- **Mermaid itself draws the diagrams,** so that one looks the same in the text as in the window where it's edited. Until now, a .NET library did, Mermaider.
  - **They have Mermaid's own colours and fonts,** in the light or the dark theme, rather than those of the control.
  - **Large ones are drawn much faster:** a flowchart of 120 boxes in 0.3 s rather than 2.3 s.
  - **Some that were drawn are errors now,** as Mermaid is stricter. The most common is probably a label with brackets in it that isn't in quotes: it's
    `A["Start (now)"]`, not `A[Start (now)]`.
  - **They take more memory once a diagram is shown:** about 50 MB with the most common types, rather than 4 MB.
- **An error in a diagram says where on the line it is, and usually how to write it instead,** and code in it is shown as code. The window for editing a diagram
  says the same.
- **An application with package source mapping has to map `Mavalonia.Markdown`** to the same sources as `Mavalonia`.
- **In the window for editing a diagram, Ctrl and the mouse wheel zoom only once a person has clicked Pan & zoom,** or dragged what is behind the diagram. The Esc
  key ends that first, and closes the window when it's pressed again.

### Fixed

- **In the window for editing a diagram:**
  - An arrow that is drawn or deleted there doesn't move a box into a group, or out of one.
  - In a flowchart with several statements on a line, changing one doesn't change another.
  - Text from the emoji picker of Windows, or that is dictated, is in the right order.

### Removed

- **The dependency on Microsoft.Extensions.ObjectPool.** There is a new one, on Jint.

## [0.53.0] - 2026-12-30

### Added

- **A person drags the strip between the two sides of a diff,** or of a `SideBySideDifferenceView`, to divide the width otherwise. It stays there for that one,
  until they double-click it.

### Changed

- **The left side of a diff is only as wide as the lines that are seen of it now,** rather than half, so that the two sides are as close to each other as they can
  be. It glides wider and narrower as a person scrolls. Where there's no room for the lines of both, it has half at most, unless the right one doesn't need its half.
- **The former version in a `SideBySideDifferenceView` is only as wide as its lines and its name need,** such as with a `MaxLineLength`. Where they need more than
  half, it has half, as before.
- **What is between the two sides is 28 wide,** rather than 44.
- **A side of a diff with room for its lines isn't scrolled sideways** when the other is. The wheel over it scrolls the other.

### Fixed

- **A diff isn't scrolled before it has more lines than `MaxDiffLines`.** It was about two lines too low, so one of 25 lines was scrolled already.
- **Drawing a long text with thousands of highlights is much faster,** such as a long diff: only those that are seen are looked for.

## [0.52.0] - 2026-12-30

### Added

- **Any block of code, diff or diagram opens in a window of its own,** a `CodeWindow`, to be read by itself: by Open at it, while the pointer is
  there, in both controls. There is nothing to turn on where a control is in a `Window`: see
  [Code in a window](dev_docs/using-the-controls-in-an-application.md#code-in-a-window).
  - **The lines are whole there,** a diagram is as large as it is, and a diff that is shown side by side is all over the window.
  - **It looks as the control does,** and has its links. A click on one raises `LinkClicked` of the control.
  - **`ShowCodeWindow` is for an application to show the window itself,** such as as large as a person left the last one, or where the control is in
    no `Window`.
  - **`CreateCodeWindow` is for an application that has more in the window than the code,** or shows the code in a view of its own.
- **The help of a `MarkdownEditor` says how to open code.**

### Changed

- **A `MarkdownView` in a `Window` always has an Open button at code,** and takes the room that it needs. It had one only while something handled
  `OpenCodeBlockRequested`.
- **In a `MarkdownEditor`, the switch at a diff that is shown as it's written is to the right of the code** where there's room, rather than over it, and goes
  while a person types.

### Removed

- **The event `OpenCodeBlockRequested` of `MarkdownView` and `MarkdownEditor`, and `OpenCodeBlockRequestedEventArgs`.** An application that opened a window
  of its own when it was raised no longer needs to: Mavalonia opens one. To have the application's own opened instead, derive it from `CodeWindow`, and return
  it from `CreateCodeWindow`, which gets the block that the event had.

## [0.51.1] - 2026-12-30

### Fixed

- **The name of a file above a diff that is shown side by side is the real one also when git writes it in quotes,** as it does with letters that
  ASCII doesn't have unless it's set up otherwise: `Café.md`, rather than `Caf\303\251.md`. A file with such a name that was only renamed has its
  names above it too. What an application highlights or links of the name as it's written is on the name as it's shown.

## [0.51.0] - 2026-12-30

### Added

- **A diff is shown side by side,** in both controls: code in the language `diff` or `patch`, between fences. What the code was before the change is to the
  left, and what it is after that to the right, each change connected with its place on the other side. There is nothing to turn on: see
  [Diffs](dev_docs/using-the-controls-in-an-application.md#diffs).
  - **It's scrolled when it's higher than `MaxDiffLines`,** which is 25 lines unless it's set. Its lines never wrap.
  - **A switch at it shows it as it's written, and back.** `DiffLayout` says which it starts as. To have it as before, set that to `DiffLayout.Unified`.
  - **What is selected on one side is copied as the code of that side,** without the signs.
  - **In a `MarkdownEditor`, a diff is edited as it's written:** once the switch says Unified, in the source view, and while a person writes it.
  - **`Highlights` and `Links` over a part of the code are on the sides that have it,** and a `FindBar` finds what is in it.
- **`MarkdownView.ScrollDiffsTo` and `MarkdownEditor.BringIntoView`,** for an application that searches: they scroll a diff to what is found in it.
  The latter also does what `BringTheSelectionIntoView` does, for any range of the markdown.
- **`SideBySideDifferenceView`,** a control that shows two versions of a markdown text side by side, as rendered markdown, in the same way.
- **`TextDifference`,** how one text differs from another, line by line, with the changed words of lines that replace similar ones.

### Changed

- **The lines of a diff that is shown as it's written are red and green** where they were removed and added.

## [0.50.0] - 2026-12-30

### Added

- **`DrawLink`, for an application to draw something in place of the text of a link, such as a chip,** in `MarkdownView` and in the
  rendered view of `MarkdownEditor`. Unless it's set, nothing changes. It gets a `LinkToDraw`, with where the link leads, its text and the font
  size there, and returns a `LinkDrawing`, or null for a link that is shown as its text: see
  [Drawing links](dev_docs/using-the-controls-in-an-application.md#drawing-links-drawlink).
  - `RedrawLinks` asks for all of them anew, such as when what a link leads to has got another name. It's done by itself when the theme or the font
    size changes.
  - A link that is drawn is never split over two lines, and is selected, copied, clicked and deleted as a whole. In the editor, it's one character
    to the caret and the keys.
  - `PlainText` stays as it is, so a search finds such a link by the text that the markdown has for it.
- **`MarkdownEditor.TargetOfTheLinkAt`,** where a click at a point of the editor leads, in the view that is shown, such as for a tooltip.
  `MarkdownView` had that already.

### Changed

- **`TextFormatting` has an `InlineObject`,** the image or the drawn link that a char is, in place of the parameter `Image`. The property `Image` is
  still there, and `InlineImage` is an `InlineObject` now.

### Fixed

- **A highlight over an image can be seen,** in both controls: it's drawn around the image, which hid it.
- **A link that is pasted right after an exclamation mark stays a link,** as does one that comes to be right after one as what is between them is
  deleted. It became an image, or the markup of one. An exclamation mark that is typed right before a link still makes an image of it.
- **A link that comes to be right after a backslash as what is between them is deleted stays a link.** The backslash escaped its markup, which was
  then shown.
- **What is typed after a link that was pasted is no longer a part of the link's text** where the link had to be written otherwise than it was
  copied, such as beside a path on Windows.

## [0.49.0] - 2026-12-29

### Added

- **What can be done with a table in a `MarkdownEditor` can be seen where the person is,** and rows and columns are inserted, deleted and moved without editing the
  source. Until now, a row could be added at the end, with Tab in the last cell, and nothing else.
  - **The menu in a cell** has Insert row above, Insert row below, Insert column left, Insert column right, Delete row, Delete column and
    Delete table first, in the new section `MenuOpeningEventArgs.Table`. With several rows or columns selected, it's for as many. What can't
    be in a cell isn't in the menu there: the lists, Insert table and Insert diagram.
  - **Shift+Alt+arrow key** inserts a row or a column on that side. On macOS it's Shift+Control+arrow key. The keys are
    `MarkdownEditor.InsertRowAboveGesture`, `InsertRowBelowGesture`, `InsertColumnLeftGesture` and `InsertColumnRightGesture`.
  - **While the pointer is over a table in the rendered view,** dots at its left and upper edge show where a row or a column can be inserted.
    A click on one inserts it there. The handle beside a row or above a column moves that as it's dragged.
  - **Tooltips** say what the dots and the handles do, and, once the pointer has rested on a cell for a second, which keys there are.
  - `MarkdownEditor.SelectedCells`, `InsertBesideSelectedCells`, `DeleteSelectedRows`, `DeleteSelectedColumns` and `DeleteTable` do the same for
    an application's own buttons.
- **The menu of `MarkdownEditor` has Insert table,** with a grid of squares to choose the number of columns and rows in, by the pointer or the
  arrow keys. `MarkdownEditor.InsertTable` does the same.
- **The menu of `MarkdownEditor` has Help,** which says what a person can do in the editor and how, with the keys that the application has set.
  What the caret is in, such as a table or a list, is first. `MarkdownEditor.ShowHelp` does the same, and `MenuOpeningEventArgs.Help` is the
  new section.

### Fixed

- **Making a table of a line with HTML in it no longer takes the formatting of its cells away** when the text of two cells would be markup
  together, such as a `[` in one and `](x)` in the next.
- **What is inserted or pasted right under another block is no longer read as a part of it,** such as a quote at the start of a heading that is
  right under a quote, or a table at the start of a list item that is right under text. A blank line is then written between them.
- **A table with a row that goes on in the next line is shown as its source.** That is what a backslash at the end of a row does that has no `|`
  there. Until now, some of its text was shown beside the table.

## [0.48.0] - 2026-12-29

### Added

- **`MarkdownEditor.SpellChecker`:** the editor marks misspelled words in both views, and offers to correct them, where the application gives it an
  `ISpellChecker`. Mavalonia has no spell checker or dictionary of its own.
  - Alt+Enter in a misspelled word opens a menu of up to ten suggestions, which can be chosen by their numbers, and Add to dictionary.
    The key is `MarkdownEditor.FixSpellingGesture`. The menu of the right button has the same at a misspelled word, in the new section
    `MenuOpeningEventArgs.Spelling`.
  - The word that is being typed isn't marked before the caret leaves it.
  - Code, addresses, paths, names such as `GitHub` and `Type.Member`, and what the application shows with `Links` aren't checked.
  - A corrected word stays bold, or in its link.

## [0.47.0] - 2026-12-29

### Added

- **The menu of `MarkdownEditor` has Insert diagram,** with the types of diagrams in a menu beside it. Choosing one opens the window for editing
  a diagram with a small example of that type, to change. OK puts it in the text, in a block of its own where the caret was, as one step to undo.
  Cancel leaves the text as it was. Until now, a person had to write the first lines of Mermaid themselves.
  - Class, sequence, state and ER diagrams and flowcharts are first. The 19 others that both the text and the window can draw are under More types.
  - `MenuOpeningEventArgs.Inserting` is the new section of the menu, for the application's own items.
- **An application can store what a person has changed in the window for editing a diagram, before they accept it,** and have them go on with
  that later, such as after a restart. Until now it was lost when the application ended, and the application knew nothing of it.
  - `MarkdownEditor.DiagramDrafts` has a `DiagramDraft` for each diagram that is changed and neither accepted nor discarded, and
    `MarkdownEditor.DiagramDraftsChanged` is raised when that changes.
  - `MarkdownEditor.EditDiagram` opens the window with such a draft. `DiagramDraft.Id` tells it from the others until the person decides on it.
  - That goes for a new diagram too, which the text doesn't have yet: its `DiagramDraft.OriginalSource` is null.

### Changed

- **When the window for editing a diagram was closed by somebody else than the person,** such as by an IDE, the Edit link goes on with what they
  had changed there, rather than with the diagram as it is in the document.

## [0.46.0] - 2026-12-29

### Added

- **A diagram is edited in the diagram itself too,** in the window that the Edit link in a `MarkdownEditor` opens, on Windows. There was only a
  picture of it to the right of its source. A person adds, renames, connects and deletes what is in it by clicking, dragging and typing, and
  the source follows, as the diagram follows the source. Undo and redo are the same for both.
  - It's a web page, built from [our fork](https://github.com/mlidbom/visimer) of [Visimer](https://github.com/inkeep/visimer) with
    [Mermaid](https://mermaid.js.org/intro/), and is inside the package. Microsoft Edge WebView2 Runtime shows it, which Windows 11 has. It
    loads nothing from the network.
  - When it can't be shown, or stops, the window says why in its place, and the source can still be edited.
- **`MarkdownEditor.HasDiagramEditor`,** true unless it's set. False has the picture there instead.

### Changed

- **An application on Windows with a `MarkdownEditor` must say in its manifest which versions of Windows it supports.** Without that, an
  `InvalidOperationException` is thrown when a person clicks the Edit link of a diagram, unless `MarkdownEditor.HasDiagramEditor` is false. What
  to put in the manifest is in
  [using the controls in an application](dev_docs/using-the-controls-in-an-application.md#editing-a-diagram).
- **The package depends on `Avalonia.Controls.WebView` 12.1.2,** and is 1.1 MB larger.

## [0.45.0] - 2026-12-29

### Changed

- **`MaxLineLength` limits how long each line of text is, rather than where all lines end, in both controls.** Text in lists and quotes, and in
  those inside others, has lines as long as those of a paragraph, and ends further to the right. Each level took its indentation from the
  length of its lines before, which left deep ones a word or two at a low limit.
  - No line goes past where the control ends, as before.
  - The box of a code block still ends where the widest line of text does when that's further to the right than its code, which may now be
    one in a list or a quote.

## [0.44.0] - 2026-12-29

### Added

- **`TextLink.CopiedTarget`,** what Copy link in the menu of a `MarkdownView` copies of a link that the application shows. Unless it's set,
  that is the `Target`, as before. It's for a `Target` that only the application understands: Cloyt's links to files copied an address such
  as `cloyt:code?reference=…&start=315`, and not the path. A click tells the `Target`, as before.

## [0.43.0] - 2026-12-28

### Added

- **A diagram in `MarkdownEditor` is edited in a window of its own,** with its source to the left and the diagram, which follows what is
  typed, to the right. An Edit link opens it, beside the links on how to read and write the diagram, while the pointer is there.
  - OK, or Ctrl+Enter, puts the source in the document, as one step to undo. Cancel and Escape leave the document as it was, and ask first
    when something was changed.
  - While the source is no diagram, the one before stays, faded, with the error over it.
  - When somebody else has changed the document meanwhile, the diagram is found again. What they have changed in its source is replaced only
    once the person has said so.
- **`MarkdownEditor.ShowDiagramWindow`,** for an application to show that window itself. Unless it's set, the window is a dialog of the
  window that the editor is in. An editor that is in no `Window`, such as one in a window of another program, has the link only when it's set.

### Changed

- **The rendered view of `MarkdownEditor` shows a diagram in place of the code that describes it,** as `MarkdownView` does, rather than
  below it. There is nothing to turn on.
  - The code is shown, with the diagram below it, while a person writes it, until the caret leaves it. It's also shown when no diagram can be
    drawn of it, with the error, and in the source view.
  - The caret passes a diagram in one step, and a click puts it beside the diagram. What is typed or pasted there goes in a paragraph of its
    own, before or after the diagram. Before one that starts a list item, it goes in a new item.
  - Backspace after a diagram, or Delete before it, selects it, and deletes it when pressed again.
  - `PlainText` has the code as before. A highlight over any of it is behind all of the diagram, and selecting a part of it selects all of
    the diagram.
- **A diagram that is copied or cut by itself is a diagram where it's pasted in a `MarkdownEditor`,** in both controls. It was pasted as
  text. `SelectedMarkdown` is now all of its block, with the fences, when a diagram is all that is selected, and so is what Copy as markdown
  copies. The text on the clipboard, for other programs, is still the code alone, which is also what is pasted in a block of code.
- **A click on a link in the caption of a diagram leaves the caret, and what is selected, where they are,** in both controls.

## [0.42.5] - 2026-12-28

### Fixed

- **The package's `THIRD-PARTY-NOTICES.md` names two more projects whose code is in it,** with their copyright notices:
  [beautiful-mermaid](https://github.com/lukilabs/beautiful-mermaid), which Mermaider began as a port of, and
  [mermaid-ascii](https://github.com/AlexanderGrooff/mermaid-ascii), which that has its text diagrams from. Both are under the MIT license.

## [0.42.4] - 2026-12-28

### Fixed

- **A state with others inside it, in a Mermaid state diagram, shows its text also when that is on a line of its own,** in both controls:
  `N: Another Composite` or `state "Another Composite" as N`, before `state N {`, after it or inside it. It was shown with its id, and when
  the line came after it, a second box with the text was drawn too.

## [0.42.3] - 2026-12-28

### Fixed

- **Mermaid diagrams show the label of something that is mentioned before the line with its label,** in both controls. It was drawn with
  its id, as `T` is for `A --> T` and then `T["Label later"]`. That goes for:
  - the nodes of a flowchart, whose last label and shape apply;
  - the states of a state diagram, with `B : text` or `state "text" as B`. Several descriptions of one state are shown below each other.
    A state with others inside it still shows its text only when that is on its own line: `state "text" as B {`;
  - the participants of a sequence diagram, with `participant B as Bob` or `actor B as Bob` after B's first message;
  - the blocks of a block diagram.

## [0.42.2] - 2026-12-27

### Fixed

- **Taking inline code out of a list or a quote leaves all of its text,** in the rendered view of `MarkdownEditor`. With the text of the
  code on lines of its own, a line break after the first backtick and one before the last, outdenting it deleted its first letter.
- **Backspace that takes a paragraph out of a quote leaves no `>` in it.** One stayed where a line break isn't seen, such as in a link
  with its address on the next line, which was no link any more then.
- **Outdenting, or taking out of a quote, leaves a line that is far in as text** when it would start something else at the edge, such as
  `- b` on the second line of a paragraph, which became a list. The line stays as far in as it was.
- **An image in a task is shown as an image in the rendered view of `MarkdownEditor`,** where the application loads images with
  `LoadImage`. In the paragraph with the box, it was shown as its markup, since 0.42.0. `MarkdownView` showed it.

### Changed

- **Each line of what is made a list, or taken out of one or of a quote, is written in line with it,** and stays a line. What is shown
  is the same.
  - A link with its address on the next line has that line indented: `- [a](b)` with a line break before `b` has two spaces there now.
  - The markup of an image keeps its lines, such as one with a line break in its description. It was written on one line.
  - So does inline code that starts and ends with a line break, which the list commands wrote on one line.
  - The list commands add no backslash to a line that can stay as far in as it was when they take its item out of a list, such as
    the `- b` above. They wrote `\- b`.

## [0.42.1] - 2026-12-27

### Fixed

- **What an application has attached to text stays on it when a list is made of that text,** in both views of `MarkdownEditor`. A
  `TextSegment` over a mention or a pasted image went off its text when its line was made a bulleted or numbered list or a
  task, so that the application lost it. The same goes for a `TextAnchor`, and for what is in `Highlights` and `Links`.
  - That goes for taking lines out of a list, indenting and outdenting too, for each line of a paragraph, for the lists inside
    an item, and for undo and redo. So it does where Backspace takes a marker away, as at the start of an item or a quote.
  - Each edit is still one change of the `Document`, with the same markdown and the same `Changed` event. Its
    `OffsetChangeMap` now says which text in it stays, and `TextSegmentCollection` and `GetNewOffset` go by that.
  - Text that is made bold and the like is still written anew, and so is formatted text that Enter splits or Backspace joins.
- **Punctuation typed right after a backslash is escaped by it also when a list was made of the line in between,** as it is
  without that. So is code ended after that shown with the backslashes that were typed.

## [0.42.0] - 2026-12-27

### Added

- **Tasks in the rendered view of `MarkdownEditor`.** `- [ ] a` is shown with a box, as in `MarkdownView`, where it was shown
  as it's written. A click on the box ticks it, or takes the tick away, as one undo, and leaves the caret and the selection
  where they are. In code, `RenderedEditor.ToggleTask` does it. Contributed by Raphael Nunes in
  [pull request 2](https://github.com/mlidbom/Mavalonia/pull/2).
  - A box is written as markdown is: `[ ] ` or `[x] ` at the start of a list item. It becomes one with the space after it.
  - The caret is never in or before the box. Enter in a task starts a new one that isn't ticked, and in an empty one ends the
    list. Backspace before the text takes the box away, and once more the bullet.
  - A task moved out of all lists loses its box. One that is copied with others keeps it, also as text: `• ☐ a`.
  - In `MarkdownDialect.ForEditing`, a task is a `TaskParagraph`, whose `Text` doesn't have the box. In `ForReading`, the box
    is still the first char of the text.
- **A command that makes tasks of the selected lines in `MarkdownEditor`,** or of the one that the caret is in: "Task list" in
  the menu, Ctrl+Shift+9, and `MarkdownEditor.ToggleTaskList()` for a button of the application. It works in both views.
  - An ordinary paragraph becomes an item of a bulleted list, with an empty box. An item of a list gets a box, and keeps its
    bullet or number. A task stays as it is, ticked or not.
  - When all of them are tasks already, they become ordinary paragraphs again, as with the two list commands.
  - A heading stays as it is, as markdown has no box before one.
  - `ToggleTaskListGesture` is the key, for the application to choose, null for none.
- **A key that ticks the task that the caret is in,** or takes the tick away, in both views: `MarkdownEditor.ToggleTaskGesture`.
  There is none unless the application chooses one. Where the caret is in no task, the key goes on to the application.
- **Enter at the end of an item adds a task to the list in it** when the first item of that list is a task. The new one isn't
  ticked.

### Changed

- **The lines of a long task start under one another in `MarkdownView`,** after the box, as they do in `MarkdownEditor`. All but the
  first started under the box.

### Fixed

- **The commands for lists in `MarkdownEditor` leave text as it is** in documents where they threw an exception, joined two
  paragraphs, or deleted something, such as with empty paragraphs before a line that is far in. A line that would start a
  list inside the new item, such as `- b` far in on the second line of a paragraph, stays text. Where neither can be done, the
  paragraph stays as it is.
- **In the source view of `MarkdownEditor`, the commands for lists change only the lines that are selected.** With whole lines of a
  list selected, or the caret at the start of one, they changed the paragraph above it too, or instead.
- **`MarkdownView` shows a box only where GitHub does:** at the start of a list item, before white space. `- [x](a)` was shown
  as a box without its link, and the `[x]` of `- a [x] b` as a box too.
- **An arrow between a group in a Mermaid diagram and something in that group is drawn where it's written,** in both controls: from or to
  the border of the group. It was drawn between two others, so that `A --> Group` in a composite state `Group` led to its start. That goes
  for the subgraphs of flowcharts too, and for an arrow at a subgraph that has a node of the same id in it.

## [0.41.7] - 2026-12-27

### Fixed

- **A diagram with very many arrows no longer keeps others from being drawn for more than 5 seconds,** in both controls. Drawing is
  given up after that, and said so below the code. With 30 boxes and an arrow from each to every other, it went on for a minute.

## [0.41.6] - 2026-12-27

### Fixed

- **Typing beside a link with only a space inside it, such as `[ ](x)`, no longer throws an `ArgumentOutOfRangeException`,** in a
  table in the rendered view of a `MarkdownEditor`. It did after such a link at the end of a cell, and before one at the start of
  a cell, when there was other text in the cell. Reported by Raphael Nunes with
  [pull request 2](https://github.com/mlidbom/Mavalonia/pull/2).
- **Typing before a link without a label that is defined elsewhere, such as `[][x]`, no longer throws one either.** Such a link is
  now shown as its markup, as `[](x)` is, in both controls. Nothing was shown of it.
- **A space at the start or the end of a link's label is shown in a cell too,** in both controls, as it is in other text. Typing
  after `[b ](x)` at the end of a cell deleted the space.

## [0.41.5] - 2026-12-27

### Fixed

- **Some diagrams ended the application, or kept all later diagrams from being drawn,** in both controls:
  - A number with a digit that isn't ASCII, such as the full-width `４`, threw a `MermaidRenderException`, in a pie, a treemap, and
    five other types. The error is now told below the code, with its line.
  - Two subgraphs, composite states or namespaces of the same id threw one too. They're now drawn as one box, as Mermaid does.
  - An arrow to a subgraph with a node of the subgraph's own id in it was never finished, and no other diagram was drawn until the
    application was restarted. Such a diagram is drawn now.
- **Japanese in a class or an ER diagram is no longer drawn over what is beside it,** nor is other full-width text.

## [0.41.4] - 2026-12-27

### Fixed

- **Text in a diagram fits its label or box,** in both controls. Long text touched the ends, or stuck out, as Mavalonia only
  estimated how wide it is. It's now measured in the font that it's drawn in.
  - Most diagrams get a little wider or narrower, as there is now as much room beside short text as beside long text.
  - Code in a diagram, such as the members of a class, is still estimated, and is drawn as before.

## [0.41.3] - 2026-12-27

### Fixed

- **Notes in a sequence diagram hide nothing any more,** in both controls:
  - A note before the first message no longer hides that message.
  - Of several notes in a row, all are seen, one below the other. Only the last was.
  - Frames such as `loop` and `alt` go around the notes in them, which stuck out.

## [0.41.2] - 2026-12-27

### Fixed

- **A long message in a sequence diagram is no longer cut off,** in both controls. Its participants are drawn as far apart as
  the message needs, so the diagram is wider. Diagrams with short messages look as before.

### Changed

- **The package no longer depends on Mermaider.** It holds our own version of it, in `Mermaider.dll` and `Sugiyama.dll`, and
  depends on Microsoft.Extensions.ObjectPool, which Mermaider needs. There is nothing to change in an application, unless
  it references Mermaider itself: it then gets only one of the two versions.

## [0.41.1] - 2026-12-27

### Fixed

- **An item that leaves a list inside another item leaves the empty item below it an item,** in the rendered view of a
  `MarkdownEditor`. The empty one became a part of its text.
  - So Shift+Tab, and Backspace at the start of an item, no longer make text of the marker below it.
  - And taking several items out of their list at once, such as with Ctrl+Shift+8, neither throws an
    `ArgumentOutOfRangeException` nor moves another item than those that are selected.
- **Tab in an empty item changes nothing where the item would become text,** as it would in a list inside an item without text.

## [0.41.0] - 2026-12-27

### Added

- **`MarkdownEditor.LoadImage`, to show images in the rendered view,** as `MarkdownView.LoadImage` does. Unless it's set, nothing
  changes: an image is shown as its markup, such as `![A screenshot](shot.png)`.
  - An image is shown in place of its markup once it's loaded. Where there is none to load, the markup is shown, so that a
    wrong address can be seen and corrected.
  - It's one character to the caret and the keys: one press of an arrow key passes it, one press of Backspace deletes it, and
    undo brings it back. Its description and address are edited in the source view.
  - One that is typed or pasted is shown too. While the caret is in its markup, that is shown, and the application isn't asked
    for an address that is only half-written.
  - A click on it puts the caret beside it and raises `LinkClicked` with its address. A double click selects it.
  - In `PlainText`, it's the one char U+FFFC. `PlainText` and `EffectiveDialect` change as images are loaded.
- **`InlineImage.Description`,** what the markdown describes an image as.

### Changed

- **An image that is selected looks selected,** in a `MarkdownView` too: the selection was drawn behind it, where it couldn't be
  seen. The image is seen through it, also when the `SelectionBrush` is opaque.
- **`LoadImage` is a property of `RenderedMarkdownView`,** which `MarkdownView` is one of. Code that sets it stays as it is.

### Fixed

- **Copying an image as markdown copies the definition of its address too,** where that is elsewhere in the text, as for
  `![A screenshot][shot]`, in both controls. A link had that already.
- **A double click on the right half of an image selects it,** in a `MarkdownView`. It selected what is after the image.
- **Code in a quote or a list that goes on to the next line stays whole as it leaves that,** such as by Backspace at the start of
  the quote, in a `MarkdownEditor`. The quote mark on the next line was left in the text, which made a quote of the rest.

## [0.40.2] - 2026-12-26

### Fixed

- **The type of a diagram and its links no longer hide nodes of a diagram that is wide and low,** such as a flowchart whose
  nodes are in one row, or in a few rows that are drawn small. They're over a diagram only when it's at least ten times as
  high as they are, about 210 pixels at a font size of 14. Otherwise they're beside it, or in room of their own below it.

## [0.40.1] - 2026-12-26

### Fixed

- **Both links of a diagram's type can be read and clicked in a narrow control too.** At 170 pixels, such as in the box of a
  chat beside a panel, only the type and the start of the first link were seen. Now the type and the links are on as many
  lines as it takes, below the diagram.
- **The type and the links no longer hide most of a diagram that is drawn small,** such as a row of boxes that is far wider than
  the control, so that a click on it opens it again. They're over no more than a quarter of a diagram. Otherwise they're beside
  it, or below it when there's no room there.
- **Nothing moves when they come and go there either:** the room below the diagram is kept while they're hidden. So there is
  more space than before after a diagram in a narrow control, and after a small one. Elsewhere all looks as in 0.40.0.

## [0.40.0] - 2026-12-26

### Added

- **The type of a diagram, with links to a page on how to read it and to Mermaid's page on how to write it,** in both
  controls, while the pointer is at the diagram. There is nothing to turn on.
  - In a `MarkdownView` they're above the diagram, beside the Open and Copy buttons. In a `MarkdownEditor` they're over the
    corner of the diagram. Nothing moves when they come and go.
  - They're there for code with an error too, and for use case diagrams, which can't be drawn.
  - A click on one raises `LinkClicked`, as on any link, with the address of the page as the `Target`. In an editor, a click
    with Ctrl has `Control` in the event's `KeyModifiers`, as on any link there.
  - `MarkdownView.TargetOfTheLinkAt` tells of them too, and the menu's Copy link copies their address.

### Changed

- **A `MarkdownView` that is as wide as what it shows,** such as in the bubble of a message, is at least as wide as the type,
  the links and the buttons are together, where it has a diagram and is offered the room.
- **The buttons of code with an error in its diagram** are shown while the pointer is at the error too.

### Fixed

- **The buttons of code go away when a `MarkdownView` is taken out of its window and put back at once.** They stayed until the
  pointer was over the view again.

## [0.39.1] - 2026-12-26

### Fixed

- **A `MarkdownEditor` that was written in is freed once it's released.** Its `Document` kept it in memory for as long as the
  document itself was there, by what can be undone in it: 150 to 250 KB for each editor of a short text, and up to 4 MB for
  one of 60,000 characters. Undo and redo work as before, also in an editor that is made later for the same document.

## [0.39.0] - 2026-12-26

### Added

- **A small box that asks for the language of new code, in the rendered view of a `MarkdownEditor`.** It opens beside the caret
  when a person types a fence, such as three backticks, with a list of languages below it. Before, what was typed after the
  fence became code, so a language could only be typed in the source view. There is nothing to turn on.
  - Typing finds the language by its name, its short name or the extension of its files: `cs` is C#. Enter or a click takes it.
    Enter with nothing typed, Escape or a click elsewhere leave the code without a language.
  - The list has Mermaid and the 63 languages that the controls have colours for. Enter on another word asks whether to use it
    as the language, and to add it to the list.
  - The keys pressed in the box go neither to the editor nor to the application, and the application isn't told that the editor
    loses the focus to it.
  - More about it: [The language of new code](dev_docs/using-the-controls-in-an-application.md#the-language-of-new-code-addedcodelanguages).
- **`MarkdownEditor.AddedCodeLanguages`,** the languages that people have added to the list: an `ObservableCollection<string>`.
  Set it to one of the application's own, for all its editors, to save them. Otherwise all editors share one, and what is added
  is gone when the application ends.

### Fixed

- **An underscore in the language of code is shown on its Copy button.** The button for `a_b` said `ab · Copy`.
- **Undoing a change to the fence that code starts with leaves the caret in that code,** in the rendered view of a
  `MarkdownEditor`. It went to the end of the block before it.

## [0.38.0] - 2026-12-26

### Added

- **`MarkdownEditor.OpenCodeBlockRequested`,** so that a diagram can be opened larger from an editor too. It's raised by a
  click on a diagram that there's no room for, and that is therefore drawn smaller than it is.
  - It's the counterpart of `MarkdownView.OpenCodeBlockRequested`, with the same arguments, so one method can handle both. An
    editor has no Open button on its code, as the view does.
  - The click puts the caret in the code too, as it did. Without a subscriber, that's all it does.
  - An outdated diagram, which is shown while its code can't be drawn, isn't opened.

## [0.37.0] - 2026-12-26

### Added

- **Diagrams, in both controls.** Code in the language `mermaid` is shown as the diagram that it describes: in place of the
  code in a `MarkdownView`, and below it in a `MarkdownEditor`, where it follows what is written. There is nothing to turn on.
  - Class, sequence, state and ER diagrams, flowcharts, C4 diagrams and most others that Mermaid has are drawn, in the
    colours of the theme. Use case diagrams aren't yet.
  - Code that isn't a diagram is shown as code, with the error and its line below it. So is one that takes more than 5
    seconds to draw, or is longer than 50,000 characters. They're drawn off the UI thread, so none holds up the application.
  - A diagram that is too wide is made smaller. In a `MarkdownView`, a click on it raises `OpenCodeBlockRequested`, as the
    Open button of code does.
  - It's selected as a whole, and copied as its code. It loads nothing, whatever the code says.
  - The package now depends on Avalonia.Skia, Mermaider and Svg.Controls.Skia.Avalonia, which add about 5 MB to an
    application.
  - More about it: [Diagrams](dev_docs/using-the-controls-in-an-application.md#diagrams).

## [0.36.0] - 2026-12-25

### Added

- **Code from files, in both controls, for documentation written for docfx.** A line such as
  `[!code-csharp[](Shop.cs#ordering)]` shows that region of the file, in the colours of its language: in place of the line in
  a `MarkdownView`, and below it in a `MarkdownEditor`, where the line is edited as it's written.
  - It's off until the application sets `CodeFiles`: `editor.CodeFiles = new LocalCodeFiles(folderOfTheMarkdownFile)`. That
    reads files of this machine only, and shows the code anew when a file is saved. `ICodeFiles` is for files anywhere else.
  - Regions, tags in comments such as `// <ordering>`, lines such as `#L12-L16` and whole files are read as docfx reads them.
    When there's no such file or region, that is shown instead.
  - Ctrl and a click on the code, or on its line, raise `LinkClicked` with the file and the lines as the target, such as
    `Shop.cs#L7-L12`.
  - `MarkdownDialect.WithIncludedCode` reads the lines as the controls do.
  - More about it: [Code from files](dev_docs/using-the-controls-in-an-application.md#code-from-files-codefiles).

### Changed

- **`MarkdownDialect` is a record.** Two that read the same are equal, as they were.

## [0.35.1] - 2026-12-25

### Fixed

- **A `MarkdownView` that is only as wide as its content stays as wide as it is when the pointer comes to its code and
  goes.** Over code that is narrower than Copy and Open, it grew to make room for them, and shrank as they were hidden, as
  did the bubble of a chat message that it was in. Now it always has room for them.
  - So a view with nothing but short code and short text is wider than before while the pointer is elsewhere: as wide as the
    buttons need, also while Copy says "Copied". It has room for Open only while `OpenCodeBlockRequested` has a handler.
  - The box of the code ends where it did.
- **Code no longer moves down when the pointer first comes to it after the text has been made larger.** Until then, the
  room above it was that for the buttons at the size before.

## [0.35.0] - 2026-12-25

### Added

- **`FindBar`, a control with which a person finds text in a `MarkdownEditor`.** An editor has none unless the application
  adds one: `<controls:FindBar DockPanel.Dock="Top" Editor="{Binding #Editor}" />`. Without it, Ctrl+F, F3 and Shift+F3 go
  on to the application, as before.
  - Ctrl+F opens it, with what is selected in the editor as the text to find, and Escape closes it. F3 and Shift+F3, and
    Enter and Shift+Enter in the bar, go to the next match and the previous one. `OpenGesture`, `NextMatchGesture` and
    `PreviousMatchGesture` set other keys, and `Open()`, `Close()`, `SelectNextMatch()` and `SelectPreviousMatch()` do the
    same for buttons and keys of the application.
  - It finds in the text without markup in the rendered view, and in the markdown in the source view, and finds anew as the
    text changes and as the view is switched. It says which match is selected and how many there are.
  - It highlights the matches with `MatchBrush`, in colours that suit the theme unless it's set, and leaves the
    application's own `MarkdownEditor.Highlights` as they are.
  - An application that has a `FindBar` of its own gets CS0104 [ambiguous reference] in files that import both namespaces, and needs a using alias there.
  - More about it: [Finding text](dev_docs/using-the-controls-in-an-application.md#finding-text-findbar).

### Changed

- **The box of a code block goes no further to the right than it needs to, in both controls.** It was as wide as the
  control, or as `MaxLineLength` allows text to be, however short the code and the text were. Now it ends where the widest
  line of text does, or after its own longest line when that's further to the right.
  - Where text wraps, the box ends where its lines wrap, and code that wraps has a box as wide as the control, as before.
  - Copy and Open are at the end of the box, so they're near the code in a wide `MarkdownView`. They're shown while the
    pointer is to the right of the box too.

## [0.34.0] - 2026-12-25

### Changed

- **Backspace at the start of a list item takes its bullet or number away, in the rendered view of `MarkdownEditor`.** It
  moved the item out a level, which `OutdentGesture` does, as does Enter in an empty item.
  - An empty item is removed, and the caret goes to the end of the line above.
  - The text of an item goes on the line above, as Delete at the end of that line does already.
  - The first item of a list that isn't in another item becomes a paragraph, as before.
  - A list in the item goes into the item before it, or, from the first item of a list, takes that item's place.

### Fixed

- **Delete at the end of a line before a list item leaves what is in and after that item as it is.** A list in the item, an
  empty item after it, and an item with a higher number than 1 after it could become text.

## [0.33.0] - 2026-12-25

### Changed

- **Enter at the end of a list item with a list in it adds an empty first item to that list, in the rendered view of
  `MarkdownEditor`.** It added an item after the one the caret was in, which took the list along, and the caret went into
  the first item of that list.
- **The blank line that an empty list item needs right under text goes away once the item has text.** Without it, standard
  markdown takes the item's marker for the underline of a heading. The editor wrote one already when an item was emptied or
  indented, and left it there, which other viewers may space the list out for. Undo brings it back, and a blank line that was
  there before stays.

### Fixed

- **An empty list item with a list in it is shown, in both controls:** with its bullet or number on a line of its own, which
  the caret can be on in `MarkdownEditor`. The bullet was drawn beside the first item of the list in it, and when the last
  letter of such an item was deleted, the caret jumped to the item before.
- **Enter at the start of the first item of a list in a list item adds an empty item before it.** It added a `-` to the text
  above.
- **A list item that leaves its list takes all that is in it along,** such as a list inside it. That stayed as far in as it
  was, and once the item was out of all lists, a list inside it could become text such as `- c`, or code in other viewers.
- **Text typed in an empty list item without a space after its marker, before a list in it, gets that space.**

## [0.32.0] - 2026-12-25

### Added

- **`MaxLineLength`, of `MarkdownView` and `MarkdownEditor`: about how many characters long a line of text may be,** however
  wide the control is. Long lines are hard to read, since the eye loses its way back to where the next one starts: 50 to 80
  characters is what is usually advised. It's null unless it's set, for lines as long as the control is wide, as before.
  - The lines of headings, lists and quotes end where those of paragraphs do, and so does a line across the page.
  - Code, images and tables may still be as wide as the control. A column of a table is no wider than a line of text may be.
  - It's how many characters of typical text fit, in the font and size of the control, so a larger font makes the lines
    wider, not shorter in characters.
  - In `MarkdownEditor`, it's for the rendered view. The lines of the source view are as long as the editor is wide.

## [0.31.0] - 2026-12-24

### Changed

- **Typing `---` goes past the line across the page that it makes, to the paragraph after it, in the rendered view of
  `MarkdownEditor`.** The caret stayed on the line, where what was typed next made text of it, such as `---x`. An empty
  paragraph is added where there is none after the line, and undo takes both away at once.
  - `***` and `___` leave the caret where it is, as before, since text such as `***both***` starts with them. Enter goes
    past those.
  - To write a line of text that starts with `---`, go back to the line across the page, and type the rest there.
- **Backspace in an empty paragraph right after a line across the page removes that line,** and leaves the caret in the
  paragraph. It removed the paragraph, and went onto the line, where Backspace never removed it.

### Fixed

- **Deleting what a list item starts with, such as a line across the page or a table, leaves the rest of the item in it, in
  the rendered view of `MarkdownEditor`.** What was left of the item left the list, or became a part of the item before it.

## [0.30.3] - 2026-12-24

### Fixed

- **A backslash typed at the end of a line, right before a bare line break, is shown where it's typed, in the rendered view
  of `MarkdownEditor`.** It made a hard line break of that and wasn't shown, and what was typed next went before it, so
  typing `c\d` there gave `cd\`. To write a hard line break, use Shift+Enter.
- **An escape typed right before a hard line break is one.** Typing `\*` there showed the backslash too, unlike anywhere
  else.

## [0.30.2] - 2026-12-24

### Fixed

- **Deleting all of a paragraph after a hard line break in its bold, italic or struck-through text leaves the text before
  it formatted, in the rendered view of `MarkdownEditor`.** The closing markup was lost, and the rest of it shown as text.
  Blocks that were pasted over what was deleted, such as a list or a table, ended up before that text.
- **A line break written with two spaces leaves no spaces, and has the caret after it, when all of the paragraph after it
  is deleted.**
- **Inline code with a backslash typed right before a hard line break or an escaped character is what was typed.** The
  backslash was doubled once the last backtick was typed.

## [0.30.1] - 2026-12-24

### Fixed

- **A `TextSegment` between a line break and the text typed after it survives as the line break gets its `\`, in the
  rendered view of `MarkdownEditor`.** Such as one over the placeholder of an image that an application inserted right
  after Shift+Enter: typing after it replaced all from the line break to the typed text, so the application lost track of
  the image. The same goes for a `TextAnchor`, and for what is in `Highlights` and `Links`. Now the `\` is written, and
  taken away, as a change of its own, in the same undo step, and `TextDocument.TextChanged` tells of both at once.

## [0.30.0] - 2026-12-24

### Changed

- **Shift+Enter writes a hard line break, with a `\` at the end of the line, in the rendered view of `MarkdownEditor`.** It
  wrote a bare one, which GitHub's `.md` files, VS Code's preview and most other viewers of documents show as a space, so
  that the lines ran together there. Both controls show either as a line break, as before.
  - **It has its `\` only between two lines of a paragraph.** At the end of one, the `\` would be shown, so it's written once
    something is typed after the line break, and goes away when that is deleted or becomes another block, such as a list.
  - **It's bare after a path on Windows, a URL and the first line of an alert,** which the `\` would be read as a part of, and
    before a line of only `=` or `-`, which makes a heading of the line above it.
  - **Text that is pasted keeps its line breaks as they are,** as do texts written before.

### Fixed

- **Text that is edited beside a line break written as `\` shows no `\`.** One was shown when the last line was deleted, or
  became a list item, a heading or a quote, or when inline code that started before the line break was ended after it.
- **A path on Windows typed right before such a line break is written as it is.** It was written with its backslashes
  doubled.
- **A backslash typed there has the caret after it.** What was typed next went before it.
- **A backslash at the end of a paragraph stays shown** when something is typed after a line break after it.

## [0.29.1] - 2026-12-24

### Fixed

- **Three backticks typed right before text make that text code, in the rendered view of `MarkdownEditor`.** The text
  disappeared, as markdown takes what is after a fence on its line for the language of the code, and all that followed it
  became code. Now the text up to the end of the paragraph becomes the code, as it's seen, with the caret before it, and
  what follows stays as it is.
- **`~~~` does the same, with text after it or not.** It made code of all that followed it.
- **Three backticks typed in a heading leave what follows it as it is.** In a heading without other text, all that
  followed became code.
- **Drawing code in colours no longer fails with "Visual was invalidated during the render pass".** On a busy machine, the
  colours could be worked out before the drawing that asked for them was done.

## [0.29.0] - 2026-12-24

### Fixed

- **Shift+Enter always shows the new line, with the caret on it, in the rendered view of `MarkdownEditor`.** Right before
  another line, at the end of a paragraph or list item with something after it, and before a space, the caret stayed where
  it was, and what was typed next went on the line above. Inside inline code, no line break was shown.
  - An empty line inside a paragraph is written as a `\` alone on its line, which is a line break in standard markdown: a
    blank line would end the paragraph.
  - At the end of a list item right before the next, a blank line is written between the two, so other viewers may space
    that list out more.
- **Deleting the last text on a line leaves an empty line, with the caret on it.** With a line below it, the paragraph was
  split in two, and the caret jumped to the line above. The same goes for a space typed over all of a line.
- **Pasting text that ends in a line break, undo, redo and `Quote` leave the caret on a line that is shown.**
- **Deleting from a paragraph into a quote or a list item of several lines makes all of its lines lines of the paragraph.**
  Those after the first stayed in the quote.
- **A backslash stays shown when a line break is typed right after it.**
- **Markdown copied from a paragraph up to a line break written as `\` has no backslash at its end,** which would be shown.

### Changed

- **Two blank lines between a paragraph and the block after it show an empty line, in both controls:** the empty last line
  of the paragraph. They were shown as one blank line is. Of any even number of blank lines after a paragraph, the first is
  that line, and every other one after the second an empty paragraph. In `MarkdownView`, **`PlainText` has a line break more
  for each such line,** so the ranges of `PlainText` after one, as given to `Highlights`, `Links` and `BoundsOf`, are
  further on than before. Ranges taken from the `PlainText` that the view has fit what it draws.
- **Enter on an empty line inside a paragraph makes an empty paragraph of it.**

## [0.28.0] - 2026-12-23

### Changed

- **Tab and Shift+Tab never leave `MarkdownEditor`.** In the rendered view, they moved the focus to another control where
  there was nothing to indent or outdent, such as in a paragraph or in the first item of a list. Enter after that pressed
  whatever was there, such as a button that sends. Now they do nothing there, and the focus stays in the editor.
- **Ctrl+Tab and Ctrl+Shift+Tab are the application's in the source view too,** as they were in the rendered view: the
  source view typed a tab. An application can switch its tabs with them, and where it doesn't use them, they move the focus
  to the next control and to the one before.

## [0.27.0] - 2026-12-23

### Changed

- **Every backslash of a path on Windows is shown, in both controls:** `C:\Dev\_worktrees\` was shown as `C:\Dev_worktrees\`,
  since in CommonMark a backslash before punctuation escapes it, and isn't shown. So the markdown of what is written stays
  the path as it is, and `PlainText` and what is copied as text or rich text have all of the path. Applications that find
  paths in `PlainText` find them whole.
  - A path is told by what it starts with, at the start of a word: a drive such as `C:\`, a server such as `\\server\`,
    `~\`, `.\`, `..\`, `%NAME%\` or `$env:NAME\`. A drive starts one inside a word too, but for right after a letter, a
    digit or an underscore, and a server, `%NAME%\` and `$env:NAME\` after `=` and `:` too, as in `path=C:\Dev\_worktrees`.
  - Everywhere else, as in `src\_old` and `snake\_case`, a backslash escapes punctuation as before, also in the part of a
    path after a space.
  - What follows a backslash of a path is text, so `C:\a\*.cs and D:\b\*.md` has no italics. Markup around a path ends
    after its last backslash, as in `**C:\Dev\**`, and so does the label of a link.
  - A path that is escaped, such as `C:\\Dev\\\_worktrees`, is shown as before.
- **Text pasted as text, and rich text, has its paths written as they are,** also beside text that has to be escaped.

### Fixed

- **The label of a link can end in a backslash of a path,** as in `[C:\Dev\](file:///C:/Dev/)`, and so can bold, italic and
  struck-through text. What was to end them was escaped, and shown.

## [0.26.2] - 2026-12-22

### Fixed

- **Several words can be typed in a cell of a table, in the rendered view of `MarkdownEditor`.** A space typed at the end
  of a cell was lost with the next letter: `a b` gave `ab`. The same went for words typed at the end of a line that ends
  in two spaces.
- **The caret moves on with each space typed there,** though the spaces aren't shown until there's text after them.
- **Backspace after such a space deletes the space,** not the letter before it. Spaces that only align the columns of a
  table are still neither shown nor deleted.
- **Deleting the selected last word of a cell keeps the space before it for what is typed next,** as deleting it with
  Backspace does. What was typed was joined to the word before.
- **A space typed at the end of bold text in a cell leaves the text bold.** Until the next letter was typed, its
  asterisks were shown.

## [0.26.1] - 2026-12-22

### Fixed

- **Typing or pasting over a word keeps the space beside it, in the rendered view of `MarkdownEditor`.** Over the first
  word of a paragraph, a heading, a list item, a quote, a line or a cell, and over the last word of a cell, the new text
  was joined to the next word: `Xy` typed over the `Here` of `Here the delegator` gave `Xythe delegator`. Over a first
  word that is bold, code or a link, half of its markup was left as text too, as in `Xy** the`.
- **A `-`, `#` or `1.` before a space that is there already is shown as it is typed,** such as over the first word of a
  paragraph: `-5` over `Here` shows `-5 the delegator`. It takes a space that is typed after it to make a list item or a
  heading. The same goes for a `-` that is left before a space as the `5` of `-5 the` is deleted.
- **Deleting a first word that is bold, code or a link deletes its markup with it,** and deleting the only letter of the
  first word of a paragraph leaves the caret in that paragraph, not in the one before it.

## [0.26.0] - 2026-12-21

### Added

- **Links that the application finds, in `MarkdownEditor`,** such as paths and names of code, as `MarkdownView.Links` has
  them: `MarkdownEditor.Links`, a list of `SourceLink`, each a range of the markdown of `Document` with a target, and an
  underline and a colour if it's to have its own. They're shown and clicked in both views, and raise
  `MarkdownEditor.LinkClicked` as the links written in the markdown do. They move with the edits, and one whose text is
  changed goes away until the application finds links anew, as its target was found for the text that it was. Text typed
  at either end of one leaves it. Setting `Document` takes them away.
- **The desktop host shows the paths in its editor as links,** as an application would do it.

### Changed

- **Finding where ranges of the markdown are shown is quicker in long paragraphs,** such as for thousands of `Highlights`:
  `RenderedText.IndexAt` finds a char by halving.

## [0.25.0] - 2026-12-20

### Added

- **`MarkdownView.EffectiveDialect` and `MarkdownEditor.EffectiveDialect`:** what is markup in the markdown as the
  control reads it. The view's is `Dialect`, and the editor's is `MarkdownDialect.ForEditing`, each with front matter
  where `ReadsFrontMatter` is on. `RenderedMarkdown.Of(markdown, control.EffectiveDialect)`, such as off the UI thread,
  has the same `PlainText` as the control, so an application needn't work the dialect out again.

## [0.24.0] - 2026-12-20

### Added

- **Highlights in `MarkdownEditor`, for a find bar that steps through what it finds while a person edits:**
  `MarkdownEditor.Highlights`, a list of `SourceHighlight`, each a range of the markdown of `Document` with a brush.
  They're drawn in both views, behind the selection, the last uppermost; in the rendered view, behind the text that the
  range shows, and not its markup. They move with the edits, over the text they were set over: text typed inside one
  becomes part of it, text typed at either end doesn't, and one whose text is all removed goes away, as text that is
  made bold does, which is written anew inside its markup. Setting `Document` takes them away.
- **`MarkdownEditor.PlainText`,** the text that the rendered view shows, with the front matter as it shows it where
  `ReadsFrontMatter` is on, to search in what a person sees there, also while the editor is in no window, and
  **`PlainText.SourceOf(range)`,** the markdown that a range of it is shown from, to highlight or select. In the source
  view, search `Document.Text` itself.
- **`MarkdownEditor.BringTheSelectionIntoView()`** scrolls the view that is shown as little as it takes for what is
  selected to be seen, such as a match that `Selection` has been set to.
- **The desktop host finds text in its editor:** Ctrl+F, then F3 and Shift+F3, as an application would do it.

### Changed

- **The source view of `MarkdownEditor` has no search box of its own any more,** so Ctrl+F, F3 and Shift+F3 go on to
  the application in both views, for its own find bar. AvaloniaEdit puts a search box in each of its editors, which took
  those keys in the source view, also while it was closed.

### Fixed

- **`RenderedEditor.Rendered` is of the new text when the document tells of a change made in the rendered view,** such
  as in `TextDocument.TextChanged`. Before, it was of the text before the change there, as the editor took the new
  rendering only after the document had told of it.

## [0.23.0] - 2026-12-20

### Added

- **`MarkdownDialect.WithFrontMatter` is public,** so that markdown read without a control, such as off the UI thread,
  reads front matter as a view does that reads it: `RenderedMarkdown.Of(markdown, MarkdownDialect.ForReading.WithFrontMatter)`
  has the same `PlainText` as a `MarkdownView` with `ReadsFrontMatter` on. Ranges found in it, such as the matches of a
  search, are then those of the view.

## [0.22.0] - 2026-12-20

### Added

- **YAML front matter, where the application turns it on:** `ReadsFrontMatter` on `MarkdownEditor` and `MarkdownView`,
  off by default. With it on, YAML between two `---` lines at the very start of the markdown, as skills and memories
  start with, is shown in a box as a block of YAML code is, in YAML's colours. Before, and still with it off, it was
  shown as a line across the page and a paragraph or a heading. The `---` lines aren't shown, as the fences of code
  aren't; the source view shows them.
  - **In the editor, it's edited as code is:** what is typed, pasted or deleted in it goes into the YAML as it is, Enter
    adds a line, with the document's own line breaks, and Enter on an empty last line leaves it.
  - **The document stays as it's written:** showing it changes nothing, so a file opened and saved without an edit is
    the same, byte for byte.
  - **Copied** as markdown, it's its source, `---` lines included; as rich text, a block of code.
  - **It must end** at a line of `---` or `...`. Two `---` lines with nothing between them are no front matter, as
    Markdig reads them.
  - **Why it's off by default:** a chat message that starts with a `---` line keeps it as a line across the page.
    GitHub reads front matter in files, but not in comments, likewise.

## [0.21.1] - 2026-12-20

### Fixed

- **A quote or paste in the rendered editor reports whole Windows line breaks.** In text with mixed line endings,
  the reported range could split a carriage return from its line feed. An application converting the quoted or
  pasted text and the surrounding text separately could then send two line breaks where the editor showed one.

## [0.21.0] - 2026-12-19

### Changed

- **Blocks are 1 em apart, and a heading has 1.5 em above it,** as browsers and GitHub space them, so that markdown
  looks the same in the controls as where it's read elsewhere. Before, they were 8/14 em apart, and a heading had
  12/14 em above it, so that a new paragraph looked almost like a line break here and like a blank line elsewhere. Items
  of a list stay as close as they were. A view of several paragraphs is higher than before.

## [0.20.1] - 2026-12-18

### Fixed

- **Each release has its own assembly version,** such as 0.20.1.0, the version without its prerelease part. Before, every
  assembly was 0.0.0.0, as MinVer gives only the major version, so tools that tell assemblies apart by it, such as Rider,
  could keep an older release's DLL after an upgrade.
- **An empty `MarkdownEditor` no longer lays its `Watermark` out each time it's drawn,** which the blinking caret has
  done twice a second, making a font and glyphs anew each time. It's laid out once for its text, font and colour.

## [0.20.0] - 2026-12-18

### Added

- **A `TextLink` can be drawn in a colour of its own:** `TextLink.Foreground`, a brush, such as purple for the part
  of a name of code that is found whole only elsewhere. Null, the default, is the view's `LinkForeground`. It's
  drawn so wherever the link is: in text, in inline code and in code blocks, coloured code too, with a `Label` or
  without, and over a link written in the markdown, whose colour it takes the place of. Links side by side keep their
  own colours, so in `NewOrder.Save`, `NewOrder.` can be purple and `Save` in the colour of links. Where links
  overlap, the last one's colour is drawn, as the last is the one clicked there. It doesn't follow the theme: set the
  links again in the new theme's colours when it changes. For a background behind a link, such as lavender, add a
  `TextHighlight` over its range to `Highlights`, before the highlights of a search, so that they're drawn over it.

## [0.19.1] - 2026-12-18

### Fixed

- **A view with thousands of `Links` no longer stalls the UI thread** when it's drawn, when the pointer moves over it,
  and when its links change. Each frame and each move of the pointer found every link in every block, so their cost
  grew with the links times the blocks of the whole document, also where little of it was seen. Now each link, and
  each highlight, is found in its blocks once, when they or the markdown change: a frame costs what the blocks that are
  drawn hold, and a move of the pointer what the block under it holds. Setting `Links` again with the same labels
  as before no longer reads the markdown anew and lays it all out.

## [0.19.0] - 2026-12-18

### Added

- **A `TextLink` can be underlined dotted:** `TextLink.Underline`, of the new enum `LinkUnderline`, `Solid`, the
  default, or `Dotted`, such as for the part of a name of code that is found whole only elsewhere. It's drawn so
  wherever the link is: in text, in inline code and in code blocks, with a `Label` or without, and over a link written
  in the markdown, whose underline it takes the place of. Links side by side keep their own underlines, so in
  `NewOrder.Save`, `NewOrder.` can be dotted and `Save` solid. Where links overlap, the last one's underline is drawn,
  as the last is the one clicked there. The dots are at the thickness and place of the font's underline.

## [0.18.0] - 2026-12-14

### Added

- **Named sections of the menus,** for the application to add its own items to without knowing where Mavalonia's are:
  `MenuOpeningEventArgs.Clipboard`, `Selecting`, `Formats` and `Lists`, each a `MenuSection`. An item added to one,
  such as with `menu.Clipboard.Add(quote)`, is shown at the section's end, before the separator after it, whatever
  items Mavalonia has in it or adds later. `Formats` and `Lists` are null in the menu of `MarkdownView`, which has
  none. `Items` is as before, and also has what is added to the sections.

## [0.17.0] - 2026-12-14

### Changed

- **Copying puts the text that is seen on the clipboard as text, not the markdown:** in `MarkdownView` and in the rendered
  view of `MarkdownEditor`, by Ctrl+C, the menu's Copy, `Copy()` and Cut. Pasted where markdown means nothing, such as a
  name of code into an IDE, it has no backticks, no escapes, and links as their text. Across blocks, each block is on
  lines of its own, the items of a list after their markers, such as `1.` or `•`, and the cells of a table separated by
  tabs: [Copying](dev_docs/markdown-view.md) says how in full. A `TextLink.Label` is copied as text as it's shown.

  The markdown goes beside it, in a clipboard format of its own, `Mavalonia.CopiedMarkdown`, so pasting in a
  `MarkdownEditor` pastes the markdown, as before, also what a Mavalonia before 0.17.0 copied. The rich text is as
  before, and so is the source view of the editor, which copies the markdown that is seen there.

  **It affects what other programs get of a copy,** and Paste as text of what a Mavalonia copied, which now pastes the
  text that is seen.
- **Paste as text pastes the text as it is** in the rendered view of `MarkdownEditor`, by Ctrl+Shift+V, the menu and
  `PasteText()`: what would be markup in it is escaped, as little as possible, as when rich text is pasted. Before, the
  text went into the markdown as it was, so `a*b*c` was pasted with an italic b. The source view still pastes the text
  into the markdown as it is, since what is seen there is the markdown.

### Added

- **Copy as markdown,** for programs that take markdown as text, such as a terminal: `MarkdownView.CopyAsMarkdown()` and
  `MarkdownEditor.CopyAsMarkdown()`, an item in the menus of both, after Copy (in the editor's, in its rendered view),
  and the keys `CopyAsMarkdownGesture` of both, Ctrl+Shift+C unless the application chooses others.
- `SelectableMarkdown.SelectedText`: the text that is seen of what is selected, as it's copied.

## [0.16.0] - 2026-12-14

### Changed

- `MarkdownView`, and `RenderedMarkdown.Of` with `MarkdownDialect.ForReading`, show the empty paragraphs that a
  `MarkdownEditor` writes between blocks, so that a text looks as it did while it was written, such as a message once
  it is sent. Of the blank lines between two blocks, every other one after the first is an empty paragraph, inside the
  quotes and list items whose marks are on its line. Blank lines before the first block and after the last still show
  nothing.

  **It affects texts with three or more blank lines in a row between two blocks,** which were one paragraph break, as
  on GitHub, **and their `PlainText`:** it has an empty line for each empty paragraph, so the ranges of `PlainText` after
  one, as given to `Highlights`, `Links` and `BoundsOf`, are further on than before. Ranges taken from the `PlainText`
  that the view has fit what it draws.

## [0.15.0] - 2026-12-14

### Added

- A `TextLink.Label` replaces the text of a link written in the markdown, when the `TextLink`'s range is the whole of
  that link's text: such as `[@name](aigent:id)` shown with what the aigent is named now. A click on the label tells the
  markdown's target, and copying it copies the link as it is written. A range over part of such a link, or past it, keeps
  its text, as do links with images in them. Before, every label over a link of the markdown was left out.
- `PlainText.Links`: the links written in the markdown, each a `LinkInPlainText` with the range of its whole text,
  whatever formatting is inside it, and its `Link`: the range to give a `TextLink` that labels it.
- `PlainText.RangeOf(PartOfABlock)`: where a part of a block's text, such as one of its `StretchesOfTheSameFormatting`,
  is in the plain text. It is the inverse of `PartsOf`.

### Changed

- **Breaking:** `MarkdownView.OpenCodeBlockRequested` is now an `EventHandler<OpenCodeBlockRequestedEventArgs>`, as each other event
  of the controls has an `EventArgs` class of its own. The code block is its `CodeBlock`: `(_, block) => Open(block)` becomes
  `(_, request) => Open(request.CodeBlock)`.

## [0.14.3] - 2026-12-09

### Fixed

- A `MarkdownEditor` given a `Document` while it isn't in a window is no longer kept alive by that document.
  Before, an editor that was never shown again, such as one in a tab that was closed unseen, lived as long as its document.

## [0.14.2] - 2026-12-04

### Fixed

- Links now preserve backslashes in UNC paths such as `\\server\share\_archive\notes.md`
  and in relative paths starting with `.\` or `..\`. The reader also preserves these paths in image sources.

## [0.14.1] - 2026-12-03

### Fixed

- Open and Copy have opaque backgrounds and appear just above the code block.
  The reader reserves room for them so hovering leaves the code and the preceding text visible.

## [0.14.0] - 2026-12-03

### Added

- Subscribe to `MarkdownView.OpenCodeBlockRequested` to offer Open beside Copy on a code block.
  The event carries the original code and language, including when a link displays a different label.
- A derived reader can override `WidthWhenAnyIsAvailable` to show unwrapped lines inside a horizontal scroll viewer.

## [0.13.0] - 2026-12-03

### Added

- `MarkdownView` can display a literal `TextLink.Label` for an application link.
  The label wraps with the surrounding text. Clicking follows the link and copying
  the selection preserves the original Markdown. `DisplayedText` includes the labels.

## [0.12.0] - 2026-12-01

### Added
- `MenuOpening`, of `MarkdownView` and `MarkdownEditor`, raised as the menu opens, for the application to add its own
  items to it, ours being in `Items` first. Before, an application could only replace the whole menu, and couldn't
  remake the editor's check marks. It bubbles, so one handler on what the controls are in adds to all their menus.
- `MarkdownEditor.CaretRectangle`: where the caret of the view that is shown is, from the corner of the editor, such as
  to show a list of commands beside it.
- By specification, two `MarkdownEditor`s can edit one `Document`, each with a caret of its own, also while one of
  them is hidden or out of its window.

## [0.11.1] - 2026-12-01

### Fixed
- A link or an image whose markdown says it leads to a path on Windows, which starts with a drive letter, such as
  `C:\Users\someone\.claude\a.md`, leads there as written, and is copied as HTML so. Before, the backslash before
  punctuation was read as an escape and left out, as markdown has it elsewhere: that link led to
  `C:\Users\someone.claude\a.md`.

## [0.11.0] - 2026-11-28

### Added
- `MarkdownEditor.ToggleList(ListKind)`, and the keys for it, `ToggleBulletedListGesture` (Ctrl+Shift+8) and
  `ToggleNumberedListGesture` (Ctrl+Shift+7): they make each paragraph and heading that is selected,
  or that the caret is in, an item of a bulleted or a numbered list, or take them out of their lists when each is an item
  of such a list already. An item of a list of the other kind turns its whole list into one of the kind, and a
  paragraph after a list of the kind becomes its next item. The keys are those of the digits, whatever Shift and the
  digit type on the keyboard's layout, such as `(` for Shift+8 on a Swedish one.
- The menu of `MarkdownEditor` has bold, italic, code and strikethrough, and bulleted list and numbered list. Each has a
  check mark when what is selected, or what is typed next, has it, and the keys that do the same.

### Changed
- In the source view of `MarkdownEditor`, the keys for formats, such as Ctrl+B, format what is selected, as they do in
  the rendered view. With nothing selected they do nothing there, and the application gets them, since the source view
  has no format of what is typed next. Before, they did nothing in the source view.
- In `MarkdownEditor`, the caret moved with the arrow keys stops on both sides of the backticks where code in a line of
  text starts or ends: inside the code, what is typed is code; outside it, it isn't. Inside code, the caret is drawn
  wider, and at an edge over the code's background; outside, it's drawn as before, beside it. Before, it was always
  inside the code at its end, so nothing typed there could follow the code, and always outside it at its start.
  Selecting with Shift and the arrow keys, and moving the caret in `MarkdownView`, pass the backticks as before.

### Fixed
- Toggling code off with nothing selected, at the end of code in a line of text, and typing a space put the space in
  the code, where its background shows; the text after it went outside. The space now goes outside the code too.

## [0.10.1] - 2026-11-26

### Fixed
- The selection and highlights show over code in a line of text, such as `` `code` ``. Its background was drawn over
  them, so an opaque `CodeBackground` hid them. The background is now as high as the line, as the selection is.

## [0.10.0] - 2026-11-26

### Changed
- `MarkdownView` asks for no more width than what it shows needs, as a `TextBlock` does. Aligned to a side rather
  than stretched, such as in the bubble of a message, it's no wider than its widest line; its lines end where they do
  stretched. `MarkdownEditor` still takes all the width it's given.

### Removed
- `LinkClickedEventArgs.GetPosition`, which nothing used: an application shows what belongs at a click at the pointer.

## [0.9.0] - 2026-11-26

### Added
- `MarkdownView.Links`, text that the application shows as links where the markdown has none, such as the names of
  things in its code: ranges of `PlainText`, each with where it leads. They look as the markdown's links do, in the
  colour of links and underlined, in code too, and a click on one raises `LinkClicked`. The markdown, and what is copied
  of it, stay as they are. Setting them again, as the application learns of more, lays nothing out anew.
- `LinkClickedEventArgs.GetPosition`, where the link was clicked, such as to show a menu there.

## [0.8.0] - 2026-11-26

### Added
- `MarkdownEditor`, a WYSIWYG markdown editor whose document is the markdown text. It switches quickly between showing
  the markdown's source and showing it rendered (`ShowsSource`). Enter starts a paragraph and Shift+Enter breaks the
  line. Ctrl+B, Ctrl+I and Ctrl+E format what is selected. It pastes as text and as a quote, and `Quote` quotes what the
  application gives it. The `Pasted` event tells the application what each paste wrote.
- `MarkdownView`, which shows markdown to be read, as GitHub does: tables, task lists, alerts, bare URLs, strikethrough,
  and code coloured by its language. What is selected in it is copied as markdown. Setting `Markdown` again keeps what is
  selected, and lays out only what is new, for a message that is still being written. `Highlights` and `BoundsOf` let an
  application paint and scroll to what a search found. `LinkClicked` tells of a click on a link. Images are not loaded
  from any URL unless the application sets `LoadImage`.
- `RenderedMarkdown`, the text that markdown is shown as, on any thread: for searching it without drawing it.
