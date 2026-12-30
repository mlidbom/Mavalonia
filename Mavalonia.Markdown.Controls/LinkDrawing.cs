using Avalonia;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls;

///<summary>What the application draws in place of the text of a link, such as a chip: see <see cref="Rendered.RenderedMarkdownView.DrawLink"/>.</summary>
///<remarks>
/// To a person it's one thing: it's never split over two lines, and it's selected, clicked and, in a <see cref="MarkdownEditor"/>, deleted as a whole.<br/>
/// One drawing is drawn in every place that has the same <see cref="LinkToDraw"/>, and those may be of different widths. So it has to draw what the bounds that it's given have room for, and not what it was measured for last.
///</remarks>
public abstract class LinkDrawing
{
   ///<summary>How large it is where it can be no wider than <paramref name="availableWidth"/>, which is infinite where it can be of any width.</summary>
   ///<remarks>
   /// It's on a line of its own where it doesn't fit beside other text. One that is wider than <paramref name="availableWidth"/> is cut off by the edge of the view.<br/>
   /// One that is higher than a line of text moves the lines above and below it apart.
   ///</remarks>
   public abstract Size Measure(double availableWidth);

   ///<summary>How far below its top the baseline of its text is, which is put on that of the text around it.</summary>
   public abstract double Baseline { get; }

   ///<summary>Draws it.</summary>
   ///<param name="context">What to draw it with.</param>
   ///<param name="bounds">Where to draw it: as large as <see cref="Measure"/> said for the width that there is.</param>
   public abstract void Draw(DrawingContext context, Rect bounds);
}
