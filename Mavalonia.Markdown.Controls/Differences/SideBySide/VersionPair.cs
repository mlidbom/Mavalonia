using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Mavalonia.Markdown.Controls.Differences.Scrolling;
using Mavalonia.Markdown.Differences;

namespace Mavalonia.Markdown.Controls.Differences.SideBySide;

///<summary>
/// Shows two versions beside each other, with the connectors of their changes between them, as close to each other as they can be: a person sees most easily then which lines belong together.<br/>
/// So the former is only as wide as its lines and its name need, and the other has the rest. Where no line wraps, that is the lines that a person sees now, so that the connectors move as they scroll.<br/>
/// Once they drag the connectors, those stay where they are, until they double-click them.
///</summary>
sealed class VersionPair : Panel
{
   const double ConnectorsWidth = 28;

   readonly NamedVersion _before;
   readonly NamedVersion _after;
   readonly ChangeConnectors _connectors;
   readonly VersionDivider _divider = new();
   readonly WidthDivision _division;

   ///<summary>That of the former version. The other has the rest of the <see cref="SharedWidth"/>.</summary>
   readonly AnimatedLength _beforeWidth;

   ///<summary>The size that it was arranged in last.</summary>
   Size _arrangedSize;

   ///<summary>Whether a person may see other lines of a version than when it was arranged last, as they're elsewhere, or as the version is higher.</summary>
   bool _mayShowOtherLines;

   internal VersionPair(NamedVersion before, NamedVersion after, MarkdownDifference difference)
   {
      (_before, _after) = (before, after);
      _division = new WidthDivision(before, after);
      _beforeWidth = new AnimatedLength(this);
      _connectors = new ChangeConnectors(before.Version, after.Version, difference);
      Children.AddRange([before, after, _connectors, _divider]);
      _divider.Dragged += DivideAt;
      _divider.Reset += DivideByNeed;
      foreach(var version in Versions)
      {
         version.LinesPlaced += ArrangeMovedLines;
         version.Scrolled += FollowScrolling;
      }

      var scrolling = new SynchronizedScrolling(before.Version, after.Version, difference.Changes);
      AddHandler(PointerWheelChangedEvent, (_, wheel) => scrolling.TurnWheel(wheel), RoutingStrategies.Tunnel);
   }

   VersionView[] Versions => [_before.Version, _after.Version];

   bool AreLinesWrapped => _before.Version.WrapsLines;

   ///<inheritdoc cref="SideBySideDifferenceView.WidthOfAllLines"/>
   internal double WidthOfAllLines => Versions.Sum(it => it.WidthOfAllLines) + ConnectorsWidth;

   ///<summary>That of both versions together, as it was arranged last.</summary>
   double SharedWidth => GetSharedWidth(_arrangedSize.Width);

   static double GetSharedWidth(double width) => Math.Max(0, width - ConnectorsWidth);

   ///<summary>The width that the former version is to have of the <see cref="SharedWidth"/>. It may still be on its way there.</summary>
   double TargetBeforeWidth => _division.GetBeforeWidth(SharedWidth);

   protected override Size MeasureOverride(Size availableSize)
   {
      if(!AreLinesWrapped) return MeasureVersions(0, 0, availableSize.Height); // They're as high at any width, and Avalonia arranges what scrolls them in no less than they're measured in.
      if(double.IsInfinity(availableSize.Width)) return MeasureVersions(availableSize.Width, availableSize.Width, availableSize.Height);

      var shared = GetSharedWidth(availableSize.Width);
      var beforeWidth = _division.GetBeforeWidth(shared);
      var size = MeasureDivided(beforeWidth);
      var beforeWidthNow = _division.GetBeforeWidth(shared); // What a version needs may be known only once it's measured, such as the room for the buttons of its code.
      return beforeWidthNow.Equals(beforeWidth) ? size : MeasureDivided(beforeWidthNow);

      Size MeasureDivided(double width) => MeasureVersions(width, shared - width, availableSize.Height);
   }

   Size MeasureVersions(double beforeWidth, double afterWidth, double height)
   {
      _before.Measure(new Size(beforeWidth, height));
      _after.Measure(new Size(afterWidth, height));
      _connectors.Measure(new Size(ConnectorsWidth, height));
      _divider.Measure(new Size(ConnectorsWidth, height));
      return new Size(_before.DesiredSize.Width + ConnectorsWidth + _after.DesiredSize.Width, Math.Max(_before.DesiredSize.Height, _after.DesiredSize.Height));
   }

   protected override Size ArrangeOverride(Size finalSize)
   {
      if(finalSize != _arrangedSize)
      {
         (_arrangedSize, _mayShowOtherLines) = (finalSize, true);
         JumpToDivision();
      }

      ArrangeVersions();
      if(!_mayShowOtherLines) return finalSize;

      _mayShowOtherLines = false;
      JumpToDivision(); // Which lines a person sees is known only once the versions are arranged.
      ArrangeVersions();
      return finalSize;
   }

   void ArrangeVersions()
   {
      var (beforeWidth, height) = (_beforeWidth.Current, _arrangedSize.Height);
      _before.Arrange(new Rect(0, 0, beforeWidth, height));
      _after.Arrange(new Rect(beforeWidth + ConnectorsWidth, 0, Math.Max(0, SharedWidth - beforeWidth), height));

      var top = _before.Version.Bounds.Top; // Below the name.
      var strip = new Rect(beforeWidth, top, ConnectorsWidth, Math.Max(0, height - top));
      _connectors.Arrange(strip);
      _divider.Arrange(strip);
   }

   void ArrangeMovedLines()
   {
      _mayShowOtherLines = true;
      InvalidateArrange();
   }

   ///<summary>Where the lines wrap, another width would move them up and down, and so have a person see others.</summary>
   void FollowScrolling()
   {
      if(!AreLinesWrapped) AnimateToDivision();
   }

   ///<summary>Has the connectors start at <paramref name="left"/>, where a person has dragged them.</summary>
   void DivideAt(double left)
   {
      if(SharedWidth <= 0) return;

      _division.DivideAt(beforeWidth: left, SharedWidth);
      JumpToDivision();
      InvalidateDivision();
   }

   void DivideByNeed()
   {
      _division.DivideByNeed();
      if(AreLinesWrapped) JumpToDivision();
      else AnimateToDivision();
      InvalidateDivision();
   }

   ///<summary>Has each version be as wide as the <see cref="_division"/> says, once they're arranged next.</summary>
   void JumpToDivision()
   {
      _beforeWidth.JumpTo(TargetBeforeWidth);
      UpdateSidewaysScrolling();
   }

   ///<summary>Has each version get as wide as the <see cref="_division"/> says, in some frames.</summary>
   void AnimateToDivision()
   {
      _beforeWidth.AnimateTo(TargetBeforeWidth);
      UpdateSidewaysScrolling();
   }

   ///<summary>Has only the versions be scrolled sideways that have no room for all that a person sees of them.</summary>
   void UpdateSidewaysScrolling()
   {
      if(AreLinesWrapped) return;

      var beforeWidth = TargetBeforeWidth;
      _before.Version.UpdateHasRoomForLines(beforeWidth);
      _after.Version.UpdateHasRoomForLines(SharedWidth - beforeWidth);
   }

   ///<summary>Lines that wrap are to be wrapped anew.</summary>
   void InvalidateDivision()
   {
      if(AreLinesWrapped) InvalidateMeasure();
      else InvalidateArrange();
   }
}
