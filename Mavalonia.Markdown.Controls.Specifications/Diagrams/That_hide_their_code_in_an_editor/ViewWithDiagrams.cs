using AvaloniaEdit.Document;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Specifications;
using Mavalonia.Markdown.Specifications.Rendering;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.That_hide_their_code_in_an_editor;

///<summary>The rendered view of an editor, in which documents with diagrams are opened and edited.</summary>
class ViewWithDiagrams
{
   internal const string Description = "graph TD\nab";

   readonly RenderedEditorView _view = new();
   readonly HeadlessWindow _window;

   internal ViewWithDiagrams() => _window = new HeadlessWindow(_view);

   ///<summary>Opens <paramref name="markdown"/>, which is said as <see cref="MarkdownWithSelection"/>, as an application does, once its diagrams are drawn.</summary>
   internal RenderedEditor Open(string markdown)
   {
      var parsed = MarkdownWithSelection.Parse(markdown);
      var document = new TextDocument(parsed.Markdown);
      document.UndoStack.ClearAll();
      _view.Editor = new RenderedEditor(document, parsed.Selection);
      _window.RenderFramesUntilDiagramsAreDrawn();
      return _view.Editor;
   }

   ///<summary>The markdown after doing <paramref name="edits"/> to <paramref name="markdown"/>, with what is selected.</summary>
   internal string After(string markdown, params Action<RenderedEditor>[] edits)
   {
      var editor = Edit(markdown, edits);
      return new MarkdownWithSelection(editor.Document.Text, editor.Selection).ToString();
   }

   ///<summary>Each block after doing <paramref name="edits"/> to <paramref name="markdown"/>, described as <see cref="RenderedMarkdownDescriptionEX"/> describes it.</summary>
   internal IReadOnlyList<string> BlocksAfter(string markdown, params Action<RenderedEditor>[] edits) => BlocksOf(Edit(markdown, edits));

   ///<summary>The editor after doing <paramref name="edits"/> to <paramref name="markdown"/>, once the diagrams that they make are drawn.</summary>
   RenderedEditor Edit(string markdown, Action<RenderedEditor>[] edits)
   {
      var editor = Open(markdown);
      foreach(var edit in edits) edit(editor);
      _window.RenderFramesUntilDiagramsAreDrawn();
      return editor;
   }

   static IReadOnlyList<string> BlocksOf(RenderedEditor editor) => editor.Rendered.Described;

   ///<summary>Types <paramref name="text"/> as a person does: one character at a time, the line breaks with the Enter key.</summary>
   internal static Action<RenderedEditor> Type(string text) => editor =>
   {
      foreach(var character in text)
         if(character == '\n') editor.StartNewBlock();
         else editor.Type(character.ToString());
   };
}
