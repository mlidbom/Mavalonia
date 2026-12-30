using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Rendered.Diffs;

///<summary>Lets a person choose the <see cref="DiffLayout"/> of the diff under the pointer.</summary>
sealed class DiffLayoutSwitch : Border
{
   const string Unified = "Unified";
   const string SideBySide = "Side by side";

   readonly ToggleButton _unified = CreateButton(Unified, "Show the diff as it is written");
   readonly ToggleButton _sideBySide = CreateButton(SideBySide, "Show the code before and after the change, side by side");
   readonly SizesOfAButton _sizes = new(CreateButton());

   ///<param name="onChosen">Is given the layout that a person clicks.</param>
   internal DiffLayoutSwitch(Action<DiffLayout> onChosen)
   {
      IsVisible = false;
      CornerRadius = new CornerRadius(4);
      Child = new StackPanel { Orientation = Orientation.Horizontal, Children = { _unified, _sideBySide, _sizes } };
      _unified.Click += (_, _) => Choose(DiffLayout.Unified);
      _sideBySide.Click += (_, _) => Choose(DiffLayout.SideBySide);

      void Choose(DiffLayout layout)
      {
         Check(layout); // The one that is clicked is checked already, and may have been before.
         onChosen(layout);
      }
   }

   static ToggleButton CreateButton(string text, string description)
   {
      var button = CreateButton();
      button.Content = text;
      AutomationProperties.SetName(button, description);
      return button;
   }

   static ToggleButton CreateButton() => new() { Padding = new Thickness(8, 2), Focusable = false, Cursor = Cursors.OfAButton };

   ///<param name="layout">That of the diff now.</param>
   ///<param name="background">What is behind the buttons, which the theme may make transparent.</param>
   internal void Show(DiffLayout layout, IBrush background)
   {
      Check(layout);
      (Background, IsVisible) = (background, true);
   }

   void Check(DiffLayout layout) => (_unified.IsChecked, _sideBySide.IsChecked) = (layout == DiffLayout.Unified, layout == DiffLayout.SideBySide);

   internal void Hide() => IsVisible = false;

   ///<summary>The width that it needs, including while it's hidden.</summary>
   internal double WidthNeeded => _sizes.Saying(Unified).Width + _sizes.Saying(SideBySide).Width;
}
