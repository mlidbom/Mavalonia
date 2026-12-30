using Avalonia;
using Avalonia.Input;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.Objects_in_the_editor;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Controls.Specifications.Drawn_links;

///<summary>An <see cref="EditorInAWindow"/> whose application is a <see cref="DrawingApplication"/>.</summary>
class EditorWithDrawnLinks
{
   ///<param name="markdown">The document, with what is selected of it.</param>
   ///<param name="application">What draws the links. Null for one that draws all that lead to a <c>chip:</c>.</param>
   internal EditorWithDrawnLinks(string markdown, DrawingApplication? application = null)
   {
      Application = application ?? new DrawingApplication();
      InAWindow = new EditorInAWindow(markdown) { Editor = { DrawLink = Application.Draw } };
   }

   internal DrawingApplication Application { get; }
   internal EditorInAWindow InAWindow { get; }
   internal MarkdownEditor Editor => InAWindow.Editor;
   internal HeadlessWindow Window => InAWindow.Window;
   internal string Markdown => InAWindow.Markdown;

   ///<summary>The text of the blocks that the rendered view shows, with <see cref="ObjectAsSaid.Object"/> for each link that is drawn.</summary>
   internal string Shown => ShownOf(InAWindow.RenderedView.Editor!.Rendered);

   ///<summary>What an application reads of the same text by itself, such as off the UI thread.</summary>
   internal string ReadByTheApplication => ShownOf(RenderedMarkdown.Of(Editor.Document.Text, Editor.EffectiveDialect));

   static string ShownOf(RenderedMarkdown rendered) => string.Join('\n', rendered.TextsWithObjects);

   internal EditorWithDrawnLinks Type(string text)
   {
      InAWindow.Type(text);
      return this;
   }

   internal EditorWithDrawnLinks Press(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None, int times = 1)
   {
      InAWindow.Press(key, modifiers, times);
      return this;
   }

   ///<summary>Has the application draw the links to <paramref name="target"/> too, or no more, as it says from now on.</summary>
   internal EditorWithDrawnLinks Draw(string target, bool draws = true)
   {
      if(draws) Application.NotDrawn.Remove(target);
      else Application.NotDrawn.Add(target);
      Editor.RedrawLinks();
      return this;
   }

   ///<summary>Where in the window the first link is whose markup is <paramref name="markdown"/>: as high as its line.</summary>
   internal Rect BoundsOf(string markdown) => InAWindow.BoundsOf(markdown)[0];
}
