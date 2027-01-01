# Using the controls in an application

Written for the aigents that put them into Cloyt, and for any other application. What Cloyt has was read on 2026-11-25, in its commit 47f6efa9.

## Getting them

- Reference the package `Mavalonia`. It's on nuget.org, which has none of the versions from 0.15.0 to 0.48.0, and on the NuGet feed `https://nuget.compze.net/index.json`, which has all from 0.15.0 on, each before nuget.org does: to use that, add it as a package source beside nuget.org. With package source mapping, map `Mavalonia` and `Mavalonia.Markdown` to both. `Mavalonia` holds `Mavalonia.Markdown.Controls` and `Mavalonia.Markdown.Editing`, and depends on `Mavalonia.Markdown` of the very same version, which is a package of its own.
- **A program without a UI references `Mavalonia.Markdown` alone,** to find the errors in a text: see [Finding errors in a text](#finding-errors-in-a-text). It brings neither Avalonia nor Skia.
- In this repository, reference the project `Mavalonia.Markdown.Controls`, and `Mavalonia.Markdown.Editing` too where its types are used: the controls' reference to it is private, so that the package holds it.
- They target `net11.0` and need at least: Avalonia and Avalonia.Skia 12.1.5, Avalonia.AvaloniaEdit 12.0.0, Markdig 1.6.0, Jint 4.19.0, AngleSharp 1.11.0, TextMateSharp.Grammars 2.0.5, Svg.Controls.Skia.Avalonia 12.0.0.13, Avalonia.Controls.WebView 12.1.2. Where an application pins a lower version centrally, raise it: Cloyt has Markdig 1.1.2.
- Don't raise Svg.Controls.Skia.Avalonia above 12.0.0.13 as long as Avalonia is made for SkiaSharp 3: later versions bring SkiaSharp 4 in its place.
- **On Windows, the application needs a manifest that says which versions of it are supported,** for a person to edit a diagram: see [Editing a diagram](#editing-a-diagram).
- Any theme works. Where a brush isn't set, it's the one that the Fluent theme has, or else a fixed one.

## Showing messages: `MarkdownView`

```xml
<controls:MarkdownView Markdown="{Binding Text}" HeadingFontSizes="{...}" LinkClicked="OpenTheLink" />
```

It is as high as what it shows, and doesn't scroll itself: put it in what scrolls.

| What Cloyt does with LiveMarkdown | What to do with `MarkdownView` |
| --- | --- |
| `MarkdownRenderer { MarkdownBuilder = ... }` in `ChatMarkdown.Render` | `MarkdownView { Markdown = ... }` |
| A new renderer for each piece of a streamed message | Set `Markdown` of the same view again. What is selected then stays selected, and only what is new is laid out. |
| `LinkClick`, handled in `SessionChat` | `LinkClicked`, which bubbles. `Target` is what the markdown says: check it before opening it. |
| Resource keys for colours, in `ColoursOfTheChat` | `Foreground`, `FaintForeground`, `LinkForeground`, `CodeBackground`, `LineBrush`, `SelectionBrush` |
| Heading sizes 17.5, 14, 14 | `HeadingFontSizes = [17.5, 14]` |
| `CodeBlockColorTheme`, DarkPlus or LightPlus by the theme | Nothing: that's what it does. `ColoursCode = false` turns it off. |
| `ToPlainText` for text to search without drawing it | `RenderedMarkdown.Of(markdown, MarkdownDialect.ForReading).PlainText.Value`, on any thread |
| `ApplyTextSearch`, named highlights with priorities | `Highlights`, ranges of `PlainText` with a brush each, the uppermost last. Set them again when `Markdown` is. |
| `GetTextRangeBoundsInControl` of a match | `BoundsOf(range)` |
| Rewriting the markdown to link names, such as of code | `Links`, ranges of `PlainText` with a target each, which are drawn and clicked as the markdown's links are, in code too. Each is underlined solid, as the markdown's links are, or dotted with `Underline = LinkUnderline.Dotted`, such as for the part of a name that is found whole only elsewhere: links side by side keep their own, so in `NewOrder.Save`, `NewOrder.` can be dotted and `Save` solid. Each is drawn in `LinkForeground`, or in a colour of its own with `Foreground = brush`, which links side by side keep too. That colour doesn't follow the theme: set the links again in the new theme's colours when it changes. For a background behind a link, add a `TextHighlight` over its range to `Highlights`: it has rounded corners, and follows a `Label`. Put it before the highlights of a search, so that they're drawn over it; the selection is drawn over all highlights, and the text over the selection. Cloyt draws the part of a name found whole only in another worktree dotted, in purple on lavender. A click with Ctrl held down has `Control` in the event's `KeyModifiers`, such as to show every match rather than open one. The markdown, and the markdown that is copied of it, stay as they are. Find them on any thread in `RenderedMarkdown.Of(markdown, MarkdownDialect.ForReading)`: its `PlainText`; each block's `Text.StretchesOfTheSameFormatting`, which tell of code, with `PlainText.RangeOf` for where one is; and `PlainText.Links`, the markdown's own links, each with the range of its whole text and the `Link`, such as its `Target`. A `Label` shows other text in place of a range: of text outside the markdown's links, or of the whole text of one of them, such as `[@name](aigent:id)` shown with what it's named now, which still leads where the markdown says. It's copied as text as it's shown, and as markdown as it's written. Set them again when `Markdown` is, or when the names change: that lays out nothing, unless the labels change. Thousands of them cost little: each is found in the blocks it's in once, when they're set, and drawing and moving the pointer look at the blocks that are shown alone. |
| A control in place of a link, such as a chip | `DrawLink`: see [Drawing links](#drawing-links-drawlink) |
| `MarkdownTextBlock` for rows that aren't markdown, so that search paints them alike | `MarkdownView { Dialect = MarkdownDialect.PlainText, Markdown = ... }` |
| Images not loaded, since `ImageBasePath` isn't set | Nothing: images are shown as their descriptions, unless `LoadImage` is set. A `MarkdownEditor` has the same `LoadImage`: see [Writing messages](#writing-messages-markdowneditor). **Don't load images from any URL:** one in an AI's reply can carry what it knows to somebody else. The rich text that is copied has links to images instead of them, for the same reason. |
| Swallowing the request to bring a clicked message into view | Nothing: getting the focus scrolls nothing. Selecting by dragging or with the keyboard brings the end of the selection into view. |

Copying: Ctrl+C in the view, or `Copy()`, puts the text that is seen on the clipboard, without markup, for any program: code without its backticks, a link as its text, a table as cells separated by tabs. Beside it go the markdown, in a format of our own that pasting in a `MarkdownEditor` takes, and rich text. Ctrl+Shift+C, or `CopyAsMarkdown()`, puts the markdown as the text instead, for programs that take markdown as text. `CopyAsMarkdownGesture` sets its keys, null for none. How the text is made: [Copying](markdown-view.md).

`SelectedMarkdown` is there for a "Quote" command, and `IsAnythingSelected` can be bound to enable it:

```csharp
editor.Quote(view.SelectedMarkdown);
```

**Long lines:** `MaxLineLength`, on both controls, is about how many characters long a line of text may be, however wide the control is: 50 to 80 is what is usually advised. It's null unless it's set, for lines as long as the control is wide. The lines of a list or a quote are as long as others, so they end further to the right, but never past where the control ends. Code, images and tables may still be as wide as the control, so give it that width, rather than a `MaxWidth`. Text is at the left of it. Setting it lays out anew, so a setting of the application's can be bound to it. To set it for all views at once, use a style with the selector `:is(controls|MarkdownView)`, which subclasses match too. In a `MarkdownEditor`, it's for the rendered view.

Something is selected in one `MarkdownView` of a window at a time. A selection doesn't reach across views yet.

It shows what GitHub does: tables, task lists, alerts, bare URLs, strikethrough. HTML is shown as its source, except `<br>` and comments. Footnotes and math are shown as they're written. Diagrams are drawn, and diffs are shown side by side: see [Diagrams](#diagrams) and [Diffs](#diffs). Other code and wide tables wrap: there's no horizontal scrolling.

Except for the empty lines that a `MarkdownEditor` writes between blocks, as blank lines: the view shows those too, so that a message looks as it did while it was written. Where GitHub makes one paragraph break of any number of blank lines, the view shows an empty paragraph for every other one after the first. After a paragraph, the first of an even number of them is the empty last line of that paragraph. So the view differs from GitHub only where there are two or more in a row. Each empty line is one of `PlainText` too.

Inside a paragraph, a `MarkdownEditor` writes an empty line as a `\` alone on its line, which is a line break in standard markdown.

And except for paths on Windows, whose backslashes GitHub doesn't show before punctuation, in the view and the editor alike: `C:\Dev\_worktrees` is shown as it's written, where GitHub shows `C:\Dev_worktrees`. `PlainText` has it as it's shown.

- **What a path starts with:** a drive such as `C:\`, a server such as `\\server\`, `~\`, `.\`, `..\`, `%NAME%\` or `$env:NAME\`, at the start of a word, or right after a bracket, a quote or markup. A drive starts one after any other character too, but for a letter, a digit, an underscore and a backslash, and a server, `%NAME%\` and `$env:NAME\` after `=` and `:`, so `path=C:\Dev\_worktrees` has one. A path without such a start, such as `src\_old`, looks just like `snake\_case`, and its backslash is an escape, as on GitHub. So is one in the part of a path after a space.
- **Where it ends:** before white space, a double quote, a pipe, a backtick or a long dash, and before the punctuation and the markup at the end of the word. So `(C:\Dev\).` has no more than a path in it, and `**C:\Dev\**` is bold.
- **What follows its backslashes** is text: `C:\a\*.cs and D:\b\*.md` has no italics.
- **One that is escaped** as GitHub needs it, `C:\\Dev\\\_worktrees`, is shown as there.

**How many to show at a time:** 100 messages of 700 characters take 0.4 s to show and 15 MB; LiveMarkdown takes 1.5 s and 44 MB for the same. 15,000 would take half a minute and well over a gigabyte, so keep drawing the latest 100 and more on scrolling up, as Cloyt does. `Mavalonia.Markdown.Controls.Measurements` measures it.

## Links

`Target` is what the markdown says, whatever the protocol: `file:`, `vscode:`, one of the application's own, or a path such as `src/x.cs:12`. Nothing is left out, `javascript:` neither, so check it before opening it.

The reader and editor preserve the written path in link targets when it starts with a drive such as `C:\`,
a UNC share such as `\\server\share`, or an explicit current or parent directory (`.\` or `..\`).
The reader applies the same rule to image sources.
Other destinations follow Markdown escape rules. For example, `https://example.org/a\_b` leads to `https://example.org/a_b`.

| | Links, with any protocol | Text that is a link by itself |
| --- | --- | --- |
| `MarkdownView` | `[label](target)`, `[label][reference]`, `<protocol:...>` | `http:`, `https:`, `ftp:`, `mailto:`, `tel:`, `www.` |
| `MarkdownEditor`, rendered | The same | Nothing |
| `MarkdownEditor`, source | The same, anywhere in the markdown of the link | `http:`, `https:`, `ftp:`, `www.`, email addresses |

## Drawing links: `DrawLink`

Both controls can show a link of the markdown as something that the application draws, such as a chip with the name that the thing it leads to has now. The markdown stays as it is.

```csharp
view.DrawLink = link => FindBook(link.Target) is { } book ? new BookChip(book, link.FontSize) : null; // Null for a link that is shown as its text.
```

`BookChip` is a `LinkDrawing`, which has three members:

- **`Measure(availableWidth)`** returns its size. Where there's less room than it wants, it can be made shorter, such as by leaving out a part of a path. The width is infinite where there's any.
- **`Baseline`** is how far below its top its text stands, to stand on the line that the text around it does.
- **`Draw(context, bounds)`** draws it, as large as `Measure` said. The same drawing may be drawn in several places of different widths, so go by the `bounds`.

`ChipOfAPath` in the desktop host is an example. What to know:

- **Call `RedrawLinks()` when a link is to look otherwise,** such as when a book gets another name, or is deleted, so that `DrawLink` returns null for it. Until then, `DrawLink` is asked once for each `LinkToDraw`: where the link leads, its text in the markdown, and the font size, which is larger in a heading. When the theme or the font size changes, Mavalonia asks again by itself.
- **Whether a link is drawn may depend on nothing but its `Target`.** When `DrawLink` returns null for one link, no link in the text with the same target is drawn.
- **It's one thing to a person:** never split over two lines, and selected and copied as a whole, as the text and the markdown of the link. A click on it is a click on the link.
- **In a `MarkdownEditor`, it's one character to the caret and the keys,** so one press of Backspace deletes it. Its text and its address are edited in the source view. What is typed after it isn't a part of the link.
- **`PlainText` has the text of the link, as if it weren't drawn.** So a search finds the link by that, and not by what only the drawing shows. The source of a match in it, `PlainText.SourceOf`, is the whole link, and a highlight over that is drawn around it. A `FindBar` does the same.
- **For a tooltip,** ask `TargetOfTheLinkAt(point)`, which both controls have, as the pointer moves. The editor has tooltips of its own in the cells of a table, but none on a link that is drawn.
- **A link with an image or another link in its text is never drawn,** nor is one without text.

## Code from files: `CodeFiles`

Documentation written for docfx includes code from files, with a line such as `[!code-csharp[](Shop.cs#ordering)]`. Both controls show that code once the application gives them the files:

```csharp
_codeFiles = new LocalCodeFiles(folderOfTheMarkdownFile);
editor.CodeFiles = _codeFiles;
```

- **`MarkdownView` shows the code in place of the line, and `MarkdownEditor` below it.** The line stays there as it's written, to be edited. The code is only shown: it isn't in the document.
- **It's off by default,** and such a line is text as any other then. Turn it on for files, and not for messages: whoever wrote a message could have it show any file.
- **`LocalCodeFiles`** reads files of this machine, from the folder of the markdown file on, and follows them, so that the code is shown anew when a file is saved. A file in a folder that isn't there yet is followed only once it's read again after the folder is made, such as when the view is shown anew. Dispose it when the file is closed. It reads no file of another machine, as that may give the machine what it takes to log in as the user, nor one that isn't text or is longer than 1 MB. For files that are anywhere else, implement `ICodeFiles`.
- **What of the file is shown** is read as docfx reads it: `#name` is the region between `#region name` and `#endregion`, or what is between `// <name>` and `// </name>`, in the comments of any language; `#L12-L16` is those lines; and with neither, it's all of the file. `?name=`, `?start=` with `?end=`, and `?range=` do the same. The indentation that all of the code has is left out.
- **When there is no such file, or no such region in it, that is shown instead of the code.** Docfx shows an empty box where there's no such region, and says nothing.
- **Ctrl and a click on the code, or on the line in an editor, raise `LinkClicked`,** with the path as the markdown has it and the lines as the target, such as `Shop.cs#L7-L12`, or `Shop.cs#L7-L7` for one line. It's only the path for all of a file, and when there's no such region. A click alone does nothing on the code, in a `MarkdownView` too.
- **`PlainText` of a `MarkdownView` has the line, not the code,** as the application can find text in it without reading the files, and `DisplayedText` has the code. A link or highlight over a part of the line isn't drawn.
- **The code in a `MarkdownView` is selected as a whole,** as it stands for one line. It's copied as text and as rich text as the code, and as markdown as the line. The Copy button copies the code.

## Diagrams

Code in the language `mermaid`, between fences, is shown as the diagram that it describes, in both controls. There is nothing to turn on:

````markdown
```mermaid
erDiagram
    CUSTOMER ||--o{ ORDER : places
```
````

- **Both controls show the diagram in place of the code.**
- **In a `MarkdownEditor`, the code is shown while a person writes it,** until the caret leaves it, with the diagram below it, which follows what is written. While that isn't a diagram, such as with half a line, the one before stays, faded, with the error over it, so that the text below doesn't move. The source view always has the code.
- **An Edit link in a `MarkdownEditor` opens a window to edit the diagram in,** with its source to the left of it: see [Editing a diagram](#editing-a-diagram). It's shown with the links on its type, while the pointer is at the diagram, and so is an Open link, which opens the diagram to be read: see [Code in a window](#code-in-a-window). OK puts the source in the document, as one step to undo. The window is a dialog of the `Window` that the editor is in. To show it otherwise, or where the editor is in no `Window`, set `ShowDiagramWindow`: it gets the window, and returns a task that ends once that is closed. The document may be changed meanwhile.
- **Insert diagram in the menu of a `MarkdownEditor` opens that window for a new one,** with a small example of the type that is chosen. OK puts it in the document, in a block of its own where the caret was.
- **To the caret, a diagram in a `MarkdownEditor` is one thing.** What is typed beside it goes in a paragraph of its own. Backspace after it, or Delete before it, selects it, and deletes it when pressed again.
- **What it draws:** all types that [Mermaid](https://mermaid.js.org/intro/) 13 has, as Mermaid itself draws them. Math in a label is shown as it's written, and `look: handDrawn` and `layout: elk` change nothing.
- **It never holds up the application.** A diagram that isn't drawn in a moment is shown as code until it is, such as the first one that an application shows, which takes most of a second. One that takes more than 5 seconds, or is longer than 50,000 characters, isn't drawn.
- **It takes memory only once a diagram is shown:** about 50 MB with the most common types, and 120 MB with all.
- **Code that isn't a diagram is shown as code,** with the error below it: where it is, what is wrong there, and often how to write it. The most common is probably a label with brackets in it that isn't in quotes: it's `A["Start (now)"]`, not `A[Start (now)]`. An application can find the errors before it shows a text: see [Finding errors in a text](#finding-errors-in-a-text).
- **While a message is still being written,** the block is shown as code until the fence that ends it is there.
- **It has Mermaid's own looks,** in the light or the dark theme, as the control's theme is, on `CodeBackground`, and larger with a larger `FontSize`.
- **One that is too wide is made smaller.** A click on it then opens it in a window of its own, in which it's as large as it is: see [Code in a window](#code-in-a-window).
- **Its type is told while the pointer is at it,** such as `Class diagram`, with two links, and Edit and Open in an editor: How to read it, to a page on that type of diagram, and How to write it, to Mermaid's own page on it. In a `MarkdownView` they're above the diagram, and in a `MarkdownEditor` over its corner. Where the control is narrow, or they would hide much of the diagram, they're beside it or below it, and the room for them below it is kept while they're hidden too. They're there for code with an error too. A click on one raises `LinkClicked`, as on any link, so an application that opens web links from there needs nothing more. In an editor that opens only what is clicked with Ctrl, that goes for these too.
- **To the application it's code:** `PlainText` and `DisplayedText` have the code. It's selected as a whole. A highlight over any of the code is drawn behind all of the diagram, so that a search shows that it found something there. A link over a part of the code is neither drawn nor clicked.
- **It's copied as its code for other programs, and as a diagram for a `MarkdownEditor`.** When it's all that is selected, the text on the clipboard is the code, and `SelectedMarkdown` is all of the block, with the fences: so a diagram that is cut, or copied from a message, is a diagram where it's pasted or quoted. Copy as markdown copies the fences too. Of other code, a part is copied as that part, without the fences.
- **It loads nothing,** neither from the network nor from files, whatever the code says.

### Editing a diagram

In the window that the Edit link opens, a person changes the source or the diagram itself, and the other follows. The diagram editor is a web page, which Microsoft Edge WebView2 Runtime shows. So far that is on Windows only: elsewhere, there is a picture of the diagram beside the source.

- **The application needs a manifest with `supportedOS` in it.** Without it, Windows lets no window hold what shows the page, and Avalonia throws an `InvalidOperationException` as the window opens, which says so. In the project file, `<ApplicationManifest>app.manifest</ApplicationManifest>`, and in that file:

  ```xml
  <?xml version="1.0" encoding="utf-8"?>
  <assembly manifestVersion="1.0" xmlns="urn:schemas-microsoft-com:asm.v1">
     <compatibility xmlns="urn:schemas-microsoft-com:compatibility.v1">
        <application>
           <supportedOS Id="{8e0f7a12-bfb3-4fe8-b9a5-48fd50a15a9a}" />
        </application>
     </compatibility>
  </assembly>
  ```

- **The computer needs Microsoft Edge WebView2 Runtime.** Windows 11 has it. Where it's missing, the window says so, with a link to get it, and the source can still be edited. The same goes for anything else that keeps the page from being shown.
- **What a person has changed there isn't in the document before they accept it,** and is lost when the application ends. An application that stores what is being written stores `DiagramDrafts` of the `MarkdownEditor` too, each time that `DiagramDraftsChanged` is raised. Later, once the editor has its document and is in a window, `EditDiagram` opens the window with such a draft for the person to go on. The `Id` tells a draft from the others, and stays the same while all else in it changes, also after a restart. `EditDiagram` returns false when the diagram isn't in the document any more. A new diagram, of which the `OriginalSource` is null, needn't be there.
- **To have only the picture there,** set `HasDiagramEditor` of the `MarkdownEditor` to false. Neither the manifest nor the runtime is needed then.
- **It has files on the computer,** in `Mavalonia\DiagramEditor` in the person's local application data: 3 MB of its own, for each version, and what the engine stores, about 10 MB, for each program. The environment variable `WEBVIEW2_USER_DATA_FOLDER` gives the engine another folder.
- **The engine runs only while a window is open,** in processes of its own, with about 200 MB of memory.
- **It loads nothing from the network,** whatever the source says.
- **It edits all types of diagrams that Mermaid has,** but many of them only in part. It has buttons for adding to class, sequence, state and ER diagrams and to flowcharts. In the others, what can be changed has buttons beside it once it's selected, and the rest is changed in the source. Of JSON, for example, the values can be changed and properties added there, but none deleted.
- **It refuses what it can't write,** such as a label with a `"` or a `#` in some types, and says so. The source stays as it was, and the person can go on typing.
- **It says the same errors as the document,** also where only that can't show the diagram, as it's too large.

### Finding errors in a text

`MarkdownValidator`, in the package `Mavalonia.Markdown`, finds what the controls would show an error for, such as for an application to refuse a text with a broken diagram before it stores that:

```csharp
IReadOnlyList<MarkdownError> errors = await MarkdownValidator.FindErrorsAsync(markdown);
```

- **Each error has its `Line` and `Column` in the whole text,** and a `Message`, in which code is between backticks. `ToString` has all of it, such as ``Line 14, column 11: Expected label text or `]`, got `(`; to use brackets in a label, put it in quotes, e.g. `A["a (b)"]`.``
- **It finds each diagram that can't be drawn,** and, with the application's `ICodeFiles` as the second argument, each line that includes code that isn't there. Nothing else can be wrong, as any text is markdown.
- **It can be called on any thread,** and needs no UI. It checks one diagram at a time, also when it's called for several texts at once.
- **It takes about 10 ms for an ordinary diagram,** 5 s at most for one, and most of a second for the first in a program. Memory: about 50 MB once it has checked one. A text without diagrams takes neither.

## Diffs

Code in the language `diff` or `patch`, between fences, is shown as what the code was before the change and what it is after that, side by side, in both controls. There is nothing to turn on:

````markdown
```diff
--- a/Shop/Order.cs
+++ b/Shop/Order.cs
@@ -12,3 +12,3 @@
 {
-   int _count;
+   long _count;
 }
```
````

- **What was removed is red, and what was added is green.** Each change is connected with its place on the other side. In a line that replaces a similar one, the words that differ are darker.
- **Each side is a `MarkdownView` of its own.** What is selected on one is copied as the code of that side, without the signs. The code has the colours of its language where the diff says which file it is.
- **It scrolls,** both sides together, when it has more than `MaxDiffLines`, which is 25 lines unless it's set, and null for no limit. At its start and its end, the wheel scrolls what the control is in. Lines never wrap: they're scrolled sideways, on the side that has no room for all of those that a person sees.
- **The two sides are as close to each other as they can be,** so that a person sees easily which lines belong together. The left one is only as wide as the lines that they see of it now, and glides wider and narrower as they scroll. Where there's no room for the lines of both, it has half at most, unless the right one doesn't need its half.
- **A person drags the strip between the sides** to divide the width otherwise. It then stays there, for that diff alone. A double-click has it follow the lines again.
- **A switch shows it as it's written, and back,** while the pointer is at it: Unified and Side by side. In a `MarkdownView` that sets `DiffLayout`, for all the diffs in the view. Bind it both ways to a setting of the application's to have all views follow it, and the choice remembered. In a `MarkdownEditor`, `DiffLayout` is what each diff starts as, and the switch is for that diff alone, which stays as the person chose when `DiffLayout` changes.
- **In a `MarkdownEditor`, it's edited as it's written:** once the switch says Unified, in the source view, and while a person writes it, until the caret leaves it. Side by side, it's one thing to the caret, as a diagram is.
- **To the application it's code:** `PlainText` has it as it's written, and what is copied together with the text around it, or by the Copy button, is that too. A highlight or a link of the application's over a part of it is on the sides that have that part, the name of a file too. `TargetOfTheLinkAt` and `LinkClicked` tell of such a link as of any other.
- **To go to something in it,** such as what the application has searched for, scroll the diff to it too: in a `MarkdownView` with `ScrollDiffsTo(range)`, and then what the view is in to the `BoundsOf(range)`, which are on the sides; in a `MarkdownEditor` with `BringIntoView(range)`, which does both.
- **What people and AIs write by hand is read too:** without the lines that say which file and which lines it is, with wrong counts, and without the space before the lines that weren't changed. Code with no line that was removed or added is shown as code.

**To compare two versions of a markdown text,** as rendered markdown, use a `SideBySideDifferenceView`:

```csharp
var difference = new SideBySideDifferenceView(before, after, "Before", "After");
foreach(var view in new[] { difference.Before, difference.After }) if(view is not null) view.FontSize = 14; // Null when there's no such version.
```

It takes the height that it's given, and scrolls both versions together. The former version is only as wide as its lines and its name need, such as `MaxLineLength` characters, and has half at most where they need more. A person can drag what is between the two, as in a diff. A diff in either version is shown as any other code is, whatever the `DiffLayout` of that is. For the difference in the markdown itself, line by line and with the changed words marked, there is `TextDifference.From(before, after).WithChangedWords()`, for the application to show.

## Code in a window

A person opens any block of code, diff or diagram in a window of its own, to read it by itself: by Open, which both controls have at it while the pointer is there, or by a click on a diagram that is drawn smaller than it is. There is nothing to turn on where the control is in a `Window`.

- **The lines of the code are whole there,** and scrolled sideways. A diagram is as large as it is, and a diff that is shown side by side is all over the window, whatever `MaxDiffLines` says.
- **It looks as the control does,** in the same fonts and colours, also when those change, and has the application's links in the code. A click on a link in it raises `LinkClicked` of the control that it was opened from.
- **It can be behind the window that the control is in,** as a person may want to read the text beside it, and is closed with that. The Escape key closes it too.
- **What it shows is the code as it was when it was opened.** It isn't edited there.

**To show it otherwise, or as large as the person left the last one,** set `ShowCodeWindow` of both controls. It gets the window before that is shown, no larger than the screen has room for, and returns a task that ends once it's closed. Mavalonia stores no size: the application does, where it stores such things, and does the same in `ShowDiagramWindow` for the window that a diagram is edited in. A size that was stored on a larger screen is the application's to limit.

```csharp
view.ShowCodeWindow = window =>
{
   if(settings.CodeWindowSize is {} size) (window.Width, window.Height) = (size.Width, size.Height);
   var isClosed = new TaskCompletionSource();
   window.Closed += (_, _) =>
   {
      settings.CodeWindowSize = window.ClientSize;
      isClosed.SetResult();
   };
   window.Show();
   return isClosed.Task;
};
```

Where the control is in something else than a `Window`, such as a window of another program, there is no Open unless this is set.

**For a window with more in it than the code, or with a view of the application's own,** set `CreateCodeWindow`. It gets the `CodeBlock` as the markdown has it, before any labels of links, and returns a `CodeWindow`, or something derived from that:

```csharp
view.CreateCodeWindow = block => new CodeWindow(block, new ViewWithOurLinks());
```

The window gives the view the code, as markdown. The view's fonts, colours and links are then the application's to set.

## Menus

A right-click, or the menu key, opens a small menu: in `MarkdownView` copy, copy as markdown, copy link where it's opened at one, and select all; in `MarkdownEditor` cut, copy, copy as markdown (in the rendered view: in the source view, copy copies the markdown), paste, paste as text, paste as quote and select all, then bold, italic, code and strikethrough, then bulleted list, numbered list and task list, then insert table, with a grid of squares to choose its size in, and insert diagram, with the types of diagrams in a menu beside it, and last help. In a table, what can be done with that is first, and what can't be in a cell isn't shown: the lists, insert table and insert diagram. Each format and kind of list has a check mark when what is selected, or what is typed next, has it, and each item tells the keys that do the same. The right button puts the caret where it's pressed, unless it's pressed in what is selected.

**Adding the application's items:** `MenuOpening`, of both, is raised as the menu opens. The menu makes its items anew each time it opens, so add them each time. It bubbles, so one handler on what the controls are in adds to the menus of all of them.

The menu is in sections, which Mavalonia lays out with a separator between each two. An item added to a section is shown at its end, after those added to it before, wherever Mavalonia's items in it are:

| Section | In `MarkdownView` | In `MarkdownEditor` |
| --- | --- | --- |
| `Spelling` | null: there is none | At a misspelled word: the suggestions, then Add to dictionary. Null elsewhere. |
| `Table` | null: there is none | In a table: Insert row above, Insert row below, Insert column left, Insert column right, Delete row, Delete column, Delete table. Null elsewhere. |
| `Clipboard` | Copy, Copy as markdown, Copy link | Cut, Copy, Copy as markdown, Paste, Paste as text, Paste as quote |
| `Selecting` | Select all | Select all |
| `Formats` | null: there is none | Bold, Italic, Code, Strikethrough |
| `Lists` | null: there is none | Bulleted list, Numbered list, Task list. None of them in a table. |
| `Inserting` | null: there is none | Insert table, Insert diagram. Neither in a table. |
| `Help` | null: there is none | Help |

Such as an item that quotes into Cloyt's writing box, after the clipboard's items:

```csharp
view.MenuOpening += (_, menu) =>
{
   var quote = new MenuItem { Header = "Quote", IsEnabled = view.IsAnythingSelected };
   quote.Click += (_, _) => editor.Quote(view.SelectedMarkdown);
   menu.Clipboard.Add(quote);
};
```

`Items` has all the items the menu is to show, separators included, in their order, for adding the application's items anywhere else, such as its own section at the end: `menu.Items.Add(new Separator())`, then its items. A section ends just after its last item, so what is added to it goes before an item that `Items` put after that, also one put before the separator after the section.

**What Copy link copies** is where the link leads, as the markdown says it. For a link that the application shows with `MarkdownView.Links`, it's the `TextLink.Target`, or the `TextLink.CopiedTarget` where there is one. Set that where the target is an address that only the application understands, to what a person can paste elsewhere, such as the full path of a file.

**Replacing the menu:** setting `ContextMenu` or `ContextFlyout`, which all Avalonia controls have, does that, and `MenuOpening` isn't raised then. `ContextFlyout = null` turns it off. A menu of the application's own can tell where it was opened, such as at a link (`TargetOfTheLinkAt`), in a handler of `ContextRequested` added in the tunnel phase: one added in the bubble phase isn't called at all when the menu was set before it was added.

A `MenuFlyout` without items in it when it first opens stays empty, also when its `Opening` handler adds some: an Avalonia bug, or so it seems, as of 12.1.5.

## Writing messages: `MarkdownEditor`

```xml
<controls:MarkdownEditor x:Name="Editor" Watermark="Write something" />
```

- **`Document`** is an AvaloniaEdit `TextDocument`. Its text is the markdown, and all that is edited, so drafts are swapped by setting it, and stretches of it tracked with `TextSegment`s, which stay on their text when that is moved, such as into a list.
- **Two editors can edit one `Document`,** such as a draft both where it's written and in a window of its own. What is typed in one is shown in the other, also when the other is hidden or out of its window meanwhile. Each has its own caret, which moves along with the text it's in, its own selection and its own scrolling. Undoing is the document's, so it undoes what was done in either.
- **`CaretRectangle`** is where the caret of the view that is shown is, from the corner of the editor, such as to show a list of commands beside it. It's outside the editor's bounds while the caret is scrolled out of sight.
- **`ShowsSource`** switches between the source and what it's rendered as. Bind it to whatever is to switch it: the editor takes no key for that.
- **`ReadsFrontMatter`**, on both controls, shows YAML between two `---` lines at the very start of the markdown, as skills and memories start with, in a box as a block of YAML code is, and the editor edits it as code. Off by default, so that a message that starts with a `---` line keeps it as a line across the page. Turn it on for whole files, such as in an editor of skills, rules and memories. The document stays as it's written, so a file opened and saved without an edit is the same, byte for byte.
- **Tasks** (`- [ ] a`) have a box in the rendered view, and a click on it ticks it or takes the tick away, as one undo. The caret and the selection stay where they are, and `Document` changes as with any edit. The box isn't in the editor's `PlainText`, which has the text that the caret can be in; that of `MarkdownView` has it, as `BoxOfATask`. In a `MarkdownView`, a click on a box does nothing.
  - **`ToggleTaskList()`** gives each selected paragraph, or the one that the caret is in, an empty box: an item of a list keeps its bullet or number, and any other paragraph becomes an item of a bulleted list. Tasks that are ticked stay ticked. When all of them are tasks already, they become ordinary paragraphs again. Headings stay as they are, as markdown has no box before one.
  - **`ToggleTaskGesture`** is a key that ticks the task that the caret is in, or takes the tick away. There is none unless it's set, as the obvious one, Ctrl+Enter, sends the message in many applications. Where the caret is in no task, the key goes on to the application.
- **Tables** are edited with the keys, the menu and the pointer, each edit as one undo. In the rendered view, dots at the left and upper edge of the table that the pointer is over insert a row or a column where they are clicked, and the handle beside a row or above a column moves it as it's dragged. Tooltips say what those do, and, once the pointer has rested on a cell for a second, which keys there are.
  - **The first row is always the header,** as markdown has it. So a row that is inserted above the header, or moved there, becomes the header, and so does the row after a header that is deleted.
  - **`InsertRowAboveGesture`, `InsertRowBelowGesture`, `InsertColumnLeftGesture` and `InsertColumnRightGesture`** are the keys that insert: Shift, Alt and the arrow key of that side, or Shift, Control and the arrow key on macOS. Outside a table they go on to the application, and in the source view they are AvaloniaEdit's, which selects a rectangle with them.
  - **`InsertTable(columnCount, rowCount)`** inserts an empty table where the caret is.
- **`ShowHelp()`** shows what a person can do in the editor and how, with the keys that are set, over the middle of the editor: what Help in the menu does, for a button or a key of the application, such as F1. What the caret is in is first.
- **`LoadImage`** loads the images that the rendered view shows in place of their markup, such as `![A screenshot](shot.png)`: give it what a `MarkdownView` has. Null unless it's set, and then all images are shown as their markup. **Don't load images from any URL:** one in an AI's text can carry what it knows to somebody else.
  - **An image is one character to the caret and the keys,** so one press of Backspace deletes it. A double click selects it. A click puts the caret beside it and raises `LinkClicked`, with the address as the markdown has it.
  - **Its description and its address are edited in the source view.** An image that isn't loaded yet, or that `LoadImage` returns null for, is shown as its markup, so that a wrong address can be seen and corrected.
  - **An image that is typed is shown once its markup is complete and the caret isn't in it.** Until then `LoadImage` isn't asked for it. Each address is asked for once, until `LoadImage` is set again.
  - **In `PlainText` an image that is shown is one char, U+FFFC.** So `PlainText` changes also as an image is loaded and as the caret leaves the markup of one, though the text of `Document` doesn't. A `FindBar` finds anew then. `RenderedMarkdown.Of(Document.Text, EffectiveDialect)` has the same `PlainText`, when both are read at once: `EffectiveDialect` says which images are shown.
- **`DrawLink`** draws links of the markdown otherwise than as their text, such as chips in place of it: see [Drawing links](#drawing-links-drawlink).
- **Copying** puts the text that is seen in the rendered view on the clipboard, and its markdown beside it, as in `MarkdownView`; `CopyAsMarkdown()` puts the markdown as the text. In the source view, what is seen is the markdown, and both copy that.
- **Paste as text** (`PasteText()`) pastes the text of what is on the clipboard as it is: in the rendered view, what would be markup in it is escaped, so that `a*b*c` stays as it is; in the source view, it goes into the markdown as it is.
- **Keys that the application chooses,** for each editor, null for none. In both views: `CopyAsMarkdownGesture` (Ctrl+Shift+C), `PasteTextGesture` (Ctrl+Shift+V), `PasteAsQuoteGesture` (Ctrl+Shift+Q), `ToggleBoldGesture` (Ctrl+B), `ToggleItalicGesture` (Ctrl+I), `ToggleCodeGesture` (Ctrl+E), `ToggleStrikethroughGesture` (Ctrl+Shift+X), `ToggleBulletedListGesture` (Ctrl+Shift+8), `ToggleNumberedListGesture` (Ctrl+Shift+7), `ToggleTaskListGesture` (Ctrl+Shift+9), `ToggleTaskGesture` (none), `FixSpellingGesture` (Alt+Enter, at a misspelled word). In the rendered view: `StartNewBlockGesture` (Enter), `BreakLineGesture` (Shift+Enter), and in its tables `InsertRowAboveGesture`, `InsertRowBelowGesture`, `InsertColumnLeftGesture` and `InsertColumnRightGesture` (Shift+Alt+arrow key). In the source view, the keys for formats do nothing when nothing is selected, nor those for lists and tasks in code: the application gets them then. The keys of the lists are the keys of the digits, whatever Shift and a digit type on the keyboard's layout.
- **Keys that are Avalonia's,** for the whole application: those to copy, cut, paste, undo, redo and select all are those of `PlatformHotkeyConfiguration`, as are the modifier keys for moving and deleting by word and for going to the start or end. Other keys, such as the arrows, are fixed. In the source view, the keys that aren't named here are AvaloniaEdit's own.
- **A key it doesn't use goes on to the application,** such as Ctrl+Enter to send. To have one that it does use, handle it in the tunnel phase.
- **Tab and Shift+Tab stay in the editor,** in both views: they indent and outdent, go from cell to cell in the rendered view, and do nothing where there is nothing to do. So Tab and then Enter never presses a button after the editor. **Ctrl+Tab and Ctrl+Shift+Tab are the application's,** such as to switch the tabs that its documents are in. Where it doesn't use them, Avalonia moves the focus with them, as it does with Tab and Shift+Tab from other controls. To use them, add them to the window's `KeyBindings`, or handle `KeyDown` on a control that the editor is in, such as the `TabControl`. A handler of the window's own `KeyDown` gets them only in the tunnel phase: in the bubble phase, Avalonia has moved the focus and handled the key, so it isn't called.
- **What the keys and the menu do is public,** for buttons and menus of the application: `Cut()`, `Copy()`, `CopyAsMarkdown()`, `Paste()`, `PasteText()`, `PasteAsQuote()`, `SelectAll()`, `ToggleFormat(TextFormats)`, `ToggleList(ListKind)`, `ToggleTaskList()`, `InsertTable(columnCount, rowCount)`, `InsertBesideSelectedCells(CellSide)`, `DeleteSelectedRows()`, `DeleteSelectedColumns()`, `DeleteTable()` and `ShowHelp()`. `SelectedCells` is null where there is no table to edit. They do it in the view that is shown.
- **`LinkClicked`** is the same event as that of `MarkdownView`, so one handler on what both are in is enough. Its `Source` is the `MarkdownEditor` or the `MarkdownView`. A click raises it, in both views, and the editor itself opens nothing. The click puts the caret in the link too, so an application may want to open only what is clicked with Ctrl: see the event's `KeyModifiers`. Links are those that markdown has, those that the application shows in `Links`, and, in the source view, URLs too, wherever they are. An image that the rendered view shows is clicked as a link is.
- **Showing links where the markdown has none,** such as paths or names of code: give them to `Links`, each a range of `Document` with its target, and an underline and a colour if it's to have its own. They're shown in both views. Find them as text to highlight is found: in `PlainText.Value`, whose `PlainText.SourceOf(range)` is the markdown of a match, so that one list is right for both views. They move with the edits. One whose text is changed goes away, as its target was found for the text that it was, and so does one over text that is made bold, which is written anew inside its markup; text typed at either end of one leaves it. So find them anew when the text changes, such as in `Document.TextChanged`. When that takes a while, such as off the UI thread, set only what was found in the text that is there now, as the ranges are of that. Setting `Document` takes them away. A link written in the markdown is clicked rather than one over it, the last of those that overlap rather than the others, and, in the source view, one over a URL rather than the URL. Unlike those of `MarkdownView`, they have no labels: an editor shows what is written, but for the links of the markdown that [the application draws](#drawing-links-drawlink). The desktop host's `PathsInTheEditor` links paths as an application would.
- **Finding text:** a [`FindBar`](#finding-text-findbar) does it. **Without one, finding is the application's:** Ctrl+F, F3 and Shift+F3 go on to the application in both views, since the source view has no search box of its own, as AvaloniaEdit's other editors do.
- **Highlighting text, such as what the application itself has searched for:** search what the view that is shown shows: in the rendered view `PlainText.Value`, the text without markup, whose `PlainText.SourceOf(range)` is the markdown a match is shown from; in the source view `Document.Text`. Give what is found to `Highlights`, ranges of `Document` with a brush each, the last uppermost. They're drawn in both views, behind the selection, and in the rendered view behind the text alone, not its markup. They move with the edits, over the text they were set over: text typed inside one becomes part of it, text typed at either end doesn't, and one whose text is all removed goes away, as text that is made bold does, since it's written anew inside its markup. So search anew when the text changes, such as in `Document.TextChanged`, where `PlainText` is of the new text already, and when `ShowsSource`, `ReadsFrontMatter` or `CodeFiles` does. Setting `Document` takes them away. To go to one, set `Selection` to it and call `BringIntoView(range)` with it, which scrolls as little as it takes. In a diff that is shown side by side, that selects all of the diff, and scrolls it to the match.
- **`Quote(markdown)`** adds a quote where the caret is and puts the caret after it. It works while the control isn't shown. It returns the stretch of `Document` that it wrote.
- **`Pasted`** tells of each paste, in either view, by a key, the menu or `Paste()`, `PasteText()` and `PasteAsQuote()`, with the stretch of `Document` that it wrote (`Written`): such as for Cloyt, which sends what was pasted apart from what was typed. In the rendered view, the stretch may hold markup around what was pasted that was written anew, such as where bold text is split by a pasted list. Nothing pasted, no event.
- **When a person types a fence,** in the rendered view, a small box asks for the language of the code: see [The language of new code](#the-language-of-new-code-addedcodelanguages).
- **Misspelled words are marked** where the application has a spell checker: see [Checking the spelling](#checking-the-spelling-spellchecker).
- **Pasting images** is the application's. The editor takes Ctrl+V also when there's only an image on the clipboard, and then inserts nothing: handle the key before it does, in the tunnel phase. To show what was pasted, save it, insert the markup of an image with its address into `Document`, and have `LoadImage` load it.
- **An exception while using the clipboard,** such as when another program holds it, surfaces on the dispatcher as any other does.

### Writing where a person clicks in a `MarkdownView`

An application can show a text in a `MarkdownView`, and put a `MarkdownEditor` in its place once the person clicks in it to write there. `GetOffsetAt(point)` of the view says where the caret goes:

```csharp
void StartWriting(object? sender, TappedEventArgs e)
{
   var point = e.GetPosition(view);
   if(view.IsAnythingSelected || view.TargetOfTheLinkAt(point) is not null) return; // The person has selected something, or followed a link.

   var editor = new MarkdownEditor { Document = new TextDocument(view.Markdown), Selection = TextSelection.CaretAt(view.GetOffsetAt(point)) };
   placeOfTheText.Content = editor;
   editor.FocusTheView();
}
```

- **It's where a click at the same place in the editor puts the caret.** To the right of a line, that's the end of the line. Below the text, it's the place on the last line that is the nearest to the click. So there's always a place.
- **It's an offset in `Markdown`,** not in `PlainText`, which the other members of the view use. At the end of a bold word, it's before the `**`, so that what the person types there is bold too.
- **A diagram, an image, a drawn link, a diff side by side and included code** have only a start and an end: it's the nearer one. Of a diagram and a diff, it's that of the code inside the fences. With the caret there, the editor still shows the diagram, and what the person types goes in a paragraph of its own before or after it. So it is with the `Label` of a link: it's the nearer end of the text that the label is over.
- **At the box of a task,** it's the start of the text after the box.
- **Give both controls the same `Padding`, fonts and properties,** such as `ReadsFrontMatter`, `DrawLink` and `LoadImage`, so that the text stays where it is. An editor shows a few things that a view doesn't: the line that includes code, above that code; comments; images that aren't loaded, as their markup; and empty lines at the start and the end of the text. Code is a little higher in an editor, as a view has room for its buttons above it.

## The language of new code: `AddedCodeLanguages`

In the rendered view of a `MarkdownEditor`, the third backtick makes a block of code at once. A small box then opens beside the caret, in which a person types the language of the code, with a list of languages below it. It does so for a fence of tildes too, and when there is text after the fence, which becomes the code. It doesn't when code is pasted, nor when typing a fence is undone and redone, nor in the source view.

**What a person does with it:**

| What they do | What comes of it |
| --- | --- |
| Type | Finds languages. The best is selected: one that is called that, or whose files have that extension, then those whose name starts with it, then those whose name contains it. So `cs` is C#, `c` is C, and `sh` is Bash. |
| The down and up arrows | Select another. Up from the first selects none, so that Enter takes what is typed. |
| Enter, or a click on a language | The fence says the language, such as `csharp`, and the caret is in the code |
| Enter with nothing typed, or Escape | No language, and the caret is in the code |
| Enter on a word that isn't in the list | Asks whether to use it as the language, and add it to the list. Enter says yes, and Escape goes back to the word. |
| A click on the ✕ of a language that was added | Removes it from the list |
| A click elsewhere | No language, and what the click does otherwise |
| Paste several lines | They become the code, with no language |

- **The list has** Mermaid and the 63 languages that code is coloured in. The ones that we guess are used most are first, and the others follow by name.
- **What can't be a language:** what the markdown wouldn't give back as it was typed, such as two words, or a word with a backtick or a comma in it. The box says so.
- **Undoing** takes the language away first, and then the block.

**Saving the languages that people add** is the application's. Until it does that, all its editors share them, and they're gone when it ends. To save them, give all editors one collection of the application's own, such as in a style, once, as it starts:

```csharp
var languages = new ObservableCollection<string>(settings.AddedCodeLanguages);
languages.CollectionChanged += (_, _) => settings.SaveAddedCodeLanguages([..languages]);
Styles.Add(new Style(it => it.Is<MarkdownEditor>()) { Setters = { new Setter(MarkdownEditor.AddedCodeLanguagesProperty, languages) } });
```

`Is<MarkdownEditor>()` reaches the editors of the application's own classes that inherit `MarkdownEditor` too, which `OfType<MarkdownEditor>()` doesn't.

Save and restore each as it is, in their order: the list sorts them itself. Put no others in it than words that a fence can say: choosing another throws. An added language is code without colours, unless Mavalonia knows it by then.

**What the application notices of the box:** as little as can be had.

- **No key pressed in it, nor text typed in it, reaches the editor or the application,** neither as the event tunnels nor as it bubbles. Nor do they reach the `KeyBindings` of the window, where popups are windows of their own, as they are on Windows unless the application has turned that off. So the keys that send a message don't while the box is open. The release of the Enter or Escape that closes the box does reach them, as a `KeyUp`.
- **`LostFocus` and `GotFocus` aren't raised beyond the editor's view** as the box gets the focus and gives it back. When the focus goes from the box to something else, the editor's `LostFocus` is raised then. `IsKeyboardFocusWithin` of the editor, and the pseudo-class `:focus-within`, are false while the box has the focus: only Avalonia can set them.
- **It opens below the line, or above it where the screen has no room below,** as for an editor at the bottom of a window. It's a window of its own, as a menu is, so the editor may be lower than it. It follows the code as the editor moves, and closes when that is scrolled out of sight.
- **The language is never written in the wrong place:** when the block is gone, or its fence says a language by then, as another editor of the document may do, the box closes. So it does when `Document` or `ShowsSource` is set.
- **Its font** is that of the editor, `FontFamily` and `FontSize`, and its colours suit the theme, light or dark.

## Checking the spelling: `SpellChecker`

A `MarkdownEditor` marks misspelled words and offers to correct them, in both views, where the application gives it a spell checker. Mavalonia has none itself, and no dictionary:

```csharp
Editor.SpellChecker = spellChecker; // The application's ISpellChecker, which can be that of all of its editors.
```

**What the application's `ISpellChecker` does,** always called on the UI thread:

| Member | What it's for |
| --- | --- |
| `FindMisspelled(words)` | Returns those of the words that are misspelled. The editor asks about each word once, and about many at a time. |
| `GetSuggestions(misspelledWord)` | Returns what the word may have been meant to be, the most likely first. The editor offers the first ten. |
| `AddToDictionary(word)` | Has the word be right from now on, and saves it, so that it's right the next time too |
| `Changed` | Tells that words that were misspelled may be right, or the other way around, on any thread: such as after `AddToDictionary`, or once another language is chosen. The editors then ask about all of their words anew. **Without it, a word that is added stays marked.** |

They return tasks, so they can ask another process, such as an IDE. While the answers take their time, a person can go on typing. An exception in one surfaces on the dispatcher.

**What a person does with it:**

| What they do | What comes of it |
| --- | --- |
| Alt+Enter in a misspelled word, or at either end of it | A menu of the suggestions and Add to dictionary, with the first suggestion selected |
| A right-click on it, or the menu key in it | The same, first in the editor's menu |
| Enter, a click, or the number before a suggestion | The suggestion is put in place of the word, as one step to undo, and the caret after it. The tenth has the number 0. The word stays bold, or in its link. |
| A in the menu | Add to dictionary |

- **The word that is being typed isn't marked** before the caret leaves it. Alt+Enter checks it at once.
- **Only words of a language are checked.** The editor leaves these out, so that what is written about code isn't marked all over:
  - code, HTML, front matter and the markup of images
  - web and mail addresses, paths, mentions such as `@name`, options such as `--help`, and qualified names such as `Type.Member` or `file.cs:12`
  - words with a capital inside, such as `GitHub` and `HTML`, or with a digit
  - what the application shows with `Links`, as that's often names of code
  - single letters, and text that isn't in Latin letters
- **The words are as they're written,** with their capitals, and with either kind of apostrophe, `'` or `’`. Whether `Word` is right when `word` is, and `word's`, is the spell checker's to say.
- **`FixSpellingGesture`** is the key, Alt+Enter unless it's set, and null for none. Where the caret is in no misspelled word, it goes on to the application. The exception is a word that the spell checker hasn't said yet that it's right, such as one that was just typed: the key goes on there only when the spell checker answers at once, with a task that is completed already.
- **Its cost:** the words are looked for once what is typed is drawn, and only in the blocks that have changed. That takes 1 to 2 ms a character in an ordinary document, and about 20 ms in one of 1,200 blocks.

The desktop host's `SampleSpellChecker` is a small one that knows a few words. A real one can be made with the dictionaries of Hunspell, such as with the package WeCantSpell.Hunspell.

## Finding text: `FindBar`

A bar in which a person finds text in a `MarkdownEditor`. The editor has none unless the application adds one:

```xml
<DockPanel>
   <controls:FindBar DockPanel.Dock="Top" Editor="{Binding #Editor}" />
   <controls:MarkdownEditor x:Name="Editor" />
</DockPanel>
```

It isn't seen, and takes no room, until it's opened. Above the editor, as here, it's never over a match. To have it float over the text instead, put both in a `Panel`, with the bar after the editor and aligned to a corner: a match can then be behind it.

**What a person does with it:**

| Keys | In the editor | In the bar |
| --- | --- | --- |
| Ctrl+F | Opens the bar, with what is selected as the text to find, or else what was looked for last | Selects the text in the box |
| F3, Shift+F3 | Go to the next match and the previous one, and open the bar if it's closed | The same |
| Enter, Shift+Enter | What they do without a bar | Go to the next match and the previous one |
| Escape | Closes the bar. While it's closed, Escape goes on to the application. | Closes the bar, and the editor gets the focus |

- **What it finds** is what the view that is shown shows: the text without markup in the rendered view, and the markdown in the source view. It finds anew as the text changes, whoever changes it, and as the view is switched.
- **What matches:** letters match whether they're upper or lower case, and white space matches any other white space, so that a phrase is found also where it goes on to the next line.
- **The match it goes to is selected** in the editor, and scrolled to. After the last comes the first. The bar says which one is selected, such as `2 of 5`, or only how many there are, such as `5 matches`, once the selection is elsewhere. In a diff that is shown side by side, all of the diff is selected, and it's scrolled to the match.
- **The other matches are highlighted,** over the application's own `Highlights`, which the bar leaves as they are.

**What the application decides:**

- **The keys:** `OpenGesture`, `NextMatchGesture` and `PreviousMatchGesture`, null for none. The bar gets them from the editor and from itself, when the editor has no use for them. An application that handles one of them in the tunnel phase, or has it in the `KeyBindings` of what the editor is in, gets it before the bar does.
- **Opening it from elsewhere,** such as by a button, or by Ctrl+F when the focus is outside the editor: `Open()`, `Close()`, `SelectNextMatch()` and `SelectPreviousMatch()` do what the keys do, and `IsOpen` can be bound to. The bar must be in a window and have an `Editor` for them. The desktop host's button Find does so, with `HotKey="Ctrl+F"`.
- **How it looks:** `Background`, `BorderBrush`, `BorderThickness`, `CornerRadius` and `Padding` of the bar, and `MatchBrush`, which the matches are highlighted with. Unless they're set, on the bar or in a style with the selector `controls|FindBar`, they suit the theme, light or dark. The match that is selected looks as any selection in the editor does.

It finds in a `MarkdownEditor` only, not in a `MarkdownView`, and doesn't replace text.
