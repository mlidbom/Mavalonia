using Mavalonia.Markdown.Differences;
using Mavalonia.Markdown.Differences.Versions;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Controls.Differences;

///<summary>Where the lines of a <see cref="RenderedVersion"/> are in the view that renders it. Each extends halfway to the next, but for the headers of hunks, which are apart from the code around them.</summary>
sealed class LineBoundaries
{
   ///<summary>That of the mark where lines are missing.</summary>
   const double MarkThickness = 2;

   ///<summary>How far a header extends above and below its text.</summary>
   const double HeaderPadding = 3;

   readonly IReadOnlyList<Line> _lines;

   ///<param name="version">Has the lines.</param>
   ///<param name="view">Renders the <paramref name="version"/>, and has been laid out.</param>
   internal LineBoundaries(ComparedVersion version, MarkdownView view)
   {
      Height = view.Bounds.Height;
      var texts = version.Version.Lines.Select(it => view.GetBoundsOfLine(it.Range)).ToList();
      var headers = version.Headers.SelectMany(it => Enumerable.Range(it.Start, it.Count)).ToHashSet();
      _lines = [..texts.Select((text, number) => new Line(FindTop(number), FindBottom(number), text.Right))];

      double FindTop(int number) => (IsAfterHeader: headers.Contains(number - 1), IsHeader: headers.Contains(number)) switch
      {
         { IsHeader: true, IsAfterHeader: false } => texts[number].Top - HeaderPadding,
         { IsHeader: false, IsAfterHeader: true } => texts[number - 1].Bottom + HeaderPadding,
         _ => number == 0 ? 0 : (texts[number - 1].Bottom + texts[number].Top) / 2
      };

      double FindBottom(int number) => number + 1 == texts.Count                                  ? Height
                                     : headers.Contains(number + 1) && !headers.Contains(number) ? Math.Min(texts[number].Bottom + HeaderPadding, FindTop(number + 1))
                                                                                                   : FindTop(number + 1);
   }

   ///<summary>That of all lines together.</summary>
   internal double Height { get; }

   ///<returns>Where the <paramref name="lines"/> are. Has no height for the place between two.</returns>
   internal VerticalRange GetRange(LineSpan lines)
   {
      if(!lines.IsEmpty) return new VerticalRange(_lines[lines.Start].Top, _lines[lines.End - 1].Bottom);
      var place = lines.Start > 0 ? _lines[lines.Start - 1].Bottom : 0;
      return new VerticalRange(place, place);
   }

   ///<returns>How far to the right the text of the lines in <paramref name="range"/> reaches, also of those that are only partly in it. 0 when none is.</returns>
   internal double GetRightEdge(VerticalRange range) => FindLinesIn(range).Select(it => it.RightEdge).DefaultIfEmpty().Max();

   IEnumerable<Line> FindLinesIn(VerticalRange range) => _lines.Skip(_lines.BinarySearchForTheFirst(it => it.Bottom > range.Top)).TakeWhile(it => it.Top < range.Bottom);

   ///<returns>Where the <paramref name="lines"/> are, or, when they are missing here, the mark that is in their place.</returns>
   internal VerticalRange GetMarkedRange(LineSpan lines)
   {
      var range = GetRange(lines);
      return lines.IsEmpty ? new VerticalRange(0, MarkThickness).MoveBy(Math.Clamp(range.Top - MarkThickness / 2, 0, Height - MarkThickness)) : range;
   }

   ///<param name="Top">Where it starts, as far below the top of the view.</param>
   ///<param name="Bottom">Where it ends.</param>
   ///<param name="RightEdge">How far to the right its text reaches.</param>
   readonly record struct Line(double Top, double Bottom, double RightEdge);
}
