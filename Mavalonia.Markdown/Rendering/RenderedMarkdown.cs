using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Reading;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering;

///<summary>What a markdown text is shown as when it's rendered.</summary>
public class RenderedMarkdown
{
   RenderedMarkdown(string source, MarkdownDialect dialect, IReadOnlyList<RenderedBlock> blocks)
   {
      Source = source;
      Dialect = dialect;
      Blocks = blocks;
   }

   public static RenderedMarkdown Of(string markdown) => Of(markdown, MarkdownDialect.ForEditing);
   public static RenderedMarkdown Of(string markdown, MarkdownDialect dialect) => new(markdown, dialect, MarkdownReader.Read(markdown, dialect));

   ///<summary>What its lines include, as far as those are shown rather than the code.</summary>
   internal IEnumerable<CodeInclusion> CodeInclusions => Blocks.OfType<CodeInclusionLine>().Select(it => it.Inclusion);

   ///<summary>The images and the links that are written in it, those too that are shown as they're written.</summary>
   internal IReadOnlyList<InlineObject> Objects => field ??= [..Blocks.SelectMany(it => it.Text.Objects)];

   ///<summary>The same markdown, with <paramref name="shown"/> as the objects that are shown. The blocks are read anew only when those are others than before.</summary>
   internal RenderedMarkdown WithObjects(ShownObjects shown)
   {
      var dialect = Dialect.WithObjects(shown);
      return Objects.All(it => shown.Include(it) == Dialect.Objects.Include(it)) ? new RenderedMarkdown(Source, dialect, Blocks) : Of(Source, dialect);
   }

   ///<summary>The same markdown, with <paramref name="shown"/> as the visualizations of code that are shown. The blocks are the same when those are the same as before.</summary>
   internal RenderedMarkdown WithVisualizations(ShownVisualizations shown) => new(Source, Dialect.WithVisualizations(shown), shown.ShownIn(Blocks));

   ///<summary>The same markdown, shown as <paramref name="blocks"/> instead of as its own.</summary>
   internal RenderedMarkdown With(IReadOnlyList<RenderedBlock> blocks) => new(Source, Dialect, blocks);

   ///<summary>The markdown.</summary>
   public string Source { get; }

   internal MarkdownDialect Dialect { get; }

   ///<summary>The blocks from the first to the last. There is always at least one: an empty markdown text is rendered as an empty paragraph.</summary>
   public IReadOnlyList<RenderedBlock> Blocks { get; }

   ///<summary>All the text that is shown, from the first block to the last.</summary>
   internal string Text => TextOf(Blocks);

   internal static string TextOf(IEnumerable<RenderedBlock> blocks) => string.Concat(blocks.Select(it => it.Text.Value));

   ///<summary>All the text that is shown, in one.</summary>
   public PlainText PlainText => field ??= new PlainText(Blocks);

   public RenderedPosition Start => RenderedPosition.AtTheStartOf(Blocks[0]);
   public RenderedPosition End => RenderedPosition.AtTheEndOf(Blocks[^1]);

   ///<summary>The position that a caret at <paramref name="offset"/> is shown at: where nothing is shown of the markdown there, the nearest before it.</summary>
   internal RenderedPosition PositionAt(int offset)
   {
      var block = Blocks.LastOrDefault(it => it.Text.Source.Start <= offset) ?? Blocks[0];
      return new RenderedPosition(block, block.Text.IndexAt(offset));
   }

   ///<summary>The offset nearest to <paramref name="offset"/> at which text can be typed: not inside what is shown as one char, nor outside the text of all blocks.</summary>
   internal int OffsetWhereTextCanBeTyped(int offset)
   {
      var position = PositionAt(offset);
      var text = position.Block.Text;
      if(!text.Source.Touches(offset)) return position.Offset;

      return position.IsAtTheEndOfItsBlock ? offset : Math.Min(offset, text.Chars[position.Index].Source.Start);
   }

