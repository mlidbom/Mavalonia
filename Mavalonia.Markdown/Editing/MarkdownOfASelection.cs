using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing;

///<summary>The markdown of what is selected, to be used elsewhere: without the containers that all of it is inside.</summary>
class MarkdownOfASelection
{
   readonly RenderedMarkdown _rendered;
   readonly RenderedRange _selected;

   internal MarkdownOfASelection(RenderedRange selected)
   {
      _rendered = selected.Rendered;
      _selected = selected;
   }

   internal string Markdown => WithDefinitionsOfLinks(_selected.IsInOneBlock ? MarkdownOfTextIn(_selected.Start.Block) : MarkdownOfSeveralBlocks());

   ///<summary>A link whose definition is elsewhere in the text would not be a link without it.</summary>
   string WithDefinitionsOfLinks(string markdown)
   {
      var definitions = _selected.PartInEachBlock.SelectMany(it => it.Start.Block.Text.Chars.Take(it.Start.Index..it.End.Index))
                                 .Select(it => it.Formatting.Link?.Definition)
                                 .OfType<string>()
                                 .Distinct()
                                 .Where(it => !markdown.Contains(it, StringComparison.Ordinal))
                                 .ToList();

      return definitions.Count == 0 ? markdown : $"{markdown}\n\n{string.Join('\n', definitions)}";
   }

   string MarkdownOfTextIn(RenderedBlock block)
   {
      if(block is CodeBlock or AlertTitle) return FormattedText.In(_selected).Value;

      var leftOut = ContainersToLeaveOut();
      return WithoutPrefixesOf(leftOut, PrefixOfTheFirstLineWithout(leftOut) + MarkdownOfTextBetween(_selected.Start, _selected.End));
   }

   string MarkdownOfSeveralBlocks()
   {
      var leftOut = ContainersToLeaveOut();
      var (start, startOfSource) = MarkdownOfTheStart();
      var (end, endOfSource) = MarkdownOfTheEnd();

      return WithoutPrefixesOf(leftOut, PrefixOfTheFirstLineWithout(leftOut) + start + _rendered.Source[startOfSource..endOfSource] + end);
   }

   ///<summary>The markdown of the text from <paramref name="start"/> to <paramref name="end"/>, which are in one block. A part of a <see cref="PathOnWindows"/> may be read otherwise by itself, and a pipe after one otherwise than in a table.</summary>
   string MarkdownOfTextBetween(RenderedPosition start, RenderedPosition end)
   {
      var range = _selected with { Start = start, End = end };
      var text = FormattedText.In(range);
      var markdown = InlineMarkdownWriter.PreferredWayToWrite(text);
      var isOfAPath = range.TouchesATokenWithAPath || PathOnWindows.In(markdown).Any();

      return isOfAPath ? MarkdownThatShows(start.Block is TableCell ? text.WithPipesAsTheyAre : text) : markdown;
   }

   ///<summary>As it's written, unless it's shown otherwise without what is around it, as the <c>__a__</c> of <c>C:\__a__\b</c> is.</summary>
   static string MarkdownThatShows(FormattedText text)
   {
      return InlineMarkdownWriter.PreferredWayToWrite(text.WaysToWriteElsewhere.FirstOrDefault(it => IsShown(it.Trimmed.WithBareLineBreaks)) ?? text);

      static bool IsShown(FormattedText text) => RenderedMarkdown.Of(InlineMarkdownWriter.PreferredWayToWrite(text)).Blocks is [{ Containers.Count: 0 } block] && text.LooksLike(block.Text);
   }

   ///<summary>What is copied is the start of all the containers it starts in, also when it starts in the middle of a list item.</summary>
   string PrefixOfTheFirstLineWithout(BlockContainers leftOut) => _selected.Start.Block.Containers.WithoutTheOutermost(leftOut.Count).PrefixOfALine(isTheFirstOf: _ => true);

   ///<summary>Those that all of the blocks are inside. But the title of an alert isn't one outside the alert, nor is the box of a task one outside its list.</summary>
   BlockContainers ContainersToLeaveOut()
   {
      var shared = _selected.ContainersAllOfItIsInside;
      return _selected.Start switch
      {
         { Index: 0, Block: AlertTitle title } => shared.Around(title.Alert),
         { Index: 0, Block: { Containers.Innermost: ListItem item, Text: var text } } when text.StartsWithTheBoxOfATask => shared.Around(item),
         { Index: 0, Block: TaskParagraph { Containers.Innermost: ListItem item } } when !_selected.IsInOneBlock => shared.Around(item),
         _ => shared
      };
   }

   ///<summary>The markdown of what is selected of the first block, as far as it isn't just its source, and the offset from which it is.</summary>
   (string Markdown, int StartOfSource) MarkdownOfTheStart()
   {
      var (block, index) = _selected.Start;
      if(IsNothingSelectedOfTheFirst) return ("", block.Source.End);

      return index == 0 || IsCopiedAsAWhole(block)
                ? ("", block.Source.Start)
                : (MarkdownOfTextBetween(_selected.Start, RenderedPosition.AtTheEndOf(block)), block.Text.Source.End);
   }

   ///<summary>The markdown of what is selected of the last block, as far as it isn't just its source, and the offset up to which it is.</summary>
   (string Markdown, int EndOfSource) MarkdownOfTheEnd()
   {
      var (block, index) = _selected.End;
      if(IsNothingSelectedOfTheLast) return ("", Math.Max(_rendered.Source.StartOfLineAt(block.Source.Start), _rendered.BlockBefore(block)!.Source.End)); // The block before may end with the line break.

      return _selected.End.IsAtTheEndOfItsBlock || IsCopiedAsAWhole(block)
                ? ("", block.Source.End)
                : (MarkdownOfTextBetween(RenderedPosition.AtTheStartOf(block), _selected.End), block.Text.Source.Start);
   }

   bool IsNothingSelectedOfTheFirst => _selected.Start is { IsAtTheEndOfItsBlock: true, Block: { Text.IsEmpty: false } block } && (block is not TableCell cell || cell == cell.Table.LastCell);
   bool IsNothingSelectedOfTheLast => _selected.End is { Index: 0, Block: { Text.IsEmpty: false } block } && (block is not TableCell cell || cell == cell.Table.FirstCell);

   ///<summary>A part of a table isn't a table, nor is a part of a block of code one.</summary>
   static bool IsCopiedAsAWhole(RenderedBlock block) => block is TableCell or CodeBlock;

   ///<summary>The first line is without a prefix already, since no block's source starts with one.</summary>
   static string WithoutPrefixesOf(BlockContainers containers, string markdown) =>
      string.Join('\n', markdown.Split('\n').Select((line, number) => number == 0 ? line : line[containers.EndOfTheirPrefixes(line, 0)..]));
}
