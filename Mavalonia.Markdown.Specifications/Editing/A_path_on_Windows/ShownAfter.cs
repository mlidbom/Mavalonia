using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Specifications.Rendering;

namespace Mavalonia.Markdown.Specifications.Editing.A_path_on_Windows;

///<summary>Lets specifications say what is shown after editing a path.</summary>
static class ShownAfter
{
   ///<summary>What is shown, with its formatting, after doing <paramref name="edits"/> to <paramref name="markdown"/>. Each block is on a line of its own.</summary>
   internal static string Shown(string markdown, params Action<RenderedEditor>[] edits)
   {
      using var editor = Editing.EditorOf(markdown);
      foreach(var edit in edits) edit(editor);
      return string.Join('\n', editor.Rendered.Blocks.Select(it => it.Text.DescribedWithFormatting));
   }
}