   ///<summary>As <see cref="OffsetWhereTextCanBeTyped"/>, but where nothing is shown before <paramref name="offset"/> on its line, it's the start of the text after it there, if any: such as from the marker of a list item, or the box of a task, to the text of that item, and not to the text above it.</summary>
   internal int OffsetWhereTextOnItsLineCanBeTyped(int offset)
   {
      var line = new SourceRange(Source.StartOfLineAt(offset), Source.EndOfLineAt(offset));
      var firstTextOnTheLine = Blocks.FirstOrDefault(it => it.Text.Source.Start <= line.End && it.Text.Source.End >= line.Start)?.Text.Source;
      return firstTextOnTheLine is {} text && text.Start > offset ? text.Start : OffsetWhereTextCanBeTyped(offset);
   }

   ///<summary>Where the caret goes when a person who reads this clicks at <paramref name="clicked"/> to write there: where the same click in an editor of this markdown puts it.</summary>
   ///<remarks>After a link that the application draws, that's after all of its markup, where <see cref="RenderedPosition.Offset"/> is still in its text.</remarks>
   internal int OffsetToWriteAt(RenderedPosition clicked)
   {
      var position = clicked with { Index = clicked.Block.Text.IndexToWriteAt(clicked.Index) };
      if(position.IsAtTheEndOfItsBlock && EndsWithSpacesThatOnlyAnEditorShows(position.Block)) return Source.EndOfLineAt(position.Block.Text.Source.End);

      return position.CharBefore?.Formatting.InlineObject?.Markup.End ?? position.Offset;
   }

   ///<summary>Whether there are spaces after the text of <paramref name="block"/>, up to the end of its line. Where text is only read, they aren't shown. An editor shows them too, but for those in a table.</summary>
   bool EndsWithSpacesThatOnlyAnEditorShows(RenderedBlock block)
   {
      var endOfTheText = block.Text.Source.End;
      var endOfTheSpaces = Source.SkipSpaces(endOfTheText);
      return block is not TableCell && endOfTheSpaces > endOfTheText && endOfTheSpaces == Source.EndOfLineAt(endOfTheText);
   }

   ///<summary>The code that is shown as its visualization, such as a diagram, and that <paramref name="offset"/> is inside, where no caret can be. Null when it's inside none.</summary>
   internal SourceRange? CodeOfTheVisualizationAround(int offset) => PositionAt(offset).Block is VisualizedCodeBlock { Text.Source: var code } && code.Start < offset && offset < code.End ? code : null;

   ///<summary>Whether a caret at <paramref name="offset"/> is shown on the line that it's on in the markdown. A blank line that only separates two blocks isn't shown: a caret on it is shown at the end of the block before it.</summary>
   internal bool IsOnALineThatIsShown(int offset)
   {
      var shownAt = PositionAt(offset).Offset;
      return Source.StartOfLineAt(shownAt) == Source.StartOfLineAt(offset);
   }

   ///<summary>As <see cref="OffsetWhereTextCanBeTyped"/>, but an offset with only spaces between it and what is shown before it on its line stays: they are shown once text is typed there. See <c>Caret.SpacesBeforeItThatAreNotShown</c> of Mavalonia.Markdown.Editing.</summary>
   internal int OffsetWhereTypingCanContinue(int offset)
   {
      var shownAt = PositionAt(offset).Offset;
      return shownAt <= offset && Source.AsSpan(shownAt..offset).IsWhiteSpaceWithoutLineBreak() ? offset : OffsetWhereTextCanBeTyped(offset);
   }

   ///<summary>The offset at which the text of a line starts that only white space separates from <paramref name="offset"/>, which isn't shown there. <paramref name="offset"/> where there is no such line.</summary>
   internal int SkipWhiteSpaceToTheStartOfALine(int offset)
   {
      var offsetsInTheWhiteSpace = Enumerable.Range(offset, Source.SkipSpaces(offset) - offset + 1);
      return offsetsInTheWhiteSpace.Where(IsTheStartOfALine).Append(offset).First();

      bool IsTheStartOfALine(int it) => PositionAt(it) is { TextBeforeItOnItsLine: "" } position && position.Offset == it;
   }

   ///<summary>The offset at which the text of the task starts whose box is written at <paramref name="offset"/>: no caret can be in a box. <paramref name="offset"/> where there is no box.</summary>
   internal int SkipTheBoxOfATask(int offset) => Blocks.OfType<TaskParagraph>().FirstOrDefault(it => it.Marks.Contains(offset))?.Text.Source.Start ?? offset;

