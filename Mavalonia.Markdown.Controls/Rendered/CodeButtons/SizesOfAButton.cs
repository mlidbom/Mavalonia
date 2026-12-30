using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace Mavalonia.Markdown.Controls.Rendered.CodeButtons;

///<summary>How large a button is with each text that it can say, so that room can be kept for it while it says something else, or is hidden.</summary>
///<remarks>It's a control that is never shown, and has a button of its own to measure, which gets the application's styles as the buttons that are shown do.</remarks>
sealed class SizesOfAButton : Decorator
{
   readonly Button _button;
   readonly Dictionary<string, Size> _sizes = [];

   internal SizesOfAButton(Button button)
   {
      IsVisible = false;
      Child = _button = button;
   }

   ///<summary>The size of the button when it says <paramref name="text"/>. It's measured once, and anew only after the button has changed.</summary>
   internal Size Saying(string text)
   {
      if(HasChangedSinceItWasMeasured(_button)) _sizes.Clear();
      if(!_sizes.TryGetValue(text, out var size)) _sizes[text] = size = Measure(text);
      return size;
   }

   ///<summary>Whether <paramref name="control"/> or something in it is to be measured anew, such as for another font or style.</summary>
   ///<remarks>
   /// Avalonia measures nothing that is in a hidden control, so what has changed here stays invalid until <see cref="Measure"/>.<br/>
   /// Nor does it tell the button that the text in it is invalid: <see cref="Layoutable.IsMeasureValid"/> of the button alone doesn't say.
   ///</remarks>
   static bool HasChangedSinceItWasMeasured(Layoutable control) => !control.IsMeasureValid || (control.IsVisible && control.GetVisualChildren().OfType<Layoutable>().Any(HasChangedSinceItWasMeasured));

   Size Measure(string text)
   {
      _button.Content = text;
      LayoutHelper.InvalidateSelfAndChildrenMeasure(_button);
      _button.Measure(Size.Infinity);
      return _button.DesiredSize;
   }
}
