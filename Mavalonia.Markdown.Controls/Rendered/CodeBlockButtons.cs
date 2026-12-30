using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Mavalonia.Markdown.Controls.Rendered.Diffs;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>The actions just above the code block under the pointer.</summary>
sealed class CodeBlockButtons : StackPanel
{
   const double DistanceFromTheEdge = 4;
   const string Open = "Open";
   const string Copied = "Copied";

   readonly DispatcherTimer _untilItSaysCopyAgain = new() { Interval = TimeSpan.FromSeconds(1.5) };
   Rect _boundsOfTheBlock;
   double _start;

   readonly Button _copy = ButtonFor(LabelOfCopyFor(null), "Copy the code");
   readonly Button _open = ButtonFor(Open, "Open the code block");
   readonly SizesOfAButton _sizes = new(NewButton());

   ///<summary>Null when a person can't choose the layout of diffs.</summary>
   readonly DiffLayoutSwitch? _diffLayoutSwitch;

   readonly Border _behindOpen;
   readonly Border _behindCopy;

   ///<param name="open">Opens a block, when the application does.</param>
   ///<param name="onDiffLayoutChosen">Shows diffs in the layout that a person has chosen. Null when they can't choose one.</param>
   internal CodeBlockButtons(Action<CodeBlock> open, Action<DiffLayout>? onDiffLayoutChosen)
   {
      IsVisible = false;
      Orientation = Orientation.Horizontal;
      Spacing = 4;
      if(onDiffLayoutChosen is not null) Children.Add(_diffLayoutSwitch = new DiffLayoutSwitch(onDiffLayoutChosen));
      Children.Add(_behindOpen = Behind(_open));
      Children.Add(_behindCopy = Behind(_copy));
      Children.Add(_sizes);
      _open.Click += (_, _) => open(Block!);
      _copy.Click += (_, _) => CopyTheCode().SurfaceExceptions();
      _untilItSaysCopyAgain.Tick += (_, _) => SayCopy();
   }

   ///<summary>The solid surface behind the theme's button face, including while pointed at or pressed.</summary>
   static Border Behind(Button button) => new() { Child = button, [!Border.CornerRadiusProperty] = button[!Button.CornerRadiusProperty] };

   static Button ButtonFor(string text, string description)
   {
      var button = NewButton();
      button.Content = text;
      AutomationProperties.SetName(button, description);
      return button;
   }

   static Button NewButton() => new() { Padding = new Thickness(8, 2), Focusable = false, Cursor = Cursors.OfAButton };

   ///<summary>The block the buttons act on, while shown.</summary>
   CodeBlock? Block { get; set; }

   ///<param name="block">The block.</param>
   ///<param name="bounds">Where its code is drawn.</param>
   ///<param name="start">How far to the left the buttons can start.</param>
   ///<param name="canOpen">Whether the application opens blocks.</param>
   ///<param name="diffLayout">What a diff is shown in. Null when the block isn't one.</param>
   ///<param name="background">What is behind the buttons.</param>
   internal void ShowFor(CodeBlock block, Rect bounds, double start, bool canOpen, DiffLayout? diffLayout, IBrush background)
   {
      var isAnother = (block.Language, block.Text.Value) != (Block?.Language, Block?.Text.Value);
      (Block, _boundsOfTheBlock, _start, IsVisible) = (block, bounds, start, true);
      _behindOpen.IsVisible = canOpen;
      _behindOpen.Background = _behindCopy.Background = background;
      if(isAnother) SayCopy();
      if(diffLayout is {} layout) _diffLayoutSwitch?.Show(layout, background);
      else _diffLayoutSwitch?.Hide();
   }

   internal void Hide() => (Block, IsVisible) = (null, false);

   ///<summary>The room that code in no language needs for its buttons, including while they're hidden: its width, and the height above it.</summary>
   ///<remarks>What changes the room that any code needs changes this too, such as a style of the application that makes the buttons larger, or an Open button as well.</remarks>
   internal Size RoomNeeded(bool canOpen) => new(WidthNeededFor(null, canOpen), Math.Max(_sizes.Saying(Open).Height, _sizes.Saying(Copied).Height) + DistanceFromTheEdge); // The switch of a diff is as high.

   ///<summary>The room that <paramref name="block"/>, null for code in no language, needs to the right of where it starts, including while its buttons are hidden, and whether Copy says that or <see cref="Copied"/>.</summary>
   internal double WidthNeededFor(CodeBlock? block, bool canOpen)
   {
      var copy = Math.Max(_sizes.Saying(LabelOfCopyFor(block)).Width, _sizes.Saying(Copied).Width);
      var open = canOpen ? _sizes.Saying(Open).Width + Spacing : 0;
      var diffLayoutSwitch = block is { DescribesDiff: true } && _diffLayoutSwitch is not null ? _diffLayoutSwitch.WidthNeeded + Spacing : 0;
      return diffLayoutSwitch + open + copy + DistanceFromTheEdge;
   }

   internal void ArrangeAtItsBlock()
   {
      if(!IsVisible) return;
      var left = Math.Max(_start, _boundsOfTheBlock.Right - DesiredSize.Width - DistanceFromTheEdge);
      Arrange(new Rect(new Point(left, _boundsOfTheBlock.Top - DistanceFromTheEdge - DesiredSize.Height), DesiredSize));
   }

   void SayCopy()
   {
      _untilItSaysCopyAgain.Stop();
      _copy.Content = LabelOfCopyFor(Block);
   }

   ///<summary>What the button that copies <paramref name="block"/> says. The theme takes a single underscore for the mark of an access key, and shows a doubled one as one.</summary>
   static string LabelOfCopyFor(CodeBlock? block) => block is { Language.Length: > 0 } ? $"{block.Language.Replace("_", "__", StringComparison.Ordinal)} · Copy" : "Copy";

   async Task CopyTheCode()
   {
      await this.Clipboard.SetTextAsync(Block!.Text.Value);
      _copy.Content = Copied;
      _untilItSaysCopyAgain.Start();
   }
}
