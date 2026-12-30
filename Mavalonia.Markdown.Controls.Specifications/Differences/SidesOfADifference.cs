using Avalonia;
using Avalonia.Media;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Specifications.Differences;

///<summary>What a person sees of a <see cref="SideBySideDifferenceView"/> in a light theme.</summary>
class SidesOfADifference
{
   static readonly Color Red = Color.Parse("#FBE6E4");
   static readonly Color Green = Color.Parse("#E3F4E6");

   readonly SideBySideDifferenceView _view;
   readonly HeadlessWindow _window;

   internal SidesOfADifference(SideBySideDifferenceView view, HeadlessWindow window) => (_view, _window) = (view, window);

   internal MarkdownView Before => _view.Before!;
   internal MarkdownView After => _view.After!;

   ///<summary>
   /// The lines of the former version, as in <c>- Lock [what] names</c>: with a minus where the line is on red, a plus where it's on green, and an equals sign where it's on neither,<br/>
   /// and with the words in brackets that are highlighted. None when there is no such version.
   ///</summary>
   internal IReadOnlyList<string> LinesBefore => _view.Before is {} before ? Describe(before) : [];

   ///<summary>Those of the other version: see <see cref="LinesBefore"/>.</summary>
   internal IReadOnlyList<string> LinesAfter => _view.After is {} after ? Describe(after) : [];

   ///<summary>What both sides have: see <see cref="LinesBefore"/>.</summary>
   internal (IReadOnlyList<string> Before, IReadOnlyList<string> After) Lines => (LinesBefore, LinesAfter);

   IReadOnlyList<string> Describe(MarkdownView version)
   {
      var frame = _window.RenderFrame();
      var start = 0;
      var lines = new List<string>();
      foreach(var line in version.PlainText.Value.Split('\n'))
      {
         var heights = version.GetVerticalRange(new PlainTextRange(start, line.Length));
         var leftOfTheText = _window.PointOf(version, new Point(2, (heights.Top + heights.Bottom) / 2));
         lines.Add($"{SignOf(frame.ColorAt(PixelPoint.FromPoint(leftOfTheText, scale: 1)))} {WithTheHighlightedWordsMarked(version, line, start)}");
         start += line.Length + 1;
      }

      return lines;
   }

   static string SignOf(Color color) => color == Red ? "-" : color == Green ? "+" : "=";

   static string WithTheHighlightedWordsMarked(MarkdownView version, string line, int start) =>
      version.Highlights.Select(it => it.Range).Where(it => it.Start >= start && it.End <= start + line.Length).OrderByDescending(it => it.Start)
             .Aggregate(line, (marked, it) => marked.Insert(it.End - start, "]").Insert(it.Start - start, "["));

   ///<summary>How far <paramref name="text"/> is below the top of the window on either side, where it's first shown.</summary>
   internal (double Before, double After) HeightsOf(string text) => (HeightOf(Before, text), HeightOf(After, text));

   double HeightOf(MarkdownView version, string text) => _window.PointOf(version, BoundsOf(version, text).TopLeft).Y;

   static Rect BoundsOf(MarkdownView version, string text) => version.BoundsOf(new PlainTextRange(version.PlainText.Value.IndexOf(text, StringComparison.Ordinal), text.Length))[0];

   ///<summary>Where <paramref name="text"/> is first shown of <paramref name="version"/> in the window.</summary>
   internal Rect InTheWindow(MarkdownView version, string text)
   {
      var bounds = BoundsOf(version, text);
      return new Rect(_window.PointOf(version, bounds.TopLeft), bounds.Size);
   }
}
