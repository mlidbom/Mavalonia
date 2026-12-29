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
      if(e.Handled || e.Key != Key.Escape) return;

      e.Handled = true;
      _close();
   }
}
