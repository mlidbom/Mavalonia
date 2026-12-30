using Avalonia.Media;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls;

///<summary>Some text that the application shows as a link where the markdown has none, such as the name of something in its code.</summary>
///<param name="Range">The text, in the <see cref="MarkdownView.PlainText"/> of the view.</param>
///<param name="Target">Where it leads: the <see cref="LinkClickedEventArgs.Target"/> of a click on it.</param>
public readonly record struct TextLink(PlainTextRange Range, string Target)
{
   ///<summary>What Copy link in the menu of a <see cref="MarkdownView"/> copies: the <see cref="Target"/>, unless the application says otherwise.</summary>
   ///<remarks>
   /// Set it where <see cref="Target"/> is an address that only the application understands, to what a person can paste elsewhere, such as the full path of a file.<br/>
   /// Over a link written in the markdown, the target of that link is copied, as that is what is clicked there.<br/>
   /// Where links of <see cref="MarkdownView.Links"/> overlap one another, that of the last is copied.
   ///</remarks>
   public string? CopiedTarget { get; init; }

   ///<summary>Literal text to display over <see cref="Range"/>. Copying the label copies the original markdown.</summary>
   ///<remarks>
   /// A nonempty label replaces the text of a range within one block, with no image in it: text outside the links written in the markdown,<br/>
   /// or the whole text of one of them, as <see cref="PlainText.Links"/> gives it. A range over part of such a link keeps its text.<br/>
   /// Over a link written in the markdown, the label leads where that link does, and copying it copies that link as it is written.<br/>
   /// Over one that <see cref="Rendered.RenderedMarkdownView.DrawLink"/> draws, the label isn't seen, but it's what that link is copied as.<br/>
   /// The label is formatted as the first char it replaces is, such as bold.<br/>
   /// Links with overlapping ranges keep the original text so each remains reachable by its own range.
   ///</remarks>
   public string? Label { get; init; }

   ///<summary>How it's underlined: <see cref="LinkUnderline.Solid"/>, as the links written in the markdown are, unless the application says otherwise.</summary>
   ///<remarks>
   /// It's underlined so wherever it is: in text and in code, with a <see cref="Label"/> or without, and over a link written in the markdown,<br/>
   /// whose own underline it takes the place of.<br/>
   /// Links side by side each keep their own, so a name can be underlined part dotted and part solid.<br/>
   /// Where links of <see cref="MarkdownView.Links"/> overlap one another, the last is underlined as it says, as it's the one that is clicked there.
   ///</remarks>
   public LinkUnderline Underline { get; init; }

   ///<summary>The colour its text is drawn in: the view's <see cref="Rendered.RenderedMarkdownView.LinkForeground"/>, as the links written in the markdown are, unless the application says otherwise.</summary>
   ///<remarks>
   /// It's drawn so wherever it is: in text and in code, coloured code too, with a <see cref="Label"/> or without, and over a link written in the markdown,<br/>
   /// whose colour it takes the place of.<br/>
   /// Links side by side each keep their own, so a name can be drawn part in one colour and part in another.<br/>
   /// Where links of <see cref="MarkdownView.Links"/> overlap one another, the last is drawn in its colour, as it's the one that is clicked there.<br/>
   /// It doesn't follow the theme, as the colour of links that the view takes from the theme does: when the theme changes, set the links again in colours for the new one.<br/>
   /// To draw a background behind it too, give <see cref="MarkdownView.Highlights"/> a <see cref="TextHighlight"/> over its <see cref="Range"/>.
   ///</remarks>
   public IBrush? Foreground { get; init; }
}
