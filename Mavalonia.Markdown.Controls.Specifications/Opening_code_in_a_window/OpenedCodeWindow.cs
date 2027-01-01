using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using Mavalonia.Markdown.Controls.Specifications.Differences;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Rendering.Texts;
using Testalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Opening_code_in_a_window;

///<summary>A <see cref="CodeWindow"/> that a person has opened.</summary>
class OpenedCodeWindow
{
   readonly CodeWindow _window;

   OpenedCodeWindow(CodeWindow window)
   {
      _window = window;
      Window = HeadlessWindow.Around(window.View);
      Window.RenderFrame();
   }

   ///<summary>The window that <paramref name="open"/> opens.</summary>
   internal static OpenedCodeWindow OpenBy(Action open)
   {
      CodeWindow? opened = null;
      using var _ = Avalonia.Controls.Window.WindowOpenedEvent.AddClassHandler<CodeWindow>((window, _) => opened = window);
      open();
      return new OpenedCodeWindow(opened ?? throw new InvalidOperationException("It opened no window."));
   }

   ///<summary>The window that a click on Open opens in <paramref name="window"/>, where the pointer is at some code.</summary>
   internal static OpenedCodeWindow ClickOpen(HeadlessWindow window) => OpenBy(() => IDesktop.Current.Mouse.Click(FindOpenButton(window)!));

   ///<summary>The button in <paramref name="window"/> that says Open. Null when none is seen.</summary>
   internal static Button? FindOpenButton(HeadlessWindow window)
   {
      window.RenderFrame();
      return window.FindButton("Open");
   }

   internal HeadlessWindow Window { get; }
   internal MarkdownView View => _window.View;

   ///<summary>The code that it shows.</summary>
   internal string Text => View.PlainText.Value;

   ///<summary>Moves the pointer to the code, so that its buttons are seen.</summary>
   internal void PointAtCode()
   {
      Window.MoveThePointerTo(BoundsOf(Text[..1]).Center);
      Window.RenderFrame();
   }

   ///<summary>What the buttons at the code say, with the pointer there.</summary>
   internal IReadOnlyList<string> ButtonLabels
   {
      get
      {
         PointAtCode();
         return [..Window.Seen<Button>().Select(it => it.Content).OfType<string>()]; // Those of scroll bars say nothing.
      }
   }

   ///<summary>Where <paramref name="text"/> is first shown in the window.</summary>
   internal Rect BoundsOf(string text)
   {
      var bounds = View.BoundsOf(new PlainTextRange(Text.IndexOf(text, StringComparison.Ordinal), text.Length))[0];
      return new Rect(Window.PointOf(View, bounds.TopLeft), bounds.Size);
   }

   ///<summary>What scrolls the code.</summary>
   internal ScrollViewer ScrollViewer => View.FindAncestorOfType<ScrollViewer>()!;

   ///<summary>A diff that it shows side by side.</summary>
   internal SideBySideDifferenceView Diff => View.GetVisualDescendants().OfType<SideBySideDifferenceView>().Single();

   internal SidesOfADifference Sides => new(Diff, Window);
}
