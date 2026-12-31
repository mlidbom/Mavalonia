namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.SkiaDrawing.Texts;

///<summary>A line of an <see cref="SvgText"/>.</summary>
sealed class SvgTextLine
{
   readonly List<SvgTextPart> _parts = [];

   ///<param name="x">Where the SVG places it.</param>
   ///<param name="y">Where the SVG places it.</param>
   internal SvgTextLine(double x, double y) => (X, Y) = (x, y);

   internal double X { get; }
   internal double Y { get; }

   internal IReadOnlyList<SvgTextPart> Parts => _parts;

   internal double Width => _parts.Sum(it => it.Width);

   ///<summary>Whether all of it looks the same, and is drawn at once.</summary>
   internal bool IsUniform => _parts is [{ Runs.Count: <= 1 }];

   internal void Add(SvgTextPart part) => _parts.Add(part);
}
