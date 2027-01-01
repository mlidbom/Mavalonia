using System.Reflection;
using AvaloniaEdit.Document;

namespace Mavalonia.Markdown.Editing.Comparison;

///<summary>Makes edits with the version of the editor that it's loaded with: see <see cref="EditorVersion"/>.</summary>
static class EditRunner
{
   static readonly IReadOnlyDictionary<string, Edit> Edits = Edit.All.ToDictionary(it => it.Name);

   internal static Assembly EditorAssembly => typeof(RenderedEditor).Assembly;

   ///<summary>What <see cref="EditResult"/> has, of the edit called <paramref name="edit"/> with what is from <paramref name="start"/> to <paramref name="end"/> of <paramref name="document"/> selected.</summary>
   internal static (string ShownBefore, string Markdown, string Text, string Shown) Run(string document, int start, int end, string edit)
   {
      using var editor = new RenderedEditor(new TextDocument(document), new TextSelection(start, end));
      var shownBefore = ShownBlocks.Describe(editor.Rendered);
      try
      {
         Edits[edit].Make(editor);
      }
      catch(Exception exception) when(exception is not (MissingMemberException or TypeLoadException)) // Those say that the release doesn't have what the edit calls.
      {
         return (shownBefore, $"{exception.GetType().Name}: {exception.Message}", "", "");
      }

      return (shownBefore, VisibleMarkdown.Of(editor.Document.Text, editor.Selection), string.Concat(editor.Rendered.Blocks.Select(it => it.Text.Value)), ShownBlocks.Describe(editor.Rendered));
   }
}
