# Mavalonia

Controls for Avalonia®, for writing and reading messages in markdown, such as in an AI chat:

- **`MarkdownEditor`**, a WYSIWYG markdown editor that switches quickly between showing the markdown source and showing it rendered.
- **`MarkdownView`**, which shows markdown to be read. What a person selects in it is copied as the text that is seen, with its markdown beside it, which our editor pastes, or as markdown.

Both draw the diagrams that are described in [Mermaid](https://mermaid.js.org/intro/) in the markdown, such as class, sequence and ER diagrams, with Mermaid itself, and link each to pages on how to read and write its type.

**`MarkdownValidator`** finds the errors in a markdown text before it's stored or shown, such as a diagram that can't be drawn. It's in a package of its own, `Mavalonia.Markdown`, for programs without a user interface.

![The desktop host: the MarkdownEditor on the left, and a MarkdownView on the right showing what is written in it](https://raw.githubusercontent.com/mlidbom/Mavalonia/main/images/desktop-host.png)

The controls are in the package `Mavalonia`, on nuget.org, which has none of the versions from 0.15.0 to 0.48.0, and on the NuGet feed `https://nuget.compze.net/index.json`, which has all from 0.15.0 on. To use them in an application, see [using the controls in an application](https://github.com/mlidbom/Mavalonia/blob/main/dev_docs/using-the-controls-in-an-application.md). Why `MarkdownView` is as it is: [MarkdownView](https://github.com/mlidbom/Mavalonia/blob/main/dev_docs/markdown-view.md). What each version changed: [CHANGELOG.md](https://github.com/mlidbom/Mavalonia/blob/main/CHANGELOG.md).

The links are whole URLs, as this file is the package's page on nuget.org too.

| Project | Responsibility |
| --- | --- |
| `Mavalonia.Markdown` | What needs neither controls nor editing: reading markdown, rendering it, and finding the errors in it. It's a package of its own, without Avalonia, for programs without a UI. |
| `Mavalonia.Markdown.Editing` | Editing markdown, without controls. The package `Mavalonia` holds it. |
| `Mavalonia.Markdown.Controls` | The Avalonia controls |
| `Mavalonia.Markdown.Controls.Measurements` | Measures how fast the controls are. |
| `Mavalonia.Markdown.Editing.Comparison` | Makes the same edits in thousands of short documents with the last release and with the checkout, and prints where they differ. |
| `Mavalonia.DesktopHost` | The application in which to try the controls by hand: an editor that starts with a sample of all it does, with a bar to find text in it and with the paths in it shown as links, and beside it tabs of what is written there as it's to be read and of sample documents to copy from. Each file in `Samples/Tabs` is a tab. |
| `Mavalonia.Markdown.Specifications` | Run in parallel, without UI. Most specifications belong here. |
| `Mavalonia.Markdown.Controls.Specifications` | Use real controls in windows that exist only in memory, one specification at a time. |

## How editing works

- **The markdown text is the document.** It is an AvaloniaEdit `TextDocument`, which works without a UI, and has undo. The rendered view and the source view edit the same one, so nothing is converted when switching, and markdown that isn't edited stays as it is written.
- **The rendered view shows no markup.** Each character it shows knows the markdown it stands for (`RenderedChar.Source`).
- **An edit says what is to be shown,** then finds the least change to the markdown that shows that, and verifies it by rendering the result (`TextReplacement`). Typing a space at the end of bold text must not stop it from being bold, though `**bold **` isn't.
- **Some markup is turned off in the editor** since people type it without meaning to: headings made by underlining, and code made by indenting. Both are shown as ordinary text. What is only read is in another dialect (`MarkdownDialect`).
- **A line break that a person makes is a hard one,** written with a `\` at the end of the line, so that the viewers that follow CommonMark show it (`HardLineBreaks`). One that is pasted stays as it is, since it may be a command or a log. Both are shown as line breaks.
- **A table is made when a new block is started** after a line such as `| a | b |`, or after all the lines of one. Typing makes none: the line under a header would make it when only a part of the line is there. Tab in the last cell adds a row, and starting a new block in an empty last row leaves the table.
- **The rows and columns of a table are inserted, deleted and moved as a whole** (`RenderedEditor.Tables`), from the menu, by keys, and with the handles at the edges of the table that the pointer is over (`Rendered.Tables.TableHandlesView`). What is written of the cells is retained (`TableRearrangement`), unless cells that come beside each other would be markup together: then all of the table is written anew.
- **A fence that is typed makes a block of code at once,** and a small box asks for its language (`CodeLanguages.LanguageBox`). The box is a popup that the editor is only the logical parent of, so that its keys go to nobody else. The languages that people add to its list are the application's to save (`MarkdownEditor.AddedCodeLanguages`).
- **A fence that is typed in code ends it on an empty last line,** as the Enter key there does (`LeavingCode`). Anywhere else in the code it's code, and the fences around the code get longer (`CodeReplacement`).
- **Markup that isn't rendered is shown as source:** HTML, link definitions, and images that aren't loaded.
- **An image is shown in place of its markup where the application loads it** (`MarkdownEditor.LoadImage`), and is one character to a person who edits. In the text it's the one char that Unicode has for an object, U+FFFC, so that nothing takes its description for words, markup or line breaks. Which images are shown is a part of the dialect that the text is read as (`ShownObjects`). The markup that the caret is in is shown until the caret leaves it, so that an image can be written, and none is asked for by half an address.
- **An application can draw a link itself, such as a chip in place of its text** (`MarkdownEditor.DrawLink`). To a person who edits it's then one character, as an image is: U+FFFC in the text of its block. A search finds it by the text that the markdown has for it, which it is in the `PlainText`.
- **Front matter is code where the application turns it on** (`ReadsFrontMatter`): YAML between two `---` lines at the very start, shown and edited as a block of YAML code. It's off by default, so that a message that starts with `---` keeps its line across the page.
- **Code from a file is shown below the line that includes it,** where the application gives the files (`CodeFiles`): the line is docfx's, such as `[!code-csharp[](file.cs#region)]`. The code isn't in the document, so it's a part of the layout alone.
- **A diagram is shown in place of the code that describes it,** in the language `mermaid`. While a person writes that code, it's shown too, above the diagram, until the caret leaves it. An Edit link opens a window in which both the diagram and its source, to the left of it, can be edited: on Windows, a person adds, renames, connects and deletes what is in the diagram by clicking, dragging and typing in it. Insert diagram in the menu starts a new one from an example of its type.
- **A diff is shown side by side,** as what the code was before the change and what it is after that: code in the language `diff` (`Diffs.DiffViews`). It's a control in the text, which the layout leaves room for, so that a person can scroll it and select in either side. The left side is only as wide as the lines that are seen of it, so that the two are close to each other, unless the person has dragged what is between them (`Differences.SideBySide.VersionPair`). A switch at it shows it as it's written, to be edited, and a person who writes one sees it so until the caret leaves it.
- **Any block of code, diff or diagram opens in a window of its own,** to be read by itself, by Open at it (`CodeWindow`). An application may show that window as it likes, such as as large as the person left the last one, or have one of its own created instead.
- **Rich text is pasted as markdown** (`CopiedHtml`). What has no markdown that we render loses its looks and keeps its text, and text that looks like markup is escaped, as little as possible: what is written is verified by rendering it. Paste as text escapes the clipboard's text the same way (`MarkdownOfText.OfLines`). What is copied from an editor of code is pasted as its text, since it may be markdown. Only the clipboard of Windows is read for rich text; elsewhere its text is pasted.
- **The application can add a quote** (`MarkdownEditor.Quote`), and a person can paste one. The caret goes after it, to write what there is to say about it.
- **The application decides the keys** that start a new block and that break the line, and gets every key that the editor doesn't use, such as one that sends the message.
- **A person finds text in it with a `FindBar`,** where the application adds one. It finds in the text that the rendered view shows (`MarkdownEditor.PlainText`), or in the markdown in the source view, finds anew as the text changes, and goes to a match by selecting it. An application can search by itself too, and highlight what it finds in the markdown (`MarkdownEditor.Highlights`). Those highlights move with the edits.
- **Misspelled words are marked where the application has a spell checker** (`MarkdownEditor.SpellChecker`), and corrected from a menu. Mavalonia has no dictionary: it finds the words to check, leaving out code, paths, names and such (`SpellChecking.CheckableText`), and asks the application's `ISpellChecker` about them. A correction changes only the letters that differ, so that the word keeps its formatting.
- **The application shows links in it where the markdown has none** (`MarkdownEditor.Links`), such as the paths that it finds in the text, in both views. They move with the edits, and one whose text is changed goes away until the application finds links anew, so that a click never opens what the text no longer says.

## Working with it

- **Open `Mavalonia.slnx`:** it has everything in the repository, with the plugins for IDEs in a solution folder, `Mavalonia.EditorPlugins`.
- **Add a new sproj to two solutions:** to `Mavalonia.slnx`, and to the one in `ci` that is to build it. CI builds only those two, never `Mavalonia.slnx`:
  - `ci/Mavalonia.CI.Package.slnx` has the packages Mavalonia and Mavalonia.Markdown, their specifications, and the programs that show and measure the controls. It must build before each release of the packages, so nothing of the plugins belongs in it.
  - `ci/Mavalonia.CI.EditorPlugins.slnx` has the plugins and their specifications, but for the plugin for Rider, which Gradle builds.
  - Neither has `Mavalonia.Markdown.Editing.Comparison`: it needs the last release from the feed, and nothing is released by it.
- **Run all the specifications, also those of the plugins:** `pwsh run-the-specifications.ps1`, from any folder. Those of the package alone: `pwsh run-the-specifications.ps1 -Solution ci/Mavalonia.CI.Package.slnx`. It divides the specifications of the controls among several processes, as they run one at a time in each. `dotnet test --solution Mavalonia.slnx` runs the same, but takes minutes longer.
- **Run some classes:** `pwsh run-the-specifications.ps1 -Filter Text_shown_as_a_link` runs those whose names contain it.
- **Run one project's:** `dotnet test --project Mavalonia.Markdown.Controls.Specifications`. `dotnet test` works only from the repository's folder, where `global.json` opts it into Microsoft Testing Platform.
- **Try the controls, reloading code changes:** `dotnet watch --project Mavalonia.DesktopHost`
- **Try the controls in the real window where nobody sees it, as aigents do:** `dotnet run --project Mavalonia.DesktopHost -- --on-a-hesk --document <markdown file>`. It runs the application on a hesk, a hidden desktop of Windows, by our package [Hesks](https://github.com/mlidbom/Hesks). It prints the name of the hesk and the id of the application's process, which Windows-MCP finds the window by. The command ends when the window is closed, and the application ends when the command is ended. Without `--document`, the editor starts with its sample. `--document` works without `--on-a-hesk` too.
- **CI:** GitHub Actions builds `ci/Mavalonia.CI.Package.slnx` from a clean checkout and runs all its specifications on every push, on Windows, divided among several machines: `.github/workflows/ci.yml`. Warnings don't fail the build. It doesn't test a commit again that has passed on its branch when `main` is moved to it, and a release relies on that run too. The plugins have a workflow of their own, `.github/workflows/editor-plugins.yml`, which runs when they or the controls change.
- **See the warnings, all or of some rules:** `pwsh the-warnings-of-every-sproj.ps1 [-Rule CA2000] [-Counts]` builds every sproj anew and tells how many there are of each rule and in each sproj, then each warning. To fix a rule that `.editorconfig` turns off only until it's fixed, delete its line there and run this with `-Rule` and that rule.
- **See what a change to an edit does, such as to Backspace or a toggle of a list:** `dotnet run -c Release --project Mavalonia.Markdown.Editing.Comparison`. It gets the last release from the feed, makes the same edits with it and with the checkout, and prints each kind of difference with examples: first those where the release shows the right text and the checkout doesn't. It takes about half a minute. A difference isn't a failure: whoever made the change looks at whether it was meant to make it. CI doesn't build this program.
  - Only some sets of documents: `-- lists paragraphs`. The others are `tables`, `formats` and `paths`. They are in `DocumentSet`, for a change that needs other documents, and the edits are in `Edit`.
  - Without the differences that the change is meant to make: `-- --without <regex>`. It leaves out those that match as they are printed.
  - More examples of each kind: `-- --examples 50`.
  - In all documents of the sets, and not only in every eleventh: `-- --all`. It finds what is rare too, and takes some minutes.
- **Measure how fast the controls are:** `dotnet run -c Release --project Mavalonia.Markdown.Controls.Measurements`, with how many messages of a chat as arguments, `links` for one view of a long document with 6,000 links, `typing` for typing in an editor of such a document, and `drawn` for typing in one whose links the application draws, or none for 100 and 1,000 messages and all of those
- **Make the picture above again:** `dotnet run --project Mavalonia.DesktopHost -- --screenshot images/desktop-host.png`. It draws the window off the screen, at twice its size.
- **Check that typing, the language of new code, correcting a misspelled word, and finding with the find bar work on the real desktop:** `dotnet run --project Mavalonia.DesktopHost -- --check-typing`. The specifications run on a desktop in memory, which has no input methods. The window is off the screen and doesn't take the focus, but whoever is using the computer may still see it, such as over a film that is shown full screen: run it once, not in a loop. The exit code is 0 when it works. With `--on-a-hesk` too, nobody sees it, and it works there as well. Whether the input methods are the same there hasn't been checked.

## Specifications that use controls

- Put `[XFOnUIThread]` on them instead of `[XF]`: the constructors and the disposal then run on the UI thread too.
- They run on the desktop in memory of our package [Testalonia](https://github.com/mlidbom/Testalonia), where menus, tooltips and other popups are windows of their own, as on Windows. `IDesktop.Current` is that desktop, such as to click a control as a person can.
- `HeadlessWindow` clicks at a point of a text, types and renders frames. A rendered frame saved with `SaveForInspectionAs` ends up in `artifacts/rendered-frames`.
- `Avalonia.Headless.XUnit` is not used: it [breaks on xunit.v3 4.x](https://github.com/AvaloniaUI/Avalonia/issues/22072), which Compze.xUnitBDD needs.

Avalonia is a registered trademark of AvaloniaUI OÜ. This project is not affiliated with it.
