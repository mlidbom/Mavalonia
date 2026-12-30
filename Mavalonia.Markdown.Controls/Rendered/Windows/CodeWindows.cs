using Avalonia.Controls;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Windows;

///<summary>The windows in which a person reads code of a <see cref="RenderedMarkdownView"/> by itself.</summary>
sealed class CodeWindows
{
   readonly RenderedMarkdownView _view;
   readonly OpenedWindows _openedWindows;

   internal CodeWindows(RenderedMarkdownView view)
   {
      _view = view;
      _openedWindows = new OpenedWindows(view);
   }

   ///<summary>Whether one can be shown for code of <paramref name="view"/>: as the application says, or else beside the <see cref="Window"/> that the view is in.</summary>
   internal static bool CanOpenFrom(RenderedMarkdownView view) => view.ShowCodeWindow is not null || TopLevel.GetTopLevel(view) is Window;

   ///<summary>Opens a window for <paramref name="block"/>, with <paramref name="links"/> over its code, unless the application creates the window. Ends once that is closed.</summary>
   internal async Task Open(CodeBlock block, IReadOnlyList<TextLink> links)
   {
      var window = _view.CreateCodeWindow?.Invoke(block) ?? new CodeWindow(block, new CodeView(_view) { Links = links });
      window.AddHandler(MarkdownView.LinkClickedEvent, ClickLinkInView);
      await _openedWindows.Show(window, _view.ShowCodeWindow ?? ShowBesideView);
   }

   ///<summary>To the application, a link in the window is one in the view, unless its own window does something else with it.</summary>
   void ClickLinkInView(object? sender, LinkClickedEventArgs click)
   {
      click.Handled = true;
      _view.RaiseEvent(new LinkClickedEventArgs(click.Target, click.KeyModifiers));
   }

   ///<remarks>The window that the view is in doesn't own it, as Windows calls it: that would keep it in front of the text, which a person may want to read beside the code.</remarks>
   Task ShowBesideView(Window window)
   {
      var windowOfView = (Window)TopLevel.GetTopLevel(_view)!;
      var isClosed = new TaskCompletionSource();
      windowOfView.Closed += CloseToo;
      window.Closed += (_, _) =>
      {
         windowOfView.Closed -= CloseToo;
         isClosed.SetResult();
      };
      window.Show();
      return isClosed.Task;

      void CloseToo(object? sender, EventArgs e) => window.Close();
   }
}
