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

   ///<summary>What makes any description one that no diagram can be drawn of, wherever it is.</summary>
   internal const string Error = "}{";

   ///<summary>How often to look for a diagram that isn't drawn at once, such as on a computer that is busy.</summary>
   const int MostFrames = 20;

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
      _window.RenderFramesUntil(() => !HasCodeThatMayBecomeADiagram(BlocksOf(_view.Editor)));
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

   ///<summary>The editor after doing <paramref name="edits"/> to <paramref name="markdown"/>, with the time that it may take to draw what they make.</summary>
   RenderedEditor Edit(string markdown, Action<RenderedEditor>[] edits)
   {
      var editor = Open(markdown);
      foreach(var edit in edits) edit(editor);
      for(var frame = 0; frame < MostFrames && HasCodeThatMayBecomeADiagram(BlocksOf(editor)); frame++)
      {
         _window.RenderFrame();
         Thread.Sleep(5);
      }

      return editor;
   }

   static IReadOnlyList<string> BlocksOf(RenderedEditor editor) => editor.Rendered.Described;

   static bool HasCodeThatMayBecomeADiagram(IReadOnlyList<string> blocks) => blocks.Any(it => it.Contains("code mermaid \"graph TD\n", StringComparison.Ordinal) && !it.Contains(Error, StringComparison.Ordinal));

   ///<summary>Types <paramref name="text"/> as a person does: one character at a time, the line breaks with the Enter key.</summary>
   internal static Action<RenderedEditor> Type(string text) => editor =>
   {
      foreach(var character in text)
         if(character == '\n') editor.StartNewBlock();
         else editor.Type(character.ToString());
   };
}
