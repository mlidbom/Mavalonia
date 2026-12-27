using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Controls.Specifications.Images_in_the_editor;

///<summary>An <see cref="EditorInAWindow"/> whose application loads images: any but <c>missing.png</c>, each 60 wide and 40 high, but <c>wide.png</c>, which is far wider than the window.</summary>
class EditorWithImages
{
   ///<summary>The char that an image that is shown is in the text.</summary>
   internal const char StandIn = (char)0xFFFC;

   ///<summary>What an image that is shown is said as, in place of <see cref="StandIn"/>.</summary>
   internal const string Image = "▣";

   internal const double Width = 60;
   internal const double Height = 40;

   internal EditorWithImages(string markdown, Func<string, Task<IImage?>>? load = null)
   {
      InAWindow = new EditorInAWindow(markdown);
      InAWindow.Editor.LoadImage = source =>
      {
         AskedFor.Add(source);
         return (load ?? LoadUnlessMissing)(source);
      };
      InAWindow.Window.RenderFrame();
   }

   internal static Task<IImage?> LoadUnlessMissing(string source) => Task.FromResult<IImage?>(source == "missing.png" ? null : new PictureInOneColour(Brushes.Orange) { Size = source == "wide.png" ? new Size(5000, 1000) : new Size(Width, Height) });

   internal static string WithImagesAsSaid(string text) => text.Replace(StandIn.ToString(), Image, StringComparison.Ordinal);

   internal EditorInAWindow InAWindow { get; }
   internal MarkdownEditor Editor => InAWindow.Editor;
   internal HeadlessWindow Window => InAWindow.Window;
   internal string Markdown => InAWindow.Markdown;

   ///<summary>The addresses that the application was asked for, in that order.</summary>
   internal List<string> AskedFor { get; } = [];

   ///<summary>The text that the rendered view shows, with <see cref="Image"/> for each image.</summary>
   internal string Shown => WithImagesAsSaid(InAWindow.Shown);

   ///<summary>What an application reads of the same text by itself, such as off the UI thread.</summary>
   internal string ReadByTheApplication => WithImagesAsSaid(RenderedMarkdown.Of(Editor.Document.Text, Editor.EffectiveDialect).PlainText.Value);

   internal EditorWithImages Type(string text) => After(() => InAWindow.Type(text));
   internal EditorWithImages Press(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None, int times = 1) => After(() => InAWindow.Press(key, modifiers, times));

   ///<summary>Does <paramref name="what"/>, and renders a frame, so that images that are to be shown are asked for and loaded.</summary>
   internal EditorWithImages After(Action what)
   {
      what();
      Window.RenderFrame();
      return this;
   }

   ///<summary>Where in the window the first image is, whose markup is <paramref name="markdown"/>: as high as its line.</summary>
   internal Rect BoundsOf(string markdown) => InAWindow.BoundsOf(markdown)[0];

   ///<summary>Clicks a tenth of the width of the image from its left, or from its right.</summary>
   internal EditorWithImages Click(string markdown, bool onTheRight = false, int times = 1, RawInputModifiers modifiers = RawInputModifiers.None)
   {
      var bounds = BoundsOf(markdown);
      var point = new Point(onTheRight ? bounds.Right - bounds.Width / 10 : bounds.Left + bounds.Width / 10, bounds.Center.Y);
      for(var time = 0; time < times; time++) Window.Click(point, modifiers);
      return this;
   }
}
