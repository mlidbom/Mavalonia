using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.SpellChecking;

namespace Mavalonia.Markdown.Controls.SpellChecking;

///<summary>The words in a <see cref="MarkdownEditor"/> whose spelling can be checked, as they are whenever they're looked for. Only while the editor is in a window.</summary>
sealed class EditorWords
{
   readonly MarkdownEditor _editor;
   readonly CheckableWordFinder _finder = new();

   internal EditorWords(MarkdownEditor editor) => _editor = editor;

   ///<summary>From the first to the last, without those that the application shows as <see cref="MarkdownEditor.Links"/>.</summary>
   internal IReadOnlyList<CheckableWord> FindAll() => _finder.FindIn(_editor.Rendered, _editor.Links.Select(it => it.Range));

   ///<summary>The word that the caret is in or at an end of, or that is selected, as a person sees it in the view that is shown. Null when there is none.</summary>
   ///<remarks>In the rendered view, that's the word also where the caret is outside of the markup around it, such as before the <c>**</c> of a bold word. In the source view, where the markup is seen, it isn't.</remarks>
   internal CheckableWord? FindAtCaret()
   {
      var (selection, rendered) = (_editor.Selection, _editor.Rendered);
      if(_editor.ShowsSource) return FindFirst(it => it.IsAt(selection.Range));

      var selected = new RenderedRange(rendered, rendered.PositionAt(selection.Start), rendered.PositionAt(selection.End));
      return FindFirst(it => it.IsAt(selected));
   }

   CheckableWord? FindFirst(Func<CheckableWord, bool> isTheOne) => FindAll().Where(isTheOne).Select(it => (CheckableWord?)it).FirstOrDefault();
}
