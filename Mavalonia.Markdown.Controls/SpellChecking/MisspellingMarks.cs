using AvaloniaEdit.Document;
using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.SpellChecking;

namespace Mavalonia.Markdown.Controls.SpellChecking;

///<summary>Which words of a <see cref="MarkdownEditor"/> are marked as misspelled: decides on its <see cref="MarkdownEditor.MisspelledWords"/>.</summary>
sealed class MisspellingMarks
{
   readonly MarkdownEditor _editor;

   internal MisspellingMarks(MarkdownEditor editor) => _editor = editor;

   ///<summary>The marks move with the text until it's checked again. A word that is changed loses its own.</summary>
   internal void Follow(DocumentChangeEventArgs change) =>
      _editor.MisspelledWords = change.Replacements.Aggregate(_editor.MisspelledWords, (words, replacement) => [..words.Where(it => !it.IsChangedBy(replacement)).Select(it => it.MovedBy(replacement))]);

   ///<summary>Marks those of <paramref name="words"/> that are misspelled, and nothing else. One of which <paramref name="verdicts"/> doesn't know it yet stays marked if it was.</summary>
   internal void Update(IEnumerable<CheckableWord> words, SpellingVerdicts verdicts)
   {
      var marked = _editor.MisspelledWords.ToHashSet();
      List<SourceRange> misspelled = [..words.Where(IsToBeMarked).Select(it => it.Range)];
      if(!misspelled.SequenceEqual(_editor.MisspelledWords)) _editor.MisspelledWords = misspelled; // Otherwise all would be drawn anew for nothing.

      bool IsToBeMarked(CheckableWord word) => verdicts.IsMisspelled(word.Text) || (!verdicts.IsRight(word.Text) && marked.Contains(word.Range));
   }

   internal void Clear() => _editor.MisspelledWords = [];
}
