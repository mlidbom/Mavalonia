using AvaloniaEdit.Document;
using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing;

///<summary>
/// The line breaks of a document that are to be hard ones, which the viewers that follow CommonMark show as line breaks: those that a person breaks a line with, and those that were hard already where text is edited.<br/>
/// Markdown has a hard line break only between two lines of a paragraph. So each is written with its backslash while it's between two, and without it otherwise, such as until something is typed on the line after it.
///</summary>
///<remarks>Line breaks written elsewhere, such as those of pasted text, stay as they are.</remarks>
class HardLineBreaks
{
   ///<summary>The end of the line that each ends.</summary>
   IReadOnlyList<int> _endsOfLines = [];

   ///<summary>
   /// Follows <paramref name="change"/>, and returns the changes to make after it, for the line breaks around it to be hard ones where they are to be and can be. Each is made to what is rendered after the one before it.<br/>
   /// They are changes of their own, as what is between a line break and the text that is changed may be known to others, such as an application that keeps where the placeholder of an image is. Replaced by the same text, it would be lost to them.
   ///</summary>
   ///<param name="before">What is rendered before the change.</param>
   ///<param name="change">The change that is made to the document.</param>
   ///<param name="newLineBreak">The line break that a person breaks a line with by the change. Null when that isn't what they do.</param>
   internal IReadOnlyList<SourceChange> Follow(RenderedMarkdown before, SourceChange change, ParagraphLineBreak? newLineBreak)
   {
      if(change.ChangesNothing) return [];

      var replacement = new DocumentReplacement(change.Replaced.Start, change.Replaced.In(before.Source), change.Replacement);
      var surroundingHardLineBreaks = ParagraphLineBreak.FindEndsOfLinesWithBackslash(before, SurroundingLines(before.Source, change.Replaced));

      _endsOfLines = [.._endsOfLines.Union(surroundingHardLineBreaks).Select(replacement.MoveEndOfLine).OfType<int>().Union(newLineBreak is null ? [] : [newLineBreak.EndOfLine]).Order()];
      var withRemainingBackslash = surroundingHardLineBreaks.Where(it => !replacement.HasReplaced(it - 1)).Select(replacement.MoveEndOfLine).OfType<int>().ToHashSet();
      var surroundingLinesAfterwards = SurroundingLines(change.After.Source, new SourceRange(change.Replaced.Start, change.Replaced.Start + change.Replacement.Length));

      var rewritings = new List<SourceChange>();
      foreach(var endOfLine in _endsOfLines.Where(it => withRemainingBackslash.Contains(it) || surroundingLinesAfterwards.Touches(it)).Reverse()) // From the last, so that those before it stay where they are.
      {
         var rendered = rewritings.LastOrDefault(change).After;
         if(Rewrite(rendered, endOfLine, withRemainingBackslash.Contains(endOfLine), isBesideChange: surroundingLinesAfterwards.Touches(endOfLine)) is not {} rewriting) continue;

         _endsOfLines = [.._endsOfLines.Select(it => it < endOfLine ? it : it + rewriting.Replacement.Length - rewriting.Replaced.Length)];
         rewritings.Add(rewriting);
      }

      return rewritings;
   }

   ///<summary>Follows a change that others make to the document, or that is undone.</summary>
   internal void Follow(DocumentChangeEventArgs change)
   {
      var replacement = new DocumentReplacement(change.Offset, change.RemovedText.Text, change.InsertedText.Text);
      _endsOfLines = [.._endsOfLines.Select(replacement.MoveEndOfLine).OfType<int>()];
   }

   ///<summary>Whether all that <paramref name="change"/>, which was just made to <paramref name="document"/>, did was to make a line break a hard one, or a bare one.</summary>
   internal static bool IsRewriting(DocumentChangeEventArgs change, TextDocument document) =>
      change.InsertedText.Text + change.RemovedText.Text == @"\" && document.GetLineByOffset(change.Offset).EndOffset == change.Offset + change.InsertionLength;

   ///<summary>The line that <paramref name="range"/> starts on, with the end of the line before it, up to the end of the line that it ends on.</summary>
   static SourceRange SurroundingLines(string source, SourceRange range) =>
      new(source.StartOfLineAt(range.Start) is > 0 and var start ? source.EndOfLineBefore(start) : 0, source.EndOfLineAt(range.End));

   ///<summary>How the line break is written as it's to be. Null when it is already.</summary>
   static SourceChange? Rewrite(RenderedMarkdown rendered, int endOfLine, bool hasRemainingBackslash, bool isBesideChange) => ParagraphLineBreak.Find(rendered, endOfLine) switch
   {
      { HasBackslash: true } hard => isBesideChange && !hard.CanHaveBackslash ? hard.RemoveBackslash() : null,
      _ when hasRemainingBackslash && IsUnescapedBackslashAt(rendered.Source, endOfLine - 1) => SourceChange.Remove(rendered, new SourceRange(endOfLine - 1, endOfLine)), // It's shown, now that it's no part of a line break.
      { CanHaveBackslash: true } soft => soft.AddBackslash(),
      _ => null
   };

   ///<summary>Of the backslashes in a row, each escapes the next or is escaped.</summary>
   static bool IsUnescapedBackslashAt(string source, int offset) => (offset - source.AsSpan(0, offset + 1).LastIndexOfAnyExcept('\\')) % 2 == 1;
}
