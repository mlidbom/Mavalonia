using Markdig.Extensions.TaskLists;
using Markdig.Helpers;
using Markdig.Parsers;
using Markdig.Syntax;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>Has Markdig read the box of a task only where GitHub does: before all else in a list item, and before white space.</summary>
///<remarks>Markdig's own parser reads one anywhere in a list item, whatever follows it, so that <c>- [x](a)</c> has a box and no link.</remarks>
class BoxOfATaskParser : TaskListInlineParser
{
   readonly bool _mayEndALine;

   ///<param name="mayEndALine">Whether a box may be all there is on its line. Where a person writes, it may not: so far, it may be the start of anything, such as of <c>[x](a)</c>. Only a space makes it a box, as one makes a list item of a dash.</param>
   internal BoxOfATaskParser(bool mayEndALine) => _mayEndALine = mayEndALine;

   public override bool Match(InlineProcessor processor, ref StringSlice slice) => IsBeforeAllElseInAListItem(processor) && IsWhiteSpaceAt(slice.Start + BoxOfATask.LengthOfItsMarkup, slice.Text) && base.Match(processor, ref slice);

   static bool IsBeforeAllElseInAListItem(InlineProcessor processor) =>
      processor is { Inline: null, Root.FirstChild: null, Block: ParagraphBlock { Parent: ListItemBlock item } paragraph } && item[0] == paragraph;

   ///<summary>Markdig leaves the spaces at the end of a paragraph out of the slice, but not out of its text.</summary>
   bool IsWhiteSpaceAt(int index, string text) => index < text.Length && text[index] is not ('\r' or '\n') ? text[index] is ' ' or '\t' : _mayEndALine;
}
