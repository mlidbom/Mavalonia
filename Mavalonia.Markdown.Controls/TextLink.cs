using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls;

///<summary>Some text that the application shows as a link where the markdown has none, such as the name of something in its code.</summary>
///<param name="Range">The text, in the <see cref="MarkdownView.PlainText"/> of the view.</param>
///<param name="Target">Where it leads: the <see cref="LinkClickedEventArgs.Target"/> of a click on it.</param>
public readonly record struct TextLink(PlainTextRange Range, string Target)
{
   ///<summary>Literal text to display over <see cref="Range"/>. Copying the label copies the original markdown.</summary>
   ///<remarks>
   /// A nonempty label replaces the text of a range within one block, with no image in it: text outside the links written in the markdown,<br/>
   /// or the whole text of one of them, as <see cref="PlainText.Links"/> gives it. A range over part of such a link keeps its text.<br/>
   /// Over a link written in the markdown, the label leads where that link does, and copying it copies that link as it is written.<br/>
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
}
