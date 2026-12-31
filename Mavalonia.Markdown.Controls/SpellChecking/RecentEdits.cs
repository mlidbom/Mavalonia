using AvaloniaEdit.Document;
using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Controls.SpellChecking;

///<summary>Where a document was edited lately, by whoever did, which tells of the word that the caret is in whether a person is typing it.</summary>
sealed class RecentEdits
{
   ///<summary>What each edit wrote, or where it removed text, as of now.</summary>
   IReadOnlyList<SourceRange> _edited = [];

   internal void Follow(DocumentChangeEventArgs change)
   {
      foreach(var replacement in change.Replacements)
         _edited = [.._edited.Select(it => it.MovedBy(replacement)), new SourceRange(replacement.Offset, replacement.Offset + replacement.InsertionLength)];
   }

   ///<summary>Whether any was made in <paramref name="range"/>, or at either end of that.</summary>
   internal bool HasAnyIn(SourceRange range) => _edited.Any(it => IsIn(range, it));

   static bool IsIn(SourceRange range, SourceRange edited) => edited.Start <= range.End && edited.End >= range.Start;

   ///<summary>Forgets those outside of <paramref name="range"/>, that of the word that a person is typing: another that they come back to isn't being typed before they edit it again. Null when they're typing none.</summary>
   internal void RetainOnlyIn(SourceRange? range) => _edited = range is {} retained ? [.._edited.Where(it => IsIn(retained, it))] : [];

   internal void Clear() => _edited = [];
}
