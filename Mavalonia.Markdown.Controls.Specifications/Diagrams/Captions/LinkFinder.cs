using Avalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Captions;

///<summary>
/// Finds the links in <paramref name="area"/> of a window by trying points in it.<br/>
/// It tries as few as it can, as headless Avalonia renders a frame each time that the pointer moves: some points far from each other, and more only along the edges of the links that those are on.
///</summary>
///<param name="area">Where to look.</param>
///<param name="targetAt">Where the link at a point leads. Null when none is there.</param>
sealed class LinkFinder(Rect area, Func<Point, string?> targetAt)
{
   ///<summary>How exactly the edges of a link are found, in pixels.</summary>
   const int Step = 3;

   ///<summary>No link is narrower or lower than this many steps, so it's enough to try one point in as many to find each.</summary>
   const int StepsAcrossTheSmallestLink = 4;

   readonly int _columns = StepsIn(area.Width);
   readonly int _rows = StepsIn(area.Height);

   ///<summary>The links, from the top. One that is on several lines may be found as several.</summary>
   internal IReadOnlyList<ShownLink> Find()
   {
      var links = new List<ShownLink>();
      foreach(var row in FarFromEachOther(_rows))
      {
         foreach(var column in FarFromEachOther(_columns))
         {
            if(!links.Any(it => it.Bounds.Contains(PointAt(column, row))) && targetAt(PointAt(column, row)) is {} target)
               links.Add(new ShownLink(target, BoundsAround(column, row, target)));
         }
      }

      return links;
   }

   Rect BoundsAround(int column, int row, string target)
   {
      return new Rect(PointAt(LastColumn(-1), LastRow(-1)), PointAt(LastColumn(1), LastRow(1)));

      int LastColumn(int direction) => LastOnTheLink(column, direction, _columns, it => PointAt(it, row));
      int LastRow(int direction) => LastOnTheLink(row, direction, _rows, it => PointAt(column, it));

      int LastOnTheLink(int start, int direction, int count, Func<int, Point> pointAt)
      {
         var last = start;
         while(last + direction >= 0 && last + direction < count && targetAt(pointAt(last + direction)) == target) last += direction;
         return last;
      }
   }

   ///<summary>Those at both ends are among them, so that a link that is only partly in the area is found too.</summary>
   static IEnumerable<int> FarFromEachOther(int count) => Enumerable.Range(0, count).Where(it => it % StepsAcrossTheSmallestLink == 0 || it == count - 1);

   Point PointAt(int column, int row) => area.TopLeft + new Point(1 + column * Step, 1 + row * Step);

   static int StepsIn(double length) => Math.Max(0, (int)Math.Ceiling((length - 1) / Step));
}
