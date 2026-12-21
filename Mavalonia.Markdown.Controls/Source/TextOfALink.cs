using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using AvaloniaEdit.Rendering;
using Mavalonia.Markdown.Controls.Links;
using Mavalonia.Markdown.Controls.Rendered;

namespace Mavalonia.Markdown.Controls.Source;

///<summary>Some text of a line of the source view that is shown as a link that the application has there.</summary>
///<remarks>
/// It takes the place of the text that AvaloniaEdit has there, rather than only changing how that looks, so that it looks as the link does over a URL too:<br/>
/// AvaloniaEdit draws a URL as one whatever it's told of how it looks. It's also what has the pointer look like a hand over it.
///</remarks>
sealed class TextOfALink : VisualLineText
{
   ///<summary>In place of <see cref="VisualLineElement.TextRunProperties"/>, which only AvaloniaEdit can set.</summary>
   readonly VisualLineElementTextRunProperties _properties;

   ///<param name="text">The text that it takes the place of.</param>
   ///<param name="looks">How the link looks.</param>
   ///<param name="colourOfLinks">The colour of a link that has none of its own.</param>
   internal TextOfALink(VisualLineText text, LinkLooks looks, IBrush colourOfLinks) : base(text.ParentVisualLine, text.DocumentLength)
   {
      _properties = text.TextRunProperties.Clone();
      _properties.SetForegroundBrush(looks.Foreground ?? colourOfLinks);
      _properties.SetTextDecorations(looks.DrawnUnderline);
   }

   public override TextRun CreateTextRun(int startVisualColumn, ITextRunConstructionContext context)
   {
      var charsBefore = startVisualColumn - VisualColumn;
      var text = context.GetText(ParentVisualLine.StartOffset + RelativeTextOffset + charsBefore, DocumentLength - charsBefore);
      return new TextCharacters(text.Text.AsMemory(text.Offset, text.Count), _properties);
   }

   protected override void OnQueryCursor(PointerEventArgs e)
   {
      if(e.Source is InputElement pointedAt) pointedAt.Cursor = pointedAt.FollowsLinksWith(e.KeyModifiers) ? Cursors.OfALink : Cursors.OfText;
   }
}
