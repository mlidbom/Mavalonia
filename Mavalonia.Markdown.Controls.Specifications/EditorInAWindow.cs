using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.VisualTree;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.Rendering;
using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Specifications;
using Mavalonia.Markdown.Specifications.Rendering;

namespace Mavalonia.Markdown.Controls.Specifications;

///<summary>A <see cref="MarkdownEditor"/> that a person is writing in. What it edits is said as <see cref="MarkdownWithSelection"/>.</summary>
class EditorInAWindow
{
   ///<param name="markdown">The document, with what is selected of it.</param>
   ///<param name="readsFrontMatter">The editor's <see cref="MarkdownEditor.ReadsFrontMatter"/>, from the start, so that what is selected is where it is in what is rendered with it.</param>
   ///<param name="codeFiles">The editor's <see cref="MarkdownEditor.CodeFiles"/>, from the start too.</param>
   internal EditorInAWindow(string markdown, bool readsFrontMatter = false, ICodeFiles? codeFiles = null) : this(MarkdownWithSelection.Parse(markdown), readsFrontMatter, codeFiles) {}

   EditorInAWindow(MarkdownWithSelection markdown, bool readsFrontMatter, ICodeFiles? codeFiles) : this(new TextDocument(markdown.Markdown), readsFrontMatter, codeFiles) => Editor.Selection = markdown.Selection;

   ///<summary>An editor of <paramref name="document"/>, such as one that another editor edits too. Its caret is at the end.</summary>
   internal EditorInAWindow(TextDocument document, bool readsFrontMatter = false, ICodeFiles? codeFiles = null) : this(document, readsFrontMatter, codeFiles, it => new HeadlessWindow(it)) {}

   EditorInAWindow(TextDocument document, bool readsFrontMatter, ICodeFiles? codeFiles, Func<Control, HeadlessWindow> showInWindow)
   {
      Editor = new MarkdownEditor { Document = document, Padding = new Thickness(10), ReadsFrontMatter = readsFrontMatter, CodeFiles = codeFiles };
      Editor.LinkClicked += (_, click) => LinkClicks.Add(click);
      Window = showInWindow(Editor);
      Editor.FocusTheView();
   }

   ///<inheritdoc cref="HeadlessWindow.OfAnotherProgram"/>
   internal static EditorInAWindow OfAnotherProgram(string markdown) => new(new TextDocument(markdown), readsFrontMatter: false, codeFiles: null, HeadlessWindow.OfAnotherProgram);

   ///<summary>An editor of <paramref name="markdown"/>, in which a person has just written up to the caret, which is in code. So that is shown as code, also when it describes a diagram that can be drawn.</summary>
   internal static EditorInAWindow WithCodeBeingWritten(string markdown)
   {
      const string writtenAndDeleted = " *-- }{"; // With it, the code is no diagram, so that it isn't hidden before the person is there.
      return new EditorInAWindow(markdown.Replace("‸", $"{writtenAndDeleted}‸", StringComparison.Ordinal)).Press(PhysicalKey.Backspace, times: writtenAndDeleted.Length);
   }

   internal MarkdownEditor Editor { get; }
   internal HeadlessWindow Window { get; }
   internal List<LinkClickedEventArgs> LinkClicks { get; } = [];

   ///<summary>The <see cref="LinkClickedEventArgs.Target"/> of each of <see cref="LinkClicks"/>.</summary>
   internal IReadOnlyList<string> ClickedLinks => [..LinkClicks.Select(it => it.Target)];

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

   ///<summary>Shows the source view, with the keyboard focus, and with what is selected in <paramref name="markdown"/>, the text of the document, selected there: also where the rendered view shows nothing, such as in the box of a task.</summary>
   internal EditorInAWindow ShowTheSourceOf(string markdown)
   {
      Editor.ShowsSource = true;
      Editor.Selection = MarkdownWithSelection.Parse(markdown).Selection;
      Editor.FocusTheView();
      return this;
   }

   internal string Markdown => new MarkdownWithSelection(Editor.Document.Text, Editor.Selection).ToString();

   ///<summary>The text that the rendered view shows, without the markup.</summary>
   internal string Shown => RenderedView.Editor!.Rendered.PlainText.Value;

   ///<summary>Each block that the rendered view shows, described as <see cref="RenderedMarkdownDescriptionEX"/> describes it.</summary>
   internal IReadOnlyList<string> Blocks => RenderedView.Editor!.Rendered.Described;