   ///<summary>
   /// The parts of the blocks that show the markdown of <paramref name="range"/>: in each block that it reaches into, from the first char that doesn't stand for markdown before it,<br/>
   /// up to the first that doesn't stand for markdown inside it, as far as there is any char there.
   ///</summary>
   ///<remarks>It looks at the blocks that <paramref name="range"/> reaches into alone, so finding the parts of thousands of ranges, such as of what a search has found, is quick in a long text too.</remarks>
   internal IEnumerable<PartOfABlock> PartsShowing(SourceRange range) => BlocksReachedBy(range).Select(it => PartShowing(range, it)).Where(it => it.Start < it.End);

   static PartOfABlock PartShowing(SourceRange range, RenderedBlock block) => new(block, block.Text.IndexAt(range.Start), block.Text.IndexAt(range.End));

   IEnumerable<RenderedBlock> BlocksReachedBy(SourceRange range)
   {
      for(var number = NumberOfTheFirstBlockEndingAtOrAfter(range.Start); number < Blocks.Count && Blocks[number].Text.Source.Start <= range.End; number++) yield return Blocks[number];
   }

   ///<summary>Where a highlight over <paramref name="range"/> is shown: as <see cref="PartsShowing"/>, but over all of a diagram when it's over any of what describes that, so that a person who searches sees that something is found there.</summary>
   internal IEnumerable<PartOfABlock> PartsToHighlight(SourceRange range) =>
      BlocksReachedBy(range).Select(it => it switch
      {
         DiagramBlock when it.Text.Source.Overlaps(range) => PartOfABlock.AllOf(it),
         DiffBlock diff => PartShowing(range, diff.Code) with { Block = diff },
         _ => PartShowing(range, it)
      }).Where(it => it.Start < it.End);

   ///<summary>Where a link over <paramref name="range"/> is shown: as <see cref="PartsShowing"/>, but not over a diagram, in which the code isn't seen.</summary>
   internal IEnumerable<PartOfABlock> PartsToLink(SourceRange range) => PartsToHighlight(range).Where(it => it.Block is not DiagramBlock);

   ///<summary>The number of the first block whose text ends at <paramref name="offset"/> or after it: <see cref="Blocks"/>' count when none does.</summary>
   int NumberOfTheFirstBlockEndingAtOrAfter(int offset) => Blocks.BinarySearchForTheFirst(it => it.Text.Source.End >= offset); // The blocks are in the order of the markdown.

   ///<summary>The link that is written at <paramref name="offset"/>: its label, or the markup around that. Null when none is.</summary>
   internal Link? LinkWrittenAt(int offset) => Blocks.FirstOrDefault(it => it.Text.Source.Contains(offset))?.Text.LinkWrittenAt(offset);

   ///<summary>What the line at <paramref name="offset"/> includes from a file. Null when it isn't a line that does.</summary>
   internal CodeInclusion? CodeInclusionAt(int offset) => Blocks.OfType<CodeInclusionLine>().FirstOrDefault(it => it.Source.Contains(offset))?.Inclusion;

   ///<summary>The code whose opening fence, or the language that this says, is at <paramref name="offset"/>. Null when none is.</summary>
   internal CodeBlock? CodeWithItsOpeningFenceAt(int offset) => Blocks.OfType<CodeBlock>().FirstOrDefault(it => it.EndOfTheOpeningFence is {} endOfTheFence && new SourceRange(it.Source.Start, Source.EndOfLineAt(endOfTheFence)).Touches(offset));

   internal PositionByNumbers NumbersOf(RenderedPosition position) => new(NumberOf(position.Block), position.Index);

   ///<summary>The position that <paramref name="numbers"/> say, or the nearest there is.</summary>
   internal RenderedPosition PositionNearestTo(PositionByNumbers numbers)
   {
      if(numbers.BlockNumber >= Blocks.Count) return End;

      var block = Blocks[numbers.BlockNumber];
      return new RenderedPosition(block, Math.Min(numbers.Index, block.Text.Length));
   }

   internal RenderedBlock? BlockBefore(RenderedBlock block) => NumberOf(block) is var number and > 0 ? Blocks[number - 1] : null;
   internal RenderedBlock? BlockAfter(RenderedBlock block) => NumberOf(block) + 1 is var number && number < Blocks.Count ? Blocks[number] : null;

