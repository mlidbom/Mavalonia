# Try the editor

All of this is edited as it's shown. Ctrl+M, or the Source button, switches to the markdown and back. The Preview tab shows it as it's read.

## Text

Text can be **bold** with Ctrl+B, *italic* with Ctrl+I, `code` with Ctrl+E and ~~struck through~~ with Ctrl+Shift+X, or ***more than one*** at once.
Shift+Enter breaks the line,
like this, and Enter starts a new paragraph.

Links can lead anywhere: [a web page](https://example.org), [a file](file:///C:/Windows/win.ini), [a place in code](src/Answers.cs:12) or [the application itself](cloyt://session/7). Clicking one tells the application, and this one shows that above. Ctrl+click is the usual way to open one. The application can also find links in the text, as this one does with paths such as docs/plan.md and src/Answers.cs:12.

An application can draw its own links otherwise than as text. This one draws [Emma](shelf:Books/Novels/Emma) and [a longer path](shelf:Books/Novels/English/Austen/Persuasion) as chips. To the keys, each is one character.

Misspelled words are marked once you go on from them. This one knows only a few, such as recieve, definately and teh. Alt+Enter in one, or a right-click, says what it may have been meant to be.

## Blocks

Typed at the start of a line and followed by a space, these start a block:

- `-`, `*` or `+` starts a list
  - Tab moves an item in, and Shift+Tab out
- `1.` or `1)` starts a numbered list
- `#` up to `######` start a heading
- `>` starts a quote
- three backticks start code

Such as:

1. A numbered list
2. goes on with Enter, and Enter on an empty item ends it

And:

1) A list numbered
2) with parentheses

> A quote, which Enter on an empty line ends.
>
> - [ ] A task, whose box is ticked with a click, or here with Ctrl+Enter
> - [x] and one that is done

Ctrl+Shift+8 makes a bulleted list of what is selected, Ctrl+Shift+7 a numbered one, and Ctrl+Shift+9 tasks. The same keys make it ordinary text again.

> [!TIP]
> An alert, which the preview shows as GitHub does.

```csharp
// The preview colours code by its language.
public static int Answer(string question) => question.Length > 0 ? 42 : 0;
```

| Tables | are made | by typing |
| --- | --- | --- |
| a row of cells | and then | Enter |
| Tab goes to | the next cell, | or a new row |

Point at the table for what else can be done with it, or right-click in it. Insert table and Help are in the menu too.

---

![A sample image](sample-image.png)

## Copying and pasting

Select in the tabs to the right, or on a web page, copy, and paste here: rich text becomes markdown. Ctrl+Shift+V pastes only the text, and Ctrl+Shift+Q pastes it as a quote. The Quote button quotes what is selected in the tab that is shown. Right-click for a menu.

## Diagrams

A diagram has an Edit link while the pointer is at it, which opens a window with its source and the diagram, to edit in either. The Diagrams tab has more to copy from.

```mermaid
classDiagram
    direction LR
    class Order {
        +Guid Id
        +Submit() void
    }
    class Customer {
        +string Name
    }
    Customer "1" --> "*" Order : places
```