   ///<summary>Where <paramref name="markdown"/> is first in the <see cref="MarkdownEditor.Document"/>.</summary>
   internal SourceRange RangeOf(string markdown) => Editor.Document.Text.IndexOf(markdown, StringComparison.Ordinal) is var start and >= 0
                                                       ? new SourceRange(start, start + markdown.Length)
                                                       : throw new ArgumentException($"The document has no {markdown}.", nameof(markdown));

   ///<summary>The markdown that each of <see cref="MarkdownEditor.Highlights"/> is over now.</summary>
   internal IReadOnlyList<string> Highlighted => [..Editor.Highlights.Select(it => Editor.Document.Text[it.Range.Start..it.Range.End])];

   ///<summary>Shows each of <paramref name="markdown"/> as a link, where it's first in the <see cref="MarkdownEditor.Document"/>, to the target <c>to: </c> and itself.</summary>
   internal EditorInAWindow Link(params string[] markdown)
   {
      Editor.Links = [..markdown.Select(LinkOver)];
      return this;
   }

   internal SourceLink LinkOver(string markdown) => new(RangeOf(markdown), $"to: {markdown}");

   ///<summary>The markdown that each of <see cref="MarkdownEditor.Links"/> is over now.</summary>
   internal IReadOnlyList<string> Linked => [..Editor.Links.Select(it => Editor.Document.Text[it.Range.Start..it.Range.End])];

   ///<summary>What the source view shows its lines in.</summary>
   internal TextView TextViewOfTheSource => Editor.GetVisualDescendants().OfType<TextEditor>().Single().TextArea.TextView;

   ///<summary>
   /// Where in the window <paramref name="markdown"/> is shown, in the view that is, where it's first in the <see cref="MarkdownEditor.Document"/>:<br/>
   /// a rectangle for each row of it in the source view, and one in the rendered view, where it's to be on one line.
   ///</summary>
   internal IReadOnlyList<Rect> BoundsOf(string markdown)
   {
      Window.RenderFrame();
      return Editor.ShowsSource ? BoundsInTheSourceOf(RangeOf(markdown)) : [BoundsInTheRenderedViewOf(RangeOf(markdown))];
   }

   IReadOnlyList<Rect> BoundsInTheSourceOf(SourceRange range) =>
      [..BackgroundGeometryBuilder.GetRectsForSegment(TextViewOfTheSource, new TextSegment { StartOffset = range.Start, EndOffset = range.End }).Select(it => new Rect(Window.PointOf(TextViewOfTheSource, it.TopLeft), it.Size))];

   ///<summary>From where the caret is at the start of <paramref name="range"/> to where it is at the end. What is selected starts where the caret is, so that code that is written isn't hidden as the caret leaves it.</summary>
   Rect BoundsInTheRenderedViewOf(SourceRange range)
   {
      var selection = Editor.Selection;
      var (start, end) = (CaretAt(range.Start), CaretAt(range.End));
      Editor.Selection = selection;
      return new Rect(Window.PointOf(Editor, start.TopLeft), Window.PointOf(Editor, new Point(end.Left, end.Bottom)));

      Rect CaretAt(int offset)
      {
         Editor.Selection = new(selection.Caret, offset);
         return Editor.CaretRectangle;
      }
   }

   ///<summary>The pixels of a frame of the window that the first line of <paramref name="markdown"/> is drawn on: see <see cref="BoundsOf"/>.</summary>
   internal PixelRect PixelsOf(string markdown) => PixelRect.FromRect(BoundsOf(markdown)[0], scale: 1);

   ///<summary>How the first line of <paramref name="markdown"/> is underlined, in the view that is shown: see <see cref="DrawnUnderline.In"/>.</summary>
   internal DrawnUnderline UnderlineOf(string markdown) => DrawnUnderline.In(Window, RenderedView, PixelsOf(markdown));

   ///<summary>Clicks in the middle of the first line of <paramref name="markdown"/>, in the view that is shown: see <see cref="BoundsOf"/>.</summary>
   internal EditorInAWindow Click(string markdown, RawInputModifiers modifiers = RawInputModifiers.None)
   {
      Window.Click(BoundsOf(markdown)[0].Center, modifiers);
      return this;
   }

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
