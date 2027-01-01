using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Styling;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Specifications;

///<summary>A <see cref="MarkdownView"/> that a person is reading.</summary>
class ViewInAWindow
{
   internal ViewInAWindow(string markdown, ThemeVariant? theme = null) : this(markdown, it => new HeadlessWindow(it, theme)) {}

   ViewInAWindow(string markdown, Func<Control, HeadlessWindow> showInWindow)
   {
      View = new MarkdownView { Markdown = markdown, Padding = new Thickness(10) };
      View.LinkClicked += (_, click) => LinkClicks.Add(click);
      Window = showInWindow(new ScrollViewer { Content = View });
   }

   ///<inheritdoc cref="HeadlessWindow.OfAnotherProgram"/>
   internal static ViewInAWindow OfAnotherProgram(string markdown) => new(markdown, HeadlessWindow.OfAnotherProgram);

   ///<summary>Waits until the colours of <paramref name="code"/> in <paramref name="language"/> are known: they are worked out off the UI thread the first time the code is shown,<br/>
   /// and then kept for all that the application shows. Known once the code is drawn otherwise than code without a language is.</summary>
   internal static async Task WorkOutTheColoursOf(string code, string language)
   {
      var uncoloured = new ViewInAWindow($"```\n{code}\n```");
      var withoutColours = uncoloured.Window.RenderFrame().Fingerprint;
      var coloured = new ViewInAWindow($"```{language}\n{code}\n```");

      var watch = Stopwatch.StartNew();
      while(coloured.Window.RenderFrame().Fingerprint == withoutColours)
      {
         if(watch.Elapsed > TimeSpan.FromSeconds(10)) throw new TimeoutException($"The colours of {language} weren't worked out in 10 seconds.");
         await Task.Delay(10);
      }

      coloured.Window.Close();
      uncoloured.Window.Close();
   }

   internal MarkdownView View { get; }
   internal HeadlessWindow Window { get; }
   internal List<LinkClickedEventArgs> LinkClicks { get; } = [];

   ///<summary>The <see cref="LinkClickedEventArgs.Target"/> of each of <see cref="LinkClicks"/>.</summary>
   internal IReadOnlyList<string> ClickedLinks => [..LinkClicks.Select(it => it.Target)];

   internal ScrollViewer ScrollViewer => (ScrollViewer)View.Parent!;

   ///<summary>The middle of the first place in the window where <paramref name="text"/> is shown.</summary>
   internal Point CenterOf(string text) => Window.PointOf(View, BoundsOf(text).Center);

   ///<summary>Just before <paramref name="text"/> where it's first shown.</summary>
   internal Point StartOf(string text) => Window.PointOf(View, new Point(BoundsOf(text).Left + 0.5, BoundsOf(text).Center.Y));

   ///<summary>Just after <paramref name="text"/> where it's first shown.</summary>
   internal Point EndOf(string text) => Window.PointOf(View, new Point(BoundsOf(text).Right - 0.5, BoundsOf(text).Center.Y));

   internal Rect BoundsOf(string text) => View.BoundsOf(RangeOf(text))[0];

   ///<summary>Whether <paramref name="description"/> is shown as the diagram that it describes: all of it is then in one place, while code is on lines of its own.</summary>
   internal bool IsDrawnAsDiagram(string description) => View.BoundsOf(RangeOf(description)).Count == 1 && BoundsOf(description) == BoundsOf(description[..5]);

   ///<summary>Where <paramref name="text"/> is first in the <see cref="MarkdownView.PlainText"/> of the view.</summary>
   internal PlainTextRange RangeOf(string text) => new(View.PlainText.Value.IndexOf(text, StringComparison.Ordinal), text.Length);

   ///<summary>The block that <paramref name="text"/> is first shown in.</summary>
   internal RenderedBlock BlockOf(string text) => View.PlainText.PartsOf(RangeOf(text)).Single().Block;

   ///<summary>The pixels of a frame of the window that the first line of <paramref name="text"/> is drawn on, where it's first shown.</summary>
   internal PixelRect PixelsOf(string text)
   {
      var bounds = BoundsOf(text);
      return PixelRect.FromRect(new Rect(Window.PointOf(View, bounds.TopLeft), bounds.Size), scale: 1);
   }

   ///<summary>Where each occurrence of <paramref name="text"/> starts to be shown.</summary>
   internal IReadOnlyList<Rect> BoundsOfEach(string text)
   {
      var shown = View.PlainText.Value;
      return [..Enumerable.Range(0, shown.Length).Where(it => shown.AsSpan(it).StartsWith(text)).Select(it => View.BoundsOf(new PlainTextRange(it, text.Length))[0])];
   }

   ///<summary>Clicks where <paramref name="text"/> is first shown.</summary>
   internal ViewInAWindow Click(string text)
   {
      Window.Click(CenterOf(text));
      return this;
   }

   ///<summary>Clicks where <paramref name="text"/> is first shown, with Ctrl held down as a person holds it: pressed before the click and let go after it.</summary>
   internal ViewInAWindow ClickWithCtrl(string text)
   {
      Window.ClickHolding(PhysicalKey.ControlLeft, RawInputModifiers.Control, CenterOf(text));
      return this;
   }

   ///<summary>How <paramref name="text"/> is underlined where it's first shown, on its first line: see <see cref="DrawnUnderline.In"/>.</summary>
   internal DrawnUnderline UnderlineOf(string text) => DrawnUnderline.In(Window, View, PixelsOf(text));

   ///<summary>
   /// Whether <paramref name="text"/> is drawn where it's first shown as it is in <paramref name="other"/>, which shows it in the same place: pixel for pixel,
   /// but for a column at either end, which may be of what is beside it.
   ///</summary>
   internal bool IsDrawnAsIn(ViewInAWindow other, string text) =>
      Window.RenderFrame().DifferencesFrom(other.Window.RenderFrame(), PixelsOf(text)).All(row => row.Skip(1).SkipLast(1).All(it => it == 0));

   internal ViewInAWindow Select(string from, string to)
   {
      Window.Drag(StartOf(from), EndOf(to));
      return this;
   }

   internal ViewInAWindow Press(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None, int times = 1)
   {
      Window.Press(key, modifiers, times);
      return this;
   }
}
