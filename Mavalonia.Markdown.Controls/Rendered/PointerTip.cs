using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>A tooltip of a control that has other tips for the things that it draws: shown at the pointer once that has rested, and hidden as it moves on, or as a person does something.</summary>
///<remarks>Avalonia's own service for tooltips shows one tip for all of a control.</remarks>
sealed class PointerTip
{
   ///<summary>How far the pointer can move and still rest: a hand on a mouse isn't still.</summary>
   const double FarthestWhileResting = 4;

   readonly Control _control;
   readonly DispatcherTimer _untilItIsShown = new();

   ///<summary>What the pointer is at, and where it was when it came to rest there. Null when it's at nothing that has a tip.</summary>
   (object Subject, Point Point, Func<object> CreateContent)? _restingAt;

   internal PointerTip(Control control)
   {
      _control = control;
      ToolTip.SetServiceEnabled(control, false);
      _untilItIsShown.Tick += (_, _) => Show();
   }

   ///<summary>Shows the tip once the pointer has rested. While it goes on being at the same place, nothing changes.</summary>
   ///<param name="subject">What the tip is about.</param>
   ///<param name="point">Where the pointer is.</param>
   ///<param name="stays">Whether the tip stays while the pointer moves about on the same <paramref name="subject"/>.</param>
   ///<param name="delay">How long the pointer is to rest before it's shown.</param>
   ///<param name="createContent">What the tip shows.</param>
   internal void PointAt(object subject, Point point, bool stays, TimeSpan delay, Func<object> createContent)
   {
      if(_restingAt is {} resting && resting.Subject.Equals(subject) && (stays || Point.Distance(resting.Point, point) <= FarthestWhileResting)) return;

      Hide();
      _restingAt = (subject, point, createContent);
      _untilItIsShown.Interval = delay;
      _untilItIsShown.Start();
   }

   ///<summary>To be done when the pointer is at nothing that has a tip.</summary>
   internal void PointAtNothing()
   {
      Hide();
      _restingAt = null;
   }

   ///<summary>Hides the tip, or keeps it from being shown, until the pointer moves on: to be done when a person does something.</summary>
   internal void Hide()
   {
      _untilItIsShown.Stop();
      ToolTip.SetIsOpen(_control, false);
   }

   void Show()
   {
      _untilItIsShown.Stop();
      ToolTip.SetTip(_control, _restingAt!.Value.CreateContent());
      ToolTip.SetIsOpen(_control, true);
   }
}
