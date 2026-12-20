using Avalonia;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.VisualTree;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Specifications;
using Mavalonia.Markdown.Specifications.Rendering;

namespace Mavalonia.Markdown.Controls.Specifications;

///<summary>A <see cref="MarkdownEditor"/> that a person is writing in. What it edits is said as <see cref="MarkdownWithSelection"/>.</summary>
class EditorInAWindow
{
   ///<param name="markdown">The document, with what is selected of it.</param>
   ///<param name="readsFrontMatter">The editor's <see cref="MarkdownEditor.ReadsFrontMatter"/>, from the start, so that what is selected is where it is in what is rendered with it.</param>
   internal EditorInAWindow(string markdown, bool readsFrontMatter = false) : this(MarkdownWithSelection.Parse(markdown), readsFrontMatter) {}

   EditorInAWindow(MarkdownWithSelection markdown, bool readsFrontMatter) : this(new TextDocument(markdown.Markdown), readsFrontMatter) => Editor.Selection = markdown.Selection;

   ///<summary>An editor of <paramref name="document"/>, such as one that another editor edits too. Its caret is at the end.</summary>
   internal EditorInAWindow(TextDocument document, bool readsFrontMatter = false)
   {
      Editor = new MarkdownEditor { Document = document, Padding = new Thickness(10), ReadsFrontMatter = readsFrontMatter };
      Window = new HeadlessWindow(Editor);
      Editor.FocusTheView();
   }

   internal MarkdownEditor Editor { get; }
   internal HeadlessWindow Window { get; }

   internal RenderedEditorView RenderedView => Editor.GetVisualDescendants().OfType<RenderedEditorView>().Single();

   ///<summary>What the view tells an input method of the text and the caret, as Avalonia asks it on a desktop. The headless platform has no input method.</summary>
   internal TextInputMethodClient InputMethodClient
   {
      get
      {
         var request = new TextInputMethodClientRequestedEventArgs { RoutedEvent = InputElement.TextInputMethodClientRequestedEvent };
         RenderedView.RaiseEvent(request);
         return request.Client!;
      }
   }

   internal string Markdown => new MarkdownWithSelection(Editor.Document.Text, Editor.Selection).ToString();

   ///<summary>The text that the rendered view shows, without the markup.</summary>
   internal string Shown => RenderedView.Editor!.Rendered.PlainText.Value;

   ///<summary>Each block that the rendered view shows, described as <see cref="RenderedMarkdownDescriptionEX"/> describes it.</summary>
   internal IReadOnlyList<string> Blocks => RenderedView.Editor!.Rendered.Described;

   internal EditorInAWindow Type(string text)
   {
      Window.Type(text);
      return this;
   }

   internal EditorInAWindow Press(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None, int times = 1)
   {
      Window.Press(key, modifiers, times);
      return this;
   }

   ///<summary>A point in the window, in the middle of the line of text number <paramref name="line"/> of a document of paragraphs of one line, <paramref name="x"/> from the start of the text.</summary>
   internal Point PointInTheText(double x, int line = 0) => Window.PointOf(RenderedView, new Point(10 + x, 10 + 8 + line * 25));
}
