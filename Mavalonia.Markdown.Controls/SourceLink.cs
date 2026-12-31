using Avalonia.Media;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Controls;

///<summary>Some of the markdown of a <see cref="MarkdownEditor"/> that the application shows as a link where the markdown has none, such as a path.</summary>
///<param name="Range">The markdown, in the <see cref="MarkdownEditor.Document"/>.</param>
///<param name="Target">Where it leads: the <see cref="LinkClickedEventArgs.Target"/> of a click on it.</param>
public readonly record struct SourceLink(SourceRange Range, string Target)
{
   ///<summary>How it's underlined, in either view: <see cref="LinkUnderline.Solid"/>, as the links written in the markdown are in the rendered view, unless the application says otherwise.</summary>
   ///<remarks>Where links of <see cref="MarkdownEditor.Links"/> overlap one another, the last is underlined as it says.</remarks>
   public LinkUnderline Underline { get; init; }

   ///<summary>The colour its text is drawn in, in either view: that of the links written in the markdown in the rendered view, <see cref="Rendered.RenderedMarkdownView.LinkForeground"/>, unless the application says otherwise.</summary>
   ///<remarks>
   /// Where links of <see cref="MarkdownEditor.Links"/> overlap one another, the last is drawn in its colour.<br/>
   /// It doesn't follow the theme, as the colour of links that the editor takes from the theme does: when the theme changes, set the links again in colours for the new one.
   ///</remarks>
   public IBrush? Foreground { get; init; }

   ///<summary>Where it is after <paramref name="replacement"/>, over the same text. Null when that text is changed, as <see cref="Target"/> was found for the text that it was.</summary>
   internal SourceLink? MovedBy(OffsetChangeMapEntry replacement) => Range.IsChangedBy(replacement) ? null : this with { Range = Range.MovedBy(replacement) };
}
