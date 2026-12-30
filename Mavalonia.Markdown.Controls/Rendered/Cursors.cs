using Avalonia.Input;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>What the pointer looks like.</summary>
static class Cursors
{
   internal static readonly Cursor OfText = new(StandardCursorType.Ibeam);
   internal static readonly Cursor OfALink = new(StandardCursorType.Hand);
   internal static readonly Cursor OfAButton = new(StandardCursorType.Arrow);

   ///<summary>Of what a person drags sideways, to divide a width.</summary>
   internal static readonly Cursor OfDivider = new(StandardCursorType.SizeWestEast);
}
