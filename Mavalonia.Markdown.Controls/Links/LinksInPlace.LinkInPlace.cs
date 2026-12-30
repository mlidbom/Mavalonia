using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Links;

sealed partial class LinksInPlace
{
   ///<summary>A link that is displayed otherwise than as the text that it's over.</summary>
   ///<param name="Range">The text that it's over.</param>
   ///<param name="Text">What it's displayed as: its label, or else the text that it's over.</param>
   ///<param name="Drawn">The link of the markdown that the application draws there. Null when it draws none.</param>
   readonly record struct LinkInPlace(PlainTextRange Range, string Text, DrawableLink? Drawn);
}
