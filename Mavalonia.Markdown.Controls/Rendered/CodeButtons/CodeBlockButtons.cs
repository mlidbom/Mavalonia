using Avalonia;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Mavalonia.Markdown.Controls.Rendered.Layouts;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.CodeButtons;

///<summary>The actions just above the code block under the pointer.</summary>
sealed class CodeBlockButtons : StackPanel
{
   const double DistanceFromTheEdge = 4;
   const string Copied = "Copied";

   readonly DispatcherTimer _untilItSaysCopyAgain = new() { Interval = TimeSpan.FromSeconds(1.5) };

   ///<summary>What the buttons are at, while shown.</summary>
   PlacedCode _shownCode;

   readonly CodeButton _copy;
   readonly CodeButton _open;
   readonly SizesOfAButton _sizes = new(CodeButton.CreateButton<Button>());

   ///<summary>Null when a person can't choose the layout of diffs.</summary>
   readonly DiffLayoutSwitch? _diffLayoutSwitch;

   ///<param name="open">Opens a block in a window.</param>
   ///<param name="onDiffLayoutChosen">Shows diffs in the layout that a person has chosen. Null when they can't choose one.</param>
   internal CodeBlockButtons(Action<CodeBlock> open, Action<DiffLayout>? onDiffLayoutChosen)
   {
      IsVisible = false;
      Orientation = Orientation.Horizontal;
      Spacing = 4;
      if(onDiffLayoutChosen is not null) Children.Add(_diffLayoutSwitch = new DiffLayoutSwitch(onDiffLayoutChosen));
      Children.Add(_open = CodeButton.CreateOpenButton(() => open(Block!)));
      Children.Add(_copy = new CodeButton(LabelOfCopyFor(null), "Copy the code", () => CopyTheCode().SurfaceExceptions()));
      Children.Add(_sizes);
      _untilItSaysCopyAgain.Tick += (_, _) => SayCopy();
   }

   ///<summary>The block the buttons act on, as the markdown has it, while shown.</summary>
   CodeBlock? Block { get; set; }

   ///<param name="block">The block, as the markdown has it.</param>
   ///<param name="shownCode">The block as it's shown.</param>
   ///<param name="canOpen">Whether it can be opened in a window.</param>
   ///<param name="background">What is behind the buttons.</param>
   internal void ShowFor(CodeBlock block, PlacedCode shownCode, bool canOpen, IBrush background)
   {
      var isAnother = (block.Language, block.Text.Value) != (Block?.Language, Block?.Text.Value);
      (Block, _shownCode, IsVisible) = (block, shownCode, true);
      _open.IsVisible = canOpen;
      _open.Background = _copy.Background = background;
      _diffLayoutSwitch?.ShowOrHide(shownCode.DiffLayout, background);
      if(isAnother) SayCopy();
   }

   internal void Hide() => (Block, IsVisible) = (null, false);

   ///<summary>The room that code in no language needs for its buttons, including while they're hidden: its width, and the height above it.</summary>
   ///<remarks>What changes the room that any code needs changes this too, such as a style of the application that makes the buttons larger, or an Open button as well.</remarks>
   internal Size RoomNeeded(bool canOpen) => new(WidthNeededFor(null, canOpen), Math.Max(_sizes.Saying(CodeButton.OpenLabel).Height, _sizes.Saying(Copied).Height) + DistanceFromTheEdge); // The switch of a diff is as high.

   ///<summary>The room that <paramref name="block"/>, null for code in no language, needs to the right of where it starts, including while its buttons are hidden, and whether Copy says that or <see cref="Copied"/>.</summary>
   internal double WidthNeededFor(CodeBlock? block, bool canOpen)
   {
      var copy = Math.Max(_sizes.Saying(LabelOfCopyFor(block)).Width, _sizes.Saying(Copied).Width);
      var open = canOpen ? _sizes.Saying(CodeButton.OpenLabel).Width + Spacing : 0;
      var diffLayoutSwitch = block is { DescribesDiff: true } && _diffLayoutSwitch is not null ? _diffLayoutSwitch.WidthNeeded + Spacing : 0;
      return diffLayoutSwitch + open + copy + DistanceFromTheEdge;
   }

   internal void ArrangeAtItsBlock()
   {
      if(!IsVisible) return;
      var left = Math.Max(_shownCode.ButtonsStart, _shownCode.Bounds.Right - DesiredSize.Width - DistanceFromTheEdge);
      Arrange(new Rect(new Point(left, _shownCode.Bounds.Top - DistanceFromTheEdge - DesiredSize.Height), DesiredSize));
   }

   void SayCopy()
   {
      _untilItSaysCopyAgain.Stop();
      _copy.Label = LabelOfCopyFor(Block);
   }

   ///<summary>What the button that copies <paramref name="block"/> says. The theme takes a single underscore for the mark of an access key, and shows a doubled one as one.</summary>
   static string LabelOfCopyFor(CodeBlock? block) => block is { Language.Length: > 0 } ? $"{block.Language.Replace("_", "__", StringComparison.Ordinal)} · Copy" : "Copy";

   async Task CopyTheCode()
   {
      await this.Clipboard.SetTextAsync(Block!.Text.Value);
      _copy.Label = Copied;
      _untilItSaysCopyAgain.Start();
   }
}
