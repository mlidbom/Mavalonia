using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Changes;

///<summary>Changes what a block is, such as to an item of a list, when there are several ways to do that.</summary>
///<remarks>
/// In another container, markdown may read otherwise what is written the same: a line right below the block may become a part of it,<br/>
/// and a line of its own text the start of another block, such as that of the task <c>- [ ] 1. a</c> outside its list.
///</remarks>
class BlockChange
{
   ///<summary>The ways to make a change to a block of what is rendered, the best first. None when there is nothing to change.</summary>
   internal delegate IEnumerable<SourceChange> Ways(RenderedMarkdown rendered, RenderedBlock block);

   readonly RenderedMarkdown _rendered;
   readonly RenderedBlock _block;
   readonly Ways _ways;

   internal BlockChange(RenderedMarkdown rendered, RenderedBlock block, Ways ways)
   {
      _rendered = rendered;
      _block = block;
      _ways = ways;
   }

   ///<summary>The best of the ways that leave all blocks their text: with the block as it's written, or else with the starts of its lines escaped. Null when none does.</summary>
   internal SourceChange? ThatKeepsAllText() => _ways(_rendered, _block).FirstOrDefault(KeepsAllText) ?? WaysWithTheStartsOfItsLinesEscaped().FirstOrDefault(KeepsAllText);

   IEnumerable<SourceChange> WaysWithTheStartsOfItsLinesEscaped() =>
      EscapeTheStartsOfItsLines() is {} escaping ? _ways(escaping.After, escaping.After.Blocks[_rendered.NumberOf(_block)]).Select(escaping.FollowedBy) : [];

   ///<summary>Null when that doesn't look right. All text is retained when nothing is new but a backslash before each char that is escaped.</summary>
   SourceChange? EscapeTheStartsOfItsLines()
   {
      var text = FormattedText.Of(_rendered, _block);
      var escaped = text.WithTheStartOfItsLinesEscaped;
      if(new TextReplacement(RenderedRange.OfAll(_rendered, _block, _block), escaped).ThatLooksRight() is not {} change) return null;

      var charsToEscape = _block.Text.Chars.Where((_, index) => escaped.Chars[index] != text.Chars[index]);
      var insertion = SourceChange.Replace(_rendered, change.Replaced, [..InsertBackslashesBefore(charsToEscape, change.Replaced)]);
      return insertion.Replacement == change.Replacement ? insertion : change;
   }

   ///<summary>What is in <paramref name="range"/>, with a new backslash before each of <paramref name="chars"/>.</summary>
   static IEnumerable<MarkdownPart> InsertBackslashesBefore(IEnumerable<RenderedChar> chars, SourceRange range)
   {
      var start = range.Start;
      foreach(var toEscape in chars)
      {
         yield return new SourceRange(start, toEscape.Source.Start);
         yield return @"\";
         start = toEscape.Source.Start;
      }

      yield return new SourceRange(start, range.End);
   }

   //bug: The document may be changed once more after this, by HardLineBreaks. Making a bulleted list of the one paragraph "-\\\n  - " gives "- -\n  - ", without the backslash that the check was made with, and so with a list in the item.
   bool KeepsAllText(SourceChange change) =>
      change.After.Blocks.Count == _rendered.Blocks.Count
   && _rendered.Blocks.Zip(change.After.Blocks).All(it => HaveTheSameText(it.First, it.Second) || (it.First == _block && BecomesATaskByItsText(it.Second)));

   ///<summary>But for empty lines at the end of it, which text has only as long as it isn't right before a list.</summary>
   static bool HaveTheSameText(RenderedBlock before, RenderedBlock after) => before.Text.Value.TrimEnd('\n') == after.Text.Value.TrimEnd('\n');

   ///<summary>Whether the block, such as <c>[ ] a</c>, starts with what is the box of a task in the item of a list that it becomes.</summary>
   bool BecomesATaskByItsText(RenderedBlock after) => _block is not TaskParagraph && after is TaskParagraph;
}
