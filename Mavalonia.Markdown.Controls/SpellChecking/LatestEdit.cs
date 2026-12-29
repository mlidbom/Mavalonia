using AvaloniaEdit.Document;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Controls.SpellChecking;

///<summary>Where a document was edited last, which tells of the word that the caret is in whether a person is typing it.</summary>
sealed class LatestEdit
{
   ///<summary>What was written, or where text was removed. Null when a person has left it, or nothing was edited yet.</summary>
   SourceRange? _written;

   internal void Follow(DocumentChangeEventArgs change)
   {
      foreach(var replacement in change.Replacements) _written = new SourceRange(replacement.Offset, replacement.Offset + replacement.InsertionLength);
   }

   ///<summary>Whether it was made in <paramref name="range"/>, or at either end of that.</summary>
   internal bool IsIn(SourceRange range) => _written is {} written && written.Start <= range.End && written.End >= range.Start;

   ///<summary>To be done when a person has gone on from it: a word that they come back to isn't being typed before they edit it again.</summary>
   internal void Forget() => _written = null;
}
