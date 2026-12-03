using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Threading;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>The actions just above the code block under the pointer.</summary>
sealed class CodeBlockButtons : StackPanel
{
   const double DistanceFromTheEdge = 4;

   static readonly IBrush DarkBackground = new ImmutableSolidColorBrush(Color.FromRgb(50, 50, 50));
   static readonly IBrush LightBackground = new ImmutableSolidColorBrush(Color.FromRgb(237, 237, 237));

   readonly DispatcherTimer _untilItSaysCopyAgain = new() { Interval = TimeSpan.FromSeconds(1.5) };
   Rect _boundsOfTheBlock;

   readonly Button _copy = ButtonFor("Copy", "Copy the code");
   readonly Button _open = ButtonFor("Open", "Open the code block");
   readonly Border _behindOpen;
   readonly Border _behindCopy;

   internal CodeBlockButtons(Action<CodeBlock> open)
   {
      IsVisible = false;
      Orientation = Orientation.Horizontal;
      Spacing = 4;
      Children.Add(_behindOpen = Behind(_open));
      Children.Add(_behindCopy = Behind(_copy));
      _open.Click += (_, _) => open(Block!);
      _copy.Click += (_, _) => CopyTheCode().SurfaceExceptions();
      _untilItSaysCopyAgain.Tick += (_, _) => SayCopy();
   }

   ///<summary>The solid surface behind the theme's button face, including while pointed at or pressed.</summary>
   static Border Behind(Button button) => new() { Child = button, [!Border.CornerRadiusProperty] = button[!Button.CornerRadiusProperty] };

   static Button ButtonFor(string text, string description)
   {
      var button = new Button { Content = text, Padding = new Thickness(8, 2), Focusable = false, Cursor = Cursors.OfAButton };
      AutomationProperties.SetName(button, description);
      return button;
   }

   ///<summary>The block the buttons act on, while shown.</summary>
   CodeBlock? Block { get; set; }

   internal void ShowFor(CodeBlock block, Rect bounds, bool canOpen, bool isDark)
   {
      var isAnother = (block.Language, block.Text.Value) != (Block?.Language, Block?.Text.Value);
      (Block, _boundsOfTheBlock, IsVisible) = (block, bounds, true);
      _behindOpen.IsVisible = canOpen;
      _behindOpen.Background = _behindCopy.Background = isDark ? DarkBackground : LightBackground;
      if(isAnother) SayCopy();
   }

   internal void Hide() => (Block, IsVisible) = (null, false);

   internal double WidthNeeded => _boundsOfTheBlock.Left + DesiredSize.Width + DistanceFromTheEdge;

   ///<summary>The room a block needs above it, including while its buttons are hidden.</summary>
   internal double MeasureSpaceAboveTheBlock()
   {
      _open.Measure(Size.Infinity);
      _copy.Measure(Size.Infinity);
      return Math.Max(_open.DesiredSize.Height, _copy.DesiredSize.Height) + DistanceFromTheEdge;
   }

   internal void ArrangeAtItsBlock()
   {
      if(!IsVisible) return;
      var left = Math.Max(_boundsOfTheBlock.Left, _boundsOfTheBlock.Right - DesiredSize.Width - DistanceFromTheEdge);
      Arrange(new Rect(new Point(left, _boundsOfTheBlock.Top - DistanceFromTheEdge - DesiredSize.Height), DesiredSize));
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
