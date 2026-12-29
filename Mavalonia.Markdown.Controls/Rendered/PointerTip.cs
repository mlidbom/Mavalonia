using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>A tooltip of a control that has other tips for the things that it draws: shown at the pointer once that has rested, and hidden as it moves on, or as a person does something.</summary>
///<remarks>
/// Avalonia's own service for tooltips shows one tip for all of a control. It's left on, as it closes the tip of the control that the pointer comes from, and shows those of the controls around this one, such as one that the application has given the editor.<br/>
/// So the control has a tip only while that is shown: the service would show it by itself otherwise.
///</remarks>
sealed class PointerTip
{
   readonly Control _control;
   readonly DispatcherTimer _showTimer = new();

   ///<summary>What the pointer is at, and where it was when it came to rest there. Null when it's at nothing that has a tip.</summary>
   (PointerTipTarget Target, Point Point)? _restingAt;

   internal PointerTip(Control control)
   {
      _control = control;
      _showTimer.Tick += (_, _) => Show();
   }

   ///<summary>Shows the tip of <paramref name="target"/> once the pointer has rested on it. While it goes on resting there, nothing changes.</summary>
   ///<param name="target">What the pointer is at.</param>
   ///<param name="point">Where the pointer is.</param>
   internal void PointAt(PointerTipTarget target, Point point)
   {
      if(IsRestingAt(target, point)) return;

      Hide();
      _restingAt = (target, point);
      _showTimer.Interval = target.Delay;
      _showTimer.Start();
   }

   bool IsRestingAt(PointerTipTarget target, Point point) => _restingAt is {} resting && resting.Target.Subject.Equals(target.Subject) && Point.Distance(resting.Point, point) <= target.MaxDistance;

   ///<summary>To be done when the pointer is at nothing that has a tip.</summary>
   internal void PointAtNothing()
   {
      Hide();
      _restingAt = null;
   }

   ///<summary>Hides the tip, or keeps it from being shown, until the pointer moves on: to be done when a person does something.</summary>
   internal void Hide()
   {
      _showTimer.Stop();
      ToolTip.SetIsOpen(_control, false);
      ToolTip.SetTip(_control, null);
   }

   void Show()
   {
      _showTimer.Stop();
      HideTipsAround();
      ToolTip.SetTip(_control, _restingAt!.Value.Target.CreateContent());
      ToolTip.SetIsOpen(_control, true);
   }

   ///<summary>Those of the controls that the control is in: they are at the pointer too, and would be under this one.</summary>
   void HideTipsAround()
   {
      foreach(var control in _control.GetVisualAncestors().OfType<Control>().Where(ToolTip.GetIsOpen)) ToolTip.SetIsOpen(control, false);
   }
}
