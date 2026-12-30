using Avalonia;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;

///<summary>The text of a block, laid out in lines. Its <see cref="ColoursOfAText"/>, those of code and of the links that the application shows, are drawn on the lines that it's laid out in without them, so that they change no sizes.</summary>
///<remarks>
/// Laid out in its colours, code would be wrapped elsewhere: Avalonia looks for where a line may end inside each stretch of one colour alone.
/// And links that the application shows anew, as it learns of more, would move where the lines of text end.
/// </remarks>
class LaidOutText : IDisposable
{
   readonly RunsOfABlock _runs;
   readonly TextLayout _layout;

   ///<summary>Null until the text is drawn in colours.</summary>
   LinesInColours? _linesInColours;

   internal LaidOutText(RunsOfABlock runs, double width)
   {
      _runs = runs;
      _layout = new TextLayout(runs.Text, runs.PropertiesOfTheParagraph(TextWrapping.Wrap), maxWidth: width);
   }

   internal double Height => _layout.Height;
   internal double Baseline => _layout.Baseline;
   internal double WidthIncludingTrailingWhitespace => _layout.WidthIncludingTrailingWhitespace;

   internal IReadOnlyList<TextLine> Lines => _layout.TextLines;

   ///<summary>Whether a line ends where the text has no line break.</summary>
   internal bool IsWrapped => Lines.SkipLast(1).Any(it => it.NewLineLength == 0);

   ///<summary>Whether any image in it is drawn smaller than it is, as there's no room for all of its width.</summary>
   internal bool HasAnImageMadeSmaller => DrawnObjects.Any(it => it.Object is DrawnImage { IsMadeSmaller: true });

   ///<summary>What is drawn instead of some of the chars, such as images, and where it is: on the baseline of its line, whose height may be that of a higher one.</summary>
   internal IReadOnlyList<(DrawnObject Object, Rect Bounds)> DrawnObjects => field ??= [..FindDrawnObjects()];

   IEnumerable<(DrawnObject Object, Rect Bounds)> FindDrawnObjects()
   {
      var top = 0.0;
      foreach(var line in Lines)
      {
         var baseline = top + line.Baseline;
         foreach(var drawn in line.TextRuns.OfType<DrawnObject>()) yield return (drawn, new Rect(new Point(LeftOf(drawn), baseline - drawn.Baseline), drawn.Size));
         top += line.Height;
      }

      double LeftOf(DrawnObject drawn) => BoundsOf(drawn.Start, drawn.End).First().Left;
   }

   ///<summary>The number of the line that a caret before the character at <paramref name="index"/> is on.</summary>
   internal int NumberOfTheLineAt(int index) => _layout.GetLineIndexFromCharacterIndex(index, trailingEdge: false);

   ///<summary>The characters of the lines between <paramref name="top"/> and <paramref name="bottom"/>, both as far below the top of the text, also of those that are only partly between them.</summary>
   internal (int Start, int End) FindCharactersBetween(double top, double bottom)
   {
      var (start, end, lineTop) = (0, 0, 0.0);
      foreach(var line in Lines)
      {
         if(lineTop >= bottom) break;

         end += line.Length;
         lineTop += line.Height;
         if(lineTop <= top) start = end;
      }

      return (start, end);
   }

   ///<summary>Where the characters from <paramref name="start"/> up to <paramref name="end"/> are: a rectangle for each line of them.</summary>
   internal IEnumerable<Rect> BoundsOf(int start, int end)
   {
      if(_runs.BoxBeforeTheText is not {} box || start >= box.Length) return BoundsInTheText(start, end);

      var left = box.LeftOf(start);
      var onTheFirstLine = new Rect(left, 0, box.LeftOf(Math.Min(end, box.Length)) - left, Lines[0].Height);
      if(end <= box.Length) return [onTheFirstLine];

      return BoundsInTheText(box.Length, end).ToList() is [{ Top: 0 } first, ..var onOtherLines] ? [first.Union(onTheFirstLine), ..onOtherLines] : [onTheFirstLine, ..BoundsInTheText(box.Length, end)];
   }

   IEnumerable<Rect> BoundsInTheText(int start, int end) => _layout.HitTestTextRange(start, end - start);

   ///<summary>Where the character at <paramref name="index"/> is.</summary>
   internal Rect BoundsAt(int index) => _runs.BoxBeforeTheText is {} box && index < box.Length ? BoundsOf(index, index + 1).First() : _layout.HitTestTextPosition(index);

   ///<summary>How wide <paramref name="spaces"/> would be, were they shown in the text.</summary>
   internal double WidthOfSpaces(string spaces)
   {
      using var layout = new TextLayout(_runs.TextOfSpaces(spaces), _runs.PropertiesOfTheParagraph(TextWrapping.NoWrap));
      return layout.WidthIncludingTrailingWhitespace;
   }

   ///<summary>Draws the lines that are in <paramref name="viewport"/>, in <paramref name="colours"/> when there are any.</summary>
   internal void Draw(DrawingContext context, Point origin, ColoursOfAText colours, Rect viewport)
   {
      var top = origin.Y;
      foreach(var (number, line) in Lines.Index())
      {
         if(top < viewport.Bottom && top + line.Height > viewport.Top) (colours.AreAny ? LinesIn(colours)[number] : line)?.Draw(context, new Point(origin.X, top));
         top += line.Height;
      }
   }

   LinesInColours LinesIn(ColoursOfAText colours)
   {
      if(_linesInColours is not null && _linesInColours.Colours == colours) return _linesInColours;

      _linesInColours?.Dispose();
      return _linesInColours = new LinesInColours(_runs, colours, Lines);
   }

   public void Dispose()
   {
      _linesInColours?.Dispose();
      _layout.Dispose();
   }
}
