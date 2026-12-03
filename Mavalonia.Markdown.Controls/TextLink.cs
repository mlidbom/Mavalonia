using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls;

///<summary>Some text that the application shows as a link where the markdown has none, such as the name of something in its code.</summary>
///<param name="Range">The text, in the <see cref="MarkdownView.PlainText"/> of the view.</param>
///<param name="Target">Where it leads: the <see cref="LinkClickedEventArgs.Target"/> of a click on it.</param>
public readonly record struct TextLink(PlainTextRange Range, string Target)
{
   ///<summary>Literal text to display over <see cref="Range"/>. Copying the label copies the original markdown.</summary>
   ///<remarks>A nonempty label replaces a range within one block, outside links and images written in the markdown.
   /// Links with overlapping ranges keep the original text so each remains reachable by its own range.</remarks>
   public string? Label { get; init; }
}
