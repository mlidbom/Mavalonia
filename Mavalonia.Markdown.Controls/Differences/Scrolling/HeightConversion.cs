namespace Mavalonia.Markdown.Controls.Differences.Scrolling;

///<summary>Converts the heights in one version to the common ones of a <see cref="VersionAlignment"/>, and back.</summary>
sealed class HeightConversion
{
   ///<summary>By how much a height can be off, as Avalonia places views at whole pixels.</summary>
   const double Rounding = 1;

   readonly IReadOnlyList<Point> _points;

   ///<param name="points">At least the start and the end, from the top to the bottom. The heights between two of them are converted evenly.</param>
   public HeightConversion(IReadOnlyList<Point> points) => _points = points;

   public double ConvertToCommon(double height) => Convert(height, it => it.Height, it => it.Common);

   public double ConvertFromCommon(double common) => Convert(common, it => it.Common, it => it.Height);

   double Convert(double height, Func<Point, double> from, Func<Point, double> to)
   {
      if(height > from(_points[^1]) - Rounding) return to(_points[^1]); // Also when only the other version goes on there, so that both end together.
      var next = Math.Max(1, _points.TakeWhile(it => from(it) < height).Count());
      var (start, end) = (_points[next - 1], _points[next]);
      var length = from(end) - from(start);
      return length > 0 ? to(start) + (height - from(start)) / length * (to(end) - to(start)) : to(start);
   }

   ///<param name="Height">One in the version.</param>
   ///<param name="Common">The common height that it is level with.</param>
   public readonly record struct Point(double Height, double Common);
}
