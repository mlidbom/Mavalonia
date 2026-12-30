using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Diffs;

///<summary>Shows a <see cref="DiffLayoutSwitch"/> over the upper right corner of the diff that the pointer is at, in a view in which each diff has a layout of its own.</summary>
///<remarks>It covers the view, but the pointer hits it only on the switch.</remarks>
sealed class PointedDiffSwitch : Decorator
{
   ///<summary>Beside the scroll bar of the diff.</summary>
   const double DistanceFromRight = 14;

   const double DistanceFromTop = 4;

   readonly DiffLayoutSwitch _switch;

   ///<summary>The diff that the pointer is at. Null when it's at none.</summary>
   PlacedDiff? _pointed;

   ///<param name="onChosen">Is given the layout that a person clicks, and the diff that it's for.</param>
   internal PointedDiffSwitch(Action<CodeBlock, DiffLayout> onChosen) => Child = _switch = new DiffLayoutSwitch(layout => onChosen(_pointed!.Value.Code, layout));

   ///<summary>As the view does, whose points it has: Avalonia would show it as in a mirror where the direction is from right to left.</summary>
   protected override bool BypassFlowDirectionPolicies => true;

   ///<summary>To be done when the pointer is elsewhere in the view, or when what is there is laid out anew.</summary>
   ///<param name="diff">The diff that is there. Null when none is.</param>
   ///<param name="background">What is behind the buttons of the switch.</param>
   internal void PointAt(PlacedDiff? diff, IBrush background)
   {
      if(diff == _pointed) return;
      if(diff is not {} pointed)
      {
         PointAtNothing();
         return;
      }

      _pointed = pointed;
      _switch.Show(pointed.Layout, background);
      InvalidateArrange();
   }

   ///<summary>To be done when the pointer isn't over the view any more.</summary>
   internal void PointAtNothing()
   {
      _pointed = null;
      _switch.Hide();
   }

   protected override Size ArrangeOverride(Size finalSize)
   {
      if(_pointed is {} pointed)
      {
         var left = Math.Max(pointed.Bounds.Left, pointed.Bounds.Right - _switch.DesiredSize.Width - DistanceFromRight);
         _switch.Arrange(new Rect(new Point(left, pointed.Bounds.Top + DistanceFromTop), _switch.DesiredSize));
      }

      return finalSize;
   }
}
