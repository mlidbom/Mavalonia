using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Layout;
using Avalonia.Threading;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>The actions at the top right of the code block under the pointer.</summary>
sealed class CodeBlockButtons : StackPanel
{
   const double DistanceFromTheEdge = 4;

   readonly DispatcherTimer _untilItSaysCopyAgain = new() { Interval = TimeSpan.FromSeconds(1.5) };
   Rect _boundsOfTheBlock;

   readonly Button _copy = ButtonFor("Copy", "Copy the code");
   readonly Button _open = ButtonFor("Open", "Open the code block");

   internal CodeBlockButtons(Action<CodeBlock> open)
   {
      IsVisible = false;
      Orientation = Orientation.Horizontal;
      Spacing = 4;
      Children.Add(_open);
      Children.Add(_copy);
      _open.Click += (_, _) => open(Block!);
      _copy.Click += (_, _) => CopyTheCode().SurfaceExceptions();
      _untilItSaysCopyAgain.Tick += (_, _) => SayCopy();
   }

   static Button ButtonFor(string text, string description)
   {
      var button = new Button { Content = text, Padding = new Thickness(8, 2), Focusable = false, Cursor = Cursors.OfAButton };
      AutomationProperties.SetName(button, description);
      return button;
   }

   ///<summary>The block the buttons act on, while shown.</summary>
   CodeBlock? Block { get; set; }

   internal void ShowFor(CodeBlock block, Rect bounds, bool canOpen)
   {
      var isAnother = (block.Language, block.Text.Value) != (Block?.Language, Block?.Text.Value);
      (Block, _boundsOfTheBlock, IsVisible) = (block, bounds, true);
      _open.IsVisible = canOpen;
      if(isAnother) SayCopy();
   }

   internal void Hide() => (Block, IsVisible) = (null, false);

   internal double WidthNeeded => _boundsOfTheBlock.Left + DesiredSize.Width + DistanceFromTheEdge;

   internal void ArrangeAtItsBlock()
   {
      if(IsVisible) Arrange(new Rect(new Point(Math.Max(_boundsOfTheBlock.Left, _boundsOfTheBlock.Right - DesiredSize.Width - DistanceFromTheEdge), _boundsOfTheBlock.Top + DistanceFromTheEdge), DesiredSize));
   }

   void SayCopy()
   {
      _untilItSaysCopyAgain.Stop();
      _copy.Content = Block is { Language.Length: > 0 } block ? $"{block.Language} · Copy" : "Copy";
   }

   async Task CopyTheCode()
   {
      await this.Clipboard.SetTextAsync(Block!.Text.Value);
      _copy.Content = "Copied";
      _untilItSaysCopyAgain.Start();
   }
}
