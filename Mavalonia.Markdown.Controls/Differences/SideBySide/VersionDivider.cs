using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using Mavalonia.Markdown.Controls.Rendered;

namespace Mavalonia.Markdown.Controls.Differences.SideBySide;

///<summary>Is over the strip between two versions, and seen only by the pointer: a person drags it to divide the width otherwise, and double-clicks it to have that done for them again.</summary>
sealed class VersionDivider : Control
{
   ///<summary>Null while the button isn't held down.</summary>
   Press? _press;

   internal VersionDivider() => Cursor = Cursors.OfDivider;

   ///<summary>A person has dragged its left edge to a place in its parent, which is as far from the left as the event gives.</summary>
   internal event Action<double>? Dragged;

   ///<summary>A person has double-clicked it.</summary>
   internal event Action? Reset;

   public override void Render(DrawingContext context) => context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size)); // So that the pointer hits it.

   protected override void OnPointerPressed(PointerPressedEventArgs e)
   {
      base.OnPointerPressed(e);
      if(e.Properties.PointerUpdateKind != PointerUpdateKind.LeftButtonPressed) return;

      e.Handled = true;
      if(e.ClickCount == 2) Reset?.Invoke();
      else
      {
         e.Pointer.Capture(this);
         _press = new Press(offset: e.GetPosition(this).X, start: GetXInParent(e), clickTolerance: this.GetPlatformSettings()!.GetTapSize(e.Pointer.Type).Width);
      }
   }

   protected override void OnPointerMoved(PointerEventArgs e)
   {
      base.OnPointerMoved(e);
      if(_press is null) return;

      e.Handled = true;
      if(_press.MoveTo(GetXInParent(e)) is {} left) Dragged?.Invoke(left);
   }

   ///<summary>The divider is moved as it's dragged, so where the pointer is in the divider itself doesn't say how far it was dragged.</summary>
   double GetXInParent(PointerEventArgs e) => e.GetPosition(Parent as Visual).X;

   protected override void OnPointerReleased(PointerReleasedEventArgs e)
   {
      base.OnPointerReleased(e);
      e.Pointer.Capture(null);
   }

   protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
   {
      base.OnPointerCaptureLost(e);
      _press = null;
   }

   ///<summary>What a person does from when they press the button on the divider until they release it: a click, or a drag once the pointer has moved farther than it may in a click.</summary>
   ///<param name="offset">How far from the left edge of the divider the pointer was pressed.</param>
   ///<param name="start">Where in the parent of the divider that was.</param>
   ///<param name="clickTolerance">How far the pointer may move in a click.</param>
   sealed class Press(double offset, double start, double clickTolerance)
   {
      ///<summary>It stays one when the pointer comes back to where it was pressed.</summary>
      bool _isDrag;

      ///<summary>The pointer is at <paramref name="x"/> in the parent of the divider now.</summary>
      ///<returns>Where in its parent the left edge of the divider is to be, for the pointer to be where in the divider it was pressed. Null as long as it may be a click.</returns>
      internal double? MoveTo(double x)
      {
         _isDrag = _isDrag || Math.Abs(x - start) > clickTolerance;
         return _isDrag ? x - offset : null;
      }
   }
}
