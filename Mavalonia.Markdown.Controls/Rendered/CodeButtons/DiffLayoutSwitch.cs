using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Rendered.CodeButtons;

///<summary>Lets a person choose the <see cref="DiffLayout"/> of the diff under the pointer.</summary>
sealed class DiffLayoutSwitch : Border
{
   const string Unified = "Unified";
   const string SideBySide = "Side by side";

   readonly ToggleButton _unified = CreateButton(Unified, "Show the diff as it is written");
   readonly ToggleButton _sideBySide = CreateButton(SideBySide, "Show the code before and after the change, side by side");
   readonly SizesOfAButton _sizes = new(CodeButton.CreateButton<ToggleButton>());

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
      var button = CodeButton.CreateButton<ToggleButton>();
      button.Content = text;
      AutomationProperties.SetName(button, description);
      return button;
   }

   ///<param name="layout">That of the diff now. Null where the code isn't a diff, to hide the switch.</param>
   ///<param name="background">What is behind the buttons, which the theme may make transparent.</param>
   internal void ShowOrHide(DiffLayout? layout, IBrush background)
   {
      (Background, IsVisible) = (background, layout is not null);
      if(layout is {} shown) Check(shown);
   }

   void Check(DiffLayout layout) => (_unified.IsChecked, _sideBySide.IsChecked) = (layout == DiffLayout.Unified, layout == DiffLayout.SideBySide);

   ///<summary>The width that it needs, including while it's hidden.</summary>
   internal double WidthNeeded => _sizes.Saying(Unified).Width + _sizes.Saying(SideBySide).Width;
}
