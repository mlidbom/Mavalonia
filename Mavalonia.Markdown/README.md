# Mavalonia.Markdown

Finds the errors in a markdown text before it's stored or shown, such as a Mermaid diagram that can't be drawn:

```csharp
using Mavalonia.Markdown.Validation;

IReadOnlyList<MarkdownError> errors = await MarkdownValidator.FindErrorsAsync(markdown);
```

Each error has a line and a column of the whole text, and a message that often says how to correct it:

> Line 14, column 11: Expected label text or `]`, got `(`; to use brackets in a label, put it in quotes, e.g. `A["a (b)"]`.

It can be called on any thread, and needs neither a user interface nor a browser: Mermaid itself runs in [Jint](https://github.com/sebastienros/jint), a
JavaScript engine in .NET. Any other text is valid markdown, so there is nothing else to find.

The package [Mavalonia](https://www.nuget.org/packages/Mavalonia), which has controls for writing and reading markdown in
applications built on Avalonia, is built on this one. An application that uses the controls gets it with them.
