using Avalonia.Input;
using Mavalonia.Markdown.Differences.Changes;

namespace Mavalonia.Markdown.Controls.Differences.Scrolling;

///<summary>Keeps two versions level as a person scrolls: a line that both have is at the same height in the middle of the views, and gradually further up or down at the start and the end. Sideways, both are scrolled as far.</summary>
sealed class SynchronizedScrolling
{
   ///<summary>As far as Avalonia scrolls for one notch of the wheel.</summary>
   const double WheelStep = 50;

   readonly VersionView _before;
   readonly VersionView _after;
   readonly IReadOnlyList<ChangedLines> _changes;

   ///<summary>Null until the views have been laid out.</summary>
   VersionAlignment? _alignment;

   ///<summary>How much of the <see cref="VersionAlignment.CommonHeight"/> is above what a person sees.</summary>
   double _commonOffset;

   bool _areLinesMoved;
   bool _isScrolling;

   internal SynchronizedScrolling(VersionView before, VersionView after, IReadOnlyList<ChangedLines> changes)
   {
      (_before, _after, _changes) = (before, after, changes);
      foreach(var version in (VersionView[])[before, after])
      {
         version.LinesPlaced += () => _areLinesMoved = true;
         version.Scrolled += () => FollowUnlessScrolling(version);
      }

      before.LayoutUpdated += (_, _) => AlignMovedLines();
   }

   double ScrollableCommonHeight => Math.Max(0, _alignment!.CommonHeight - _before.Viewport.Height);

   ///<summary>Scrolls through all that either version has, whichever of them the pointer is over. At the start and the end of that, the wheel scrolls what the versions are in.</summary>
   internal void TurnWheel(PointerWheelEventArgs wheel)
   {
      var isSideways = wheel.Delta.Y == 0 || wheel.KeyModifiers.HasFlag(KeyModifiers.Shift);
      if(_alignment is null || isSideways) return;

      var offsetBefore = _commonOffset;
      ScrollBothTo(_commonOffset - wheel.Delta.Y * WheelStep);
      wheel.Handled = !_commonOffset.Equals(offsetBefore);
   }

   void AlignMovedLines()
   {
      if(!_areLinesMoved) return;
      _areLinesMoved = false;
      _alignment = new VersionAlignment(_changes.Select(it => (_before.Boundaries.GetRange(it.Before), _after.Boundaries.GetRange(it.After))), _before.Boundaries.Height, _after.Boundaries.Height);
      ScrollBothTo(_commonOffset);
   }

   void ScrollBothTo(double commonOffset)
   {
      _commonOffset = Math.Clamp(commonOffset, 0, ScrollableCommonHeight);
      var levelInView = GetLevelInView(_commonOffset, ScrollableCommonHeight);
      Scroll([_before, _after], _commonOffset + levelInView, levelInView);
   }

   ///<summary>Follows the person, who has scrolled one version alone, such as by its scroll bar.</summary>
   void FollowUnlessScrolling(VersionView scrolled)
   {
      if(_isScrolling || _alignment is null) return;
      var levelInView = GetLevelInView(scrolled.VerticalOffset, scrolled.ScrollableHeight);
      var commonHeight = GetHeights(scrolled).ConvertToCommon(scrolled.VerticalOffset + levelInView);
      _commonOffset = Math.Clamp(commonHeight - levelInView, 0, ScrollableCommonHeight);
      var other = scrolled == _before ? _after : _before;
      Scroll([other], commonHeight, levelInView);
      ScrollSideways(other, scrolled.Offset.X);
   }

   ///<summary>Scrolls the <paramref name="versions"/> so that what is at <paramref name="commonHeight"/> is at <paramref name="levelInView"/>.</summary>
   void Scroll(IEnumerable<VersionView> versions, double commonHeight, double levelInView)
   {
      _isScrolling = true;
      foreach(var version in versions) version.ScrollTo(GetHeights(version).ConvertFromCommon(commonHeight) - levelInView);
      _isScrolling = false;
   }

   void ScrollSideways(VersionView version, double offset)
   {
      _isScrolling = true;
      version.ScrollSidewaysTo(offset);
      _isScrolling = false;
   }

   HeightConversion GetHeights(VersionView version) => version == _before ? _alignment!.Before : _alignment!.After;

   ///<returns>The height in the views at which the versions are level: from their top at the start to their bottom at the end, so that both versions start and end together.</returns>
   double GetLevelInView(double offset, double scrollableHeight) => scrollableHeight > 0 ? offset / scrollableHeight * _before.Viewport.Height : 0;
}
