using Mavalonia.Markdown.Differences;

namespace Mavalonia.Markdown.Controls.Rendered.Diffs;

///<summary>Has each hunk of a diff start at the same height on both sides, by space above its header on the side where it would start higher up.</summary>
///<remarks>Only in a diff that is seen as a whole: that space would keep a person from seeing what a side looks like where a hunk is long, and there the two sides are kept level as they're scrolled.</remarks>
sealed class HunkLeveling
{
   readonly MarkdownDifference _difference;
   readonly DiffSideView _before;
   readonly DiffSideView _after;

   internal HunkLeveling(MarkdownDifference difference, DiffSideView before, DiffSideView after) => (_difference, _before, _after) = (difference, before, after);

   ///<param name="maxHeight">How high a side can be for all of it to be seen.</param>
   internal void Level(double maxHeight)
   {
      var (sideBefore, sideAfter) = (new LeveledSide(_before), new LeveledSide(_after));
      foreach(var (headerBefore, headerAfter) in FindHeadersOnBothSides())
      {
         var distance = sideAfter.GetTop(headerAfter) - sideBefore.GetTop(headerBefore);
         if(distance > 0) sideBefore.AddSpaceAbove(headerBefore, distance);
         else if(distance < 0) sideAfter.AddSpaceAbove(headerAfter, -distance);
      }

      if(Math.Max(sideBefore.Height, sideAfter.Height) > maxHeight) return;
      sideBefore.ShowSpace();
      sideAfter.ShowSpace();
   }

   ///<returns>The numbers of the two headers of each hunk that has one on both sides, each counted in its version.</returns>
   IEnumerable<(int Before, int After)> FindHeadersOnBothSides()
   {
      var (numberBefore, numberAfter) = (0, 0);
      foreach(var header in _difference.Headers)
      {
         if(header.IsOnBothSides) yield return (numberBefore, numberAfter);
         if(!header.Before.IsEmpty) numberBefore++;
         if(!header.After.IsEmpty) numberAfter++;
      }
   }

   ///<summary>A side, with the space that is added above its headers, from the first to the last. The view shows none until <see cref="ShowSpace"/>.</summary>
   sealed class LeveledSide
   {
      readonly DiffSideView _view;
      readonly IReadOnlyList<double> _headerTops;
      readonly double _heightWithoutSpace;
      readonly Dictionary<int, double> _spaceAboveHeaders = [];

      internal LeveledSide(DiffSideView view)
      {
         _view = view;
         view.ExtraSpaceAboveHeaders = new Dictionary<int, double>();
         (_headerTops, _heightWithoutSpace) = (view.FindHeaderTops(), view.FindHeight());
      }

      double AddedSpace => _spaceAboveHeaders.Values.Sum();

      internal double Height => _heightWithoutSpace + AddedSpace;

      ///<returns>How far below the top the header is that has <paramref name="number"/>, which is after those that space is added above.</returns>
      internal double GetTop(int number) => _headerTops[number] + AddedSpace;

      internal void AddSpaceAbove(int number, double space) => _spaceAboveHeaders.Add(number, space);

      internal void ShowSpace() => _view.ExtraSpaceAboveHeaders = _spaceAboveHeaders;
   }
}
