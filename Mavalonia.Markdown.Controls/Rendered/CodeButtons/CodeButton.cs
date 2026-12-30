using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;

namespace Mavalonia.Markdown.Controls.Rendered.CodeButtons;

///<summary>A button at code, with a solid surface behind the face that the theme gives it, also while it's pointed at or pressed.</summary>
sealed class CodeButton : Border
{
   ///<summary>The <see cref="Label"/> of the button that opens code in a window.</summary>
   internal const string OpenLabel = "Open";

   readonly Button _button = CreateButton<Button>();

   ///<param name="label">What it says.</param>
   ///<param name="description">What it does, for whoever can't see it.</param>
   ///<param name="onClick">Does that.</param>
   internal CodeButton(string label, string description, Action onClick)
   {
      Child = _button;
      Bind(CornerRadiusProperty, _button.GetObservable(CornerRadiusProperty));
      Label = label;
      AutomationProperties.SetName(_button, description);
      _button.Click += (_, _) => onClick();
   }

   ///<summary>The button that opens code in a window.</summary>
   internal static CodeButton CreateOpenButton(Action onClick) => new(OpenLabel, "Open the code block", onClick);

   ///<summary>A button as each of those at code is, without a label, such as to measure how large it is with one.</summary>
   internal static TButton CreateButton<TButton>() where TButton : Button, new() => new() { Padding = new Thickness(8, 2), Focusable = false, Cursor = Cursors.OfAButton };

   internal string Label { set => _button.Content = value; }
}
