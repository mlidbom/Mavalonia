using System.Reflection;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Editing.Comparison.Cases;

namespace Mavalonia.Markdown.Editing.Comparison.Versions;

///<summary>Makes edits with the version of the editor that it's loaded with: see <see cref="EditorVersion"/>.</summary>
static class EditRunner
{
   static readonly IReadOnlyDictionary<string, Edit> Edits = Edit.All.ToDictionary(it => it.Name);

   internal static Assembly EditorAssembly => typeof(RenderedEditor).Assembly;

   ///<summary>What <see cref="EditResult"/> has, of the edit called <paramref name="editName"/> with what is from <paramref name="start"/> to <paramref name="end"/> of <paramref name="document"/> selected.</summary>
   internal static (string ShownBefore, string? Exception, string Markdown, string Text, string Shown) Run(string document, int start, int end, string editName)
   {
      using var editor = new RenderedEditor(new TextDocument(document), new TextSelection(start, end));
      var shownBefore = ShownBlocks.Describe(editor.Rendered);
      try
      {
         Edits[editName].Make(editor);
      }
      catch(Exception exception) when(!IsFromMissingApi(exception))
      {
         return (shownBefore, $"{exception.GetType().Name}: {exception.Message}", "", "", "");
      }

      return (shownBefore, null, VisibleMarkdown.Of(editor.Document.Text, editor.Selection), ShownBlocks.GetText(editor.Rendered), ShownBlocks.Describe(editor.Rendered));
   }

   ///<summary>Whether the release doesn't have what the edit calls. That isn't a result of the edit, so it ends the program.</summary>
   static bool IsFromMissingApi(Exception exception) => exception is MissingMemberException or TypeLoadException;
}
