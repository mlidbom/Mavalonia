using System.Xml.Linq;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.SkiaDrawing.Texts;

///<summary>Some text of an <see cref="SvgText"/> that looks the same.</summary>
///<param name="Runs">What it's drawn as.</param>
///<param name="Attributes">Its looks, where they aren't those of all of the text: of the elements around it, from the outermost in.</param>
sealed record SvgTextPart(IReadOnlyList<TextRun> Runs, IReadOnlyList<XAttribute> Attributes)
{
   internal double Width => Runs.Sum(it => it.Width);
}
