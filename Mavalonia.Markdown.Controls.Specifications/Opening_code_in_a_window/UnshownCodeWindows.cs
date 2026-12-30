using Avalonia.Controls;
using Mavalonia.Markdown.Controls.Rendered;

namespace Mavalonia.Markdown.Controls.Specifications.Opening_code_in_a_window;

///<summary>The windows that a control has opened to show code in, for an application that shows none of them.</summary>
class UnshownCodeWindows
{
   readonly List<CodeWindow> _windows = [];

   ///<summary>What the application sets <see cref="RenderedMarkdownView.ShowCodeWindow"/> to.</summary>
   internal Task Add(Window window)
   {
      _windows.Add((CodeWindow)window);
      return Task.CompletedTask;
   }

   ///<summary>The title of each, and the code in it.</summary>
   internal IReadOnlyList<(string? Title, string Code)> All => [.._windows.Select(it => (it.Title, it.View.PlainText.Value))];
}
