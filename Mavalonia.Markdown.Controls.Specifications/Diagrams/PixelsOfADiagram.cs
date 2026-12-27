namespace Mavalonia.Markdown.Controls.Specifications.Diagrams;

///<summary>The pixels that a diagram is drawn on, in the light theme, where its text is black.</summary>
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

   internal int Width => _rows[0].Count;

   ///<summary>The width of the line of text with the most black pixels in one row.</summary>
   internal int WidthOfTheLongestText
   {
      get
      {
         const int rowsOnEitherSide = 4;
         var rowWithTheMostText = Enumerable.Range(0, _rows.Count).MaxBy(row => _rows[row].Count(IsOfText));
         var columnsOfText = _rows.Skip(rowWithTheMostText - rowsOnEitherSide)
                                  .Take(2 * rowsOnEitherSide + 1)
                                  .SelectMany(row => Enumerable.Range(0, row.Count).Where(column => IsOfText(row[column])))
                                  .ToList();
         return columnsOfText.Max() - columnsOfText.Min() + 1;
      }
   }

   static bool IsOfText(int differenceFromWhite) => differenceFromWhite > 550; // Text is black. The lines around it are gray, which differs by 500.
}
