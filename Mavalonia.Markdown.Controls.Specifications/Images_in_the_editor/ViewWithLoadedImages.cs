using AvaloniaEdit.Document;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Specifications;

namespace Mavalonia.Markdown.Controls.Specifications.Images_in_the_editor;

///<summary>A view that has loaded <c>i.png</c> and <c>j.png</c>, and so shows them in each document that is opened in it, without a frame being rendered: to edit thousands of documents quickly.</summary>
class ViewWithLoadedImages
{
   readonly RenderedEditorView _view = new() { LoadImage = EditorWithImages.LoadUnlessMissing };

   internal ViewWithLoadedImages()
   {
      var editor = Open("‸![](i.png)![](j.png)");
      new HeadlessWindow(_view).RenderFramesUntil(() => Shown(editor) == "▣▣");
   }

   ///<summary>Opens <paramref name="markdown"/>, which is said as <see cref="MarkdownWithSelection"/>, in place of what was open.</summary>
   internal RenderedEditor Open(string markdown) => Open(MarkdownWithSelection.Parse(markdown));

   internal RenderedEditor Open(MarkdownWithSelection markdown)
   {
      var document = new TextDocument(markdown.Markdown);
      document.UndoStack.ClearAll();
      return _view.Editor = new RenderedEditor(document, markdown.Selection);
   }

   internal static string Shown(RenderedEditor editor) => EditorWithImages.WithImagesAsSaid(editor.Rendered.PlainText.Value);
   internal static string Described(RenderedEditor editor) => new MarkdownWithSelection(editor.Document.Text, editor.Selection).ToString();

   ///<summary>The markdown after doing <paramref name="edits"/> to <paramref name="markdown"/>, with what is selected.</summary>
   internal string After(string markdown, params Action<RenderedEditor>[] edits)
   {
      var editor = Open(markdown);
      foreach(var edit in edits) edit(editor);
      return Described(editor);
   }

   ///<summary>What is shown after doing <paramref name="edits"/> to <paramref name="markdown"/>.</summary>
   internal string ShownAfter(string markdown, params Action<RenderedEditor>[] edits)
   {
      var editor = Open(markdown);
      foreach(var edit in edits) edit(editor);
      return Shown(editor);
   }
}
