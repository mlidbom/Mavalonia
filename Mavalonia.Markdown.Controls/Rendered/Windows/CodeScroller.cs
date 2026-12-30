using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Mavalonia.Markdown.Controls.Rendered.Windows;

///<summary>Shows the code of a <see cref="CodeWindow"/> with whole lines, which a person scrolls sideways. A diff that is side by side fills it instead, and is scrolled itself, so that its two sides stay level.</summary>
sealed class CodeScroller : ScrollViewer
{
   readonly MarkdownView _code;
   readonly bool _isDiff;

   ///<param name="code">Shows the code.</param>
   ///<param name="isDiff">Whether <paramref name="code"/> can show it side by side.</param>
   internal CodeScroller(MarkdownView code, bool isDiff)
   {
      (_code, _isDiff) = (code, isDiff);
      Margin = new Thickness(8);
      Focusable = false;
      code.IsInCodeWindow = true;
      code.PropertyChanged += (_, change) =>
      {
         if(change.Property == RenderedMarkdownView.DiffLayoutProperty) FollowDiffLayout();
      };
      FollowDiffLayout();
      Content = code;
   }

   protected override Type StyleKeyOverride => typeof(ScrollViewer);

   bool IsSideBySide => _isDiff && _code.DiffLayout == DiffLayout.SideBySide;

   ///<remarks>What isn't scrolled is given the size of this, rather than any that it asks for.</remarks>
   void FollowDiffLayout() => HorizontalScrollBarVisibility = VerticalScrollBarVisibility = IsSideBySide ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto;
}
