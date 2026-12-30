using Avalonia.Controls;
using Avalonia.Input;
using JetBrains.Annotations;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Controls.Rendered.Windows;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls;

///<summary>
/// A window in which a person reads a block of code by itself, which the Open button at code opens: with whole lines, a diagram as large as it is, and a diff that is shown side by side all over the window.<br/>
/// The Escape key closes it.
///</summary>
///<remarks>
/// It's 1000 × 620 unless it's set otherwise, such as to the size that it had when a person closed the last one: see <see cref="RenderedMarkdownView.ShowCodeWindow"/>.<br/>
/// An application can have one of its own opened instead: see <see cref="RenderedMarkdownView.CreateCodeWindow"/>.
///</remarks>
public class CodeWindow : Window
{
   ///<param name="block">The code.</param>
   ///<param name="view">Shows the code, such as with links of the application's: its <see cref="MarkdownView.Markdown"/> is set here. Null for a <see cref="MarkdownView"/> as any other.</param>
   public CodeWindow(CodeBlock block, MarkdownView? view = null)
   {
      Title = block.Language.Length == 0 ? "Code block" : $"Code block · {block.Language}";
      (Width, Height) = (1000, 620);
      View = view ?? new MarkdownView();
      View.Markdown = string.Join('\n', MarkdownOfCode.Lines(block.Text.Value, block.Language));
      Content = new CodeScroller(View, isDiff: block.DescribesDiff);
   }

   ///<summary>To the application's styles, it's any other <see cref="Window"/>.</summary>
   protected override Type StyleKeyOverride => typeof(Window);

   ///<summary>Shows the code.</summary>
   [PublicAPI]
   public MarkdownView View { get; }

   ///<inheritdoc/>
   protected override void OnOpened(EventArgs e)
   {
      base.OnOpened(e);
      View.Focus();
   }

   ///<remarks>The view has a use for the Escape key while something is selected in it.</remarks>
   protected override void OnKeyDown(KeyEventArgs e)
   {
      base.OnKeyDown(e);
      if(e is not { Handled: false, Key: Key.Escape, KeyModifiers: KeyModifiers.None }) return;

      e.Handled = true;
      Close();
   }
}
