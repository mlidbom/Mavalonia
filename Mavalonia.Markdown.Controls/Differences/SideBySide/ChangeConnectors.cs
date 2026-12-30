using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Mavalonia.Markdown.Differences;
using Mavalonia.Markdown.Differences.Changes;
using Mavalonia.Markdown.Differences.Versions;

namespace Mavalonia.Markdown.Controls.Differences.SideBySide;

///<summary>Goes between two versions, and connects each change in the one with its place in the other, and the header of each hunk with that in the other.</summary>
sealed class ChangeConnectors : Control
{
   readonly VersionView _before;
   readonly VersionView _after;
   readonly MarkdownDifference _difference;

   internal ChangeConnectors(VersionView before, VersionView after, MarkdownDifference difference)
   {
      (_before, _after, _difference) = (before, after, difference);
      ClipToBounds = true;
      foreach(var version in (VersionView[])[before, after])
      {
         version.LinesPlaced += InvalidateVisual;
         version.Scrolled += InvalidateVisual;
      }

      ActualThemeVariantChanged += (_, _) => InvalidateVisual();
   }

   public override void Render(DrawingContext context)
   {
      if(!_before.IsLaidOut || !_after.IsLaidOut) return; // Avalonia also renders a view that it hasn't laid out because it is hidden.

      foreach(var header in _difference.Headers.Where(it => it.IsOnBothSides)) Connect(header.Before, header.After, DifferenceColors.Header);
      foreach(var change in _difference.Changes) Connect(change.Before, change.After, GetColor(change));

      void Connect(LineSpan before, LineSpan after, ThemeBrush color)
      {
         var (visibleBefore, visibleAfter) = (_before.GetVisibleRange(before), _after.GetVisibleRange(after));
         var isOutOfSight = Math.Max(visibleBefore.Bottom, visibleAfter.Bottom) < 0 || Math.Min(visibleBefore.Top, visibleAfter.Top) > Bounds.Height;
         if(!isOutOfSight) context.DrawGeometry(color.GetFor(ActualThemeVariant), pen: null, CreateBand(visibleBefore, visibleAfter));
      }
   }

   static ThemeBrush GetColor(ChangedLines change) => change switch
   {
      { IsReplacement: true }  => DifferenceColors.ReplacementConnector,
      { Before.IsEmpty: true } => DifferenceColors.AdditionConnector,
      _                        => DifferenceColors.RemovalConnector
   };

   StreamGeometry CreateBand(VerticalRange before, VerticalRange after)
   {
      var (right, middle) = (Bounds.Width, Bounds.Width / 2);
      var band = new StreamGeometry();
      using var outline = band.Open();
      outline.BeginFigure(new Point(0, before.Top), isFilled: true);
      outline.CubicBezierTo(new Point(middle, before.Top), new Point(middle, after.Top), new Point(right, after.Top));
      outline.LineTo(new Point(right, after.Bottom));
      outline.CubicBezierTo(new Point(middle, after.Bottom), new Point(middle, before.Bottom), new Point(0, before.Bottom));
      outline.EndFigure(isClosed: true);
      return band;
   }
}