   ///<summary>Whether <paramref name="block"/> is the first of the blocks inside <paramref name="container"/>.</summary>
   internal bool IsTheFirstBlockInside(BlockContainer container, RenderedBlock block) => BlockBefore(block)?.IsInside(container) != true;

   ///<summary>The last of the blocks inside <paramref name="container"/>, which must be one of a block here.</summary>
   internal RenderedBlock LastBlockInside(BlockContainer container) => Blocks.Last(it => it.IsInside(container));

   ///<summary>Whether <paramref name="block"/> is the first block of the innermost list item that it's in: the one on the line with the item's marker.</summary>
   internal bool StartsAListItem(RenderedBlock block) => block.Containers.Innermost is ListItem item && IsTheFirstBlockInside(item, block);

   ///<summary>The first block of the innermost list item that <paramref name="block"/> is in, when that item is a task. Null when it isn't, and when <paramref name="block"/> is in none.</summary>
   internal TaskParagraph? TaskAround(RenderedBlock block) =>
      block.Containers.OutermostFirst.OfType<ListItem>().LastOrDefault() is {} item && Blocks.First(it => it.IsInside(item)) is TaskParagraph task && task.Containers.Innermost == item ? task : null;

   ///<summary>The item before the one that <paramref name="block"/> starts, in the same list. Null when that is the first of its list.</summary>
   internal ListItem? ItemBeforeTheOneStartedBy(RenderedBlock block)
   {
      var containersOfTheList = block.Containers.WithoutTheInnermost;
      return BlockBefore(block)?.Containers is {} before
          && before.SharedWith(containersOfTheList).Count == containersOfTheList.Count
          && before.OutermostFirst.ElementAtOrDefault(containersOfTheList.Count) is ListItem item
          && item.LooksLike(block.Containers.Innermost!)
                ? item
                : null;
   }

   ///<summary>Whether <paramref name="other"/> is shown the same: as the same kinds of blocks with the same text, inside the same kinds of containers.</summary>
   internal bool LooksLike(RenderedMarkdown other) => Blocks.Count == other.Blocks.Count && Blocks.Zip(other.Blocks).All(it => it.First.LooksLike(it.Second));

   ///<summary>
   /// Where the line that <paramref name="block"/> starts on begins to be its own: after the prefixes of the containers that it's in, and before any spaces that it's indented by.<br/>
   /// A fence may be, and the lines of its code are then indented by as many.
   ///</summary>
   internal int StartOfTheIndentationOf(RenderedBlock block)
   {
      var endOfThePrefixes = block.Containers.EndOfTheirPrefixes(Source, Source.StartOfLineAt(block.Source.Start));
      return Source.AsSpan(endOfThePrefixes..block.Source.Start).IsWhiteSpaceWithoutLineBreak() ? endOfThePrefixes : block.Source.Start;
   }

   ///<summary>What the fence that <paramref name="code"/> starts with says: the language, and what follows it, as in <c>mermaid title="x"</c>.</summary>
   internal string WhatTheFenceSaysOf(CodeBlock code) => code.EndOfTheOpeningFence is {} endOfTheFence ? Source[endOfTheFence..Source.EndOfLineAt(endOfTheFence)] : code.Language;

   ///<summary>Whether there is no line between <paramref name="block"/> and the block after it.</summary>
   internal bool IsFollowedByABlockOnTheNextLine(RenderedBlock block) => BlockAfter(block) is {} next && Source.StartOfLineAfter(block.Source.End) == Source.StartOfLineAt(next.Source.Start);

   ///<summary>Whether the block after <paramref name="block"/> starts on the line that this ends on, as a table does after text that ends with a line break.</summary>
   internal bool IsFollowedByABlockOnTheSameLine(RenderedBlock block) => BlockAfter(block) is {} next && Source.StartOfLineAt(block.Source.End) == Source.StartOfLineAt(next.Source.Start);

   ///<summary>The block that ends on the line before the one that <paramref name="block"/> starts on. Null when there is none.</summary>
   internal RenderedBlock? BlockOnTheLineBefore(RenderedBlock block) => BlockBefore(block) is {} previous && IsFollowedByABlockOnTheNextLine(previous) ? previous : null;

   internal int NumberOf(RenderedBlock block) => Enumerable.Range(0, Blocks.Count).First(it => Blocks[it] == block);
}
