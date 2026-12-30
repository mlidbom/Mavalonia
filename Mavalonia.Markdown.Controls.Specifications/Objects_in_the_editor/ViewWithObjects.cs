using AvaloniaEdit.Document;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Specifications;

namespace Mavalonia.Markdown.Controls.Specifications.Objects_in_the_editor;

///<summary>A view that shows objects in each document that is opened in it, without a frame being rendered: to edit thousands of documents quickly.</summary>
abstract class ViewWithObjects
{
   private protected ViewWithObjects(RenderedEditorView view) => View = view;

   private protected RenderedEditorView View { get; }

   ///<summary>Opens <paramref name="markdown"/>, which is said as <see cref="MarkdownWithSelection"/>, in place of what was open.</summary>
   internal RenderedEditor Open(string markdown) => Open(MarkdownWithSelection.Parse(markdown));

   internal RenderedEditor Open(MarkdownWithSelection markdown)
   {
      var document = new TextDocument(markdown.Markdown);
      document.UndoStack.ClearAll();
      return View.Editor = new RenderedEditor(document, markdown.Selection);
   }

   internal static string Shown(RenderedEditor editor) => string.Join('\n', editor.Rendered.TextsWithObjects);
   internal static string Described(RenderedEditor editor) => new MarkdownWithSelection(editor.Document.Text, editor.Selection).ToString();

   ///<summary>The markdown after doing <paramref name="edits"/> to <paramref name="markdown"/>, with what is selected.</summary>
   internal string After(string markdown, params Action<RenderedEditor>[] edits) => Described(Edit(markdown, edits));

   ///<summary>What is shown after doing <paramref name="edits"/> to <paramref name="markdown"/>.</summary>
   internal string ShownAfter(string markdown, params Action<RenderedEditor>[] edits) => Shown(Edit(markdown, edits));

   RenderedEditor Edit(string markdown, Action<RenderedEditor>[] edits)
   {
      var editor = Open(markdown);
      foreach(var edit in edits) edit(editor);
      return editor;
   }
}
