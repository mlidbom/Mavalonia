using Avalonia.Media;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Controls;

///<summary>Some of the markdown of a <see cref="MarkdownEditor"/> that is marked out, such as what a search has found.</summary>
///<param name="Range">The markdown, in the <see cref="MarkdownEditor.Document"/>.</param>
///<param name="Background">What is drawn behind it, in either view.</param>
public readonly record struct SourceHighlight(SourceRange Range, IBrush Background)
{
   ///<summary>Where it is after <paramref name="replacement"/>, over the same text: see <see cref="SourceRangeEX.extension(SourceRange).MovedBy"/>. Null when all of its text is removed.</summary>
   internal SourceHighlight? MovedBy(OffsetChangeMapEntry replacement) => Range.MovedBy(replacement) is { Length: > 0 } moved ? this with { Range = moved } : null;
}
