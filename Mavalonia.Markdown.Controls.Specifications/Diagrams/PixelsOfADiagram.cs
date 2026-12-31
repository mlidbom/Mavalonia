namespace Mavalonia.Markdown.Controls.Specifications.Diagrams;

///<summary>The pixels that a diagram is drawn on, in the light theme, where its text is nearly black.</summary>
class PixelsOfADiagram
{
   ///<summary>How much each pixel of each row differs from white, from the top row down and each row from its left.</summary>
   readonly IReadOnlyList<IReadOnlyList<int>> _rows;

   PixelsOfADiagram(IReadOnlyList<IReadOnlyList<int>> rows) => _rows = rows;

   ///<summary>Those of the diagram of <paramref name="description"/>, which is drawn in <paramref name="view"/>.</summary>
   internal static PixelsOfADiagram In(ViewInAWindow view, string description)
   {
      var white = new ViewInAWindow("").Window.RenderFrame();
      return new PixelsOfADiagram(view.Window.RenderFrame().DifferencesFrom(white, view.PixelsOf(description)));
   }

   int Width => _rows[0].Count;

   ///<summary>How many pixels there are on either side of the text.</summary>
   internal (int Left, int Right) RoomBesideTheText
   {
      get
      {
         var columns = ColumnsWithTextIn(_rows);
         return (columns[0], Width - columns[^1] - 1);
      }
   }

   ///<summary>How many words there are on the line of text with the most black pixels in one row.</summary>
   internal int WordsOnTheLongestLine
   {
      get
      {
         const int rowsOnEitherSide = 20;
         const int leastSpaceBetweenWords = 8; // Where text is three times as large as usual.
         var rowWithTheMostText = Enumerable.Range(0, _rows.Count).MaxBy(row => _rows[row].Count(IsOfText));
         var columns = ColumnsWithTextIn(_rows.Skip(rowWithTheMostText - rowsOnEitherSide).Take(2 * rowsOnEitherSide + 1));
         return 1 + columns.Zip(columns.Skip(1)).Count(it => it.Second - it.First > leastSpaceBetweenWords);
      }
   }

   ///<summary>From left to right.</summary>
   static IReadOnlyList<int> ColumnsWithTextIn(IEnumerable<IReadOnlyList<int>> rows) => [..rows.SelectMany(row => Enumerable.Range(0, row.Count).Where(column => IsOfText(row[column]))).Distinct().Order()];

   ///<summary>Text is nearly black. The lines around it are purple, which differs by 300 at most.</summary>
   static bool IsOfText(int differenceFromWhite) => differenceFromWhite > 450;
}
