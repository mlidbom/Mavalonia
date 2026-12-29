using Avalonia.Controls;
using Avalonia.Input;

namespace Mavalonia.Markdown.Controls.Help;

///<summary>Shows what a person can do in a <see cref="MarkdownEditor"/>, until they press Escape or click its Close button.</summary>
sealed partial class HelpView : UserControl
{
   readonly Action _close;

   ///<param name="sections">What it shows.</param>
   ///<param name="close">Closes what it's shown in.</param>
   internal HelpView(IReadOnlyList<HelpSection> sections, Action close)
   {
      _close = close;
      InitializeComponent();
      Sections.ItemsSource = sections;
      CloseButton.Click += (_, _) => close();
   }

   protected override void OnKeyDown(KeyEventArgs e)
   {
      base.OnKeyDown(e);
      if(e.Handled || FindAction(e.Key) is not {} action) return;

      e.Handled = true;
      action();
   }

   ///<summary>The keyboard focus is in no part of it that scrolls, so it scrolls itself.</summary>
   Action? FindAction(Key key) => key switch
   {
      Key.Escape => _close,
      Key.Up => Scroller.LineUp,
      Key.Down => Scroller.LineDown,
      Key.PageUp => Scroller.PageUp,
      Key.PageDown => Scroller.PageDown,
      Key.Home => Scroller.ScrollToHome,
      Key.End => Scroller.ScrollToEnd,
      _ => null
   };
}
