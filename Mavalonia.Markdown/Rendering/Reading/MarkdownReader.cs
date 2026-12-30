using System.Globalization;
using Markdig.Extensions.Alerts;
using Markdig.Extensions.TaskLists;
using Markdig.Extensions.Yaml;
using Markdig.Helpers;
using Markdig.Syntax;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;
using MarkdigCodeBlock = Markdig.Syntax.CodeBlock;
using MarkdigTable = Markdig.Extensions.Tables.Table;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>Reads a markdown text into the blocks it is rendered as.</summary>
class MarkdownReader
{
   readonly string _markdown;
   readonly MarkdownDialect _dialect;
   readonly List<RenderedBlock> _blocks = [];

   ///<summary>Those of <see cref="_blocks"/> that aren't shown, such as comments, where the text is only read.</summary>
   readonly HashSet<RenderedBlock> _hidden = [];

   ///<summary>Those of <see cref="_blocks"/> that are tables whose cells can't be told apart.</summary>
   readonly List<SourceBlock> _tablesShownAsSource = [];

   bool _isTheSourceOfATableUnknown;

   MarkdownReader(string markdown, MarkdownDialect dialect)
   {
      _markdown = markdown;
      _dialect = dialect;
   }

   internal static IReadOnlyList<RenderedBlock> Read(string markdown, MarkdownDialect dialect)
   {
      var markdownToShow = markdown.Replace('\0', CharHelper.ReplacementChar); // Markdig does that too, and then reads the replacement.
      var blocks = dialect == MarkdownDialect.PlainText ? ReadPlainText(markdownToShow) : new MarkdownReader(markdownToShow, dialect).ReadBlocks();

      return blocks.Count > 0 ? dialect.Visualizations.ShownIn(blocks) : [Paragraph.EmptyAt(0, BlockContainers.None)];
   }

   static IReadOnlyList<RenderedBlock> ReadPlainText(string text)
   {
      var lines = text.StartsOfLinesFrom(0).Select(it => new SourceRange(it, text.EndOfLineAt(it)));
      return text.Length == 0 ? [] : [new Paragraph(BlockContainers.None, TextOfLines.Read(text, [..lines], TextFormatting.None))];
   }

   ///<summary>The blocks that are shown, with the empty paragraphs that are shown with them: where the text is written, wherever a person can write;<br/>
   /// where it is only read, those that were written between the blocks.</summary>
   IReadOnlyList<RenderedBlock> ReadBlocks()
   {
      var blocks = ReadAllBlocks();
      return IsForReading ? ShownWithTheEmptyParagraphsBetweenThem(blocks) : new EmptyParagraphs(_markdown).AddedBeforeBetweenAndAfter(blocks);
   }

   ///<summary>The blocks, those that aren't shown too.</summary>
   IReadOnlyList<RenderedBlock> ReadAllBlocks()
   {
      if(MarkdigParser.Parse(_markdown, _dialect) is not {} document) return [AllAsSource];

      ReadBlocksIn(document, PlaceOfBlocks.OutsideAllContainers);
      return BlocksWhoseSourceIsKnown();
   }

   ///<summary>The blocks that are shown, with the empty paragraphs between them that were shown where the text was written.</summary>
   ///<remarks>Where the text is written, a block that isn't shown here is shown as its source. So the empty paragraphs are those around it there, and it is left out after.</remarks>
   IReadOnlyList<RenderedBlock> ShownWithTheEmptyParagraphsBetweenThem(IReadOnlyList<RenderedBlock> blocks)
   {
      var fromTheFirstShownToTheLast = blocks.SkipWhile(IsHidden).Reverse().SkipWhile(IsHidden).Reverse().ToList();
      return [..new EmptyParagraphs(_markdown).AddedBetween(fromTheFirstShownToTheLast).Where(it => !IsHidden(it))];
   }

   bool IsHidden(RenderedBlock block) => _hidden.Contains(block);

   bool IsForReading => _dialect.IsForReading;

   ///<summary>The blocks from the first to the last, or, when the source of one isn't known, all of the markdown as source.</summary>
   ///<remarks>
   /// Of rare markdown, such as a link that goes on into the next row of a table, Markdig says the wrong source.<br/>
   /// To edit that would change something else than what is shown.
   /// </remarks>
   IReadOnlyList<RenderedBlock> BlocksWhoseSourceIsKnown()
   {
      var blocks = _blocks.Where(it => !IsPartOfATableShownAsSource(it)).OrderBy(it => it.Text.Source.Start).ToList();
      return !_isTheSourceOfATableUnknown && IsSourceKnownOf(blocks) ? blocks : [AllAsSource];
   }

   ///<summary>Whether it's what is between two lines of a row that goes on in the next line, which Markdig says is a paragraph beside the table.</summary>
   bool IsPartOfATableShownAsSource(RenderedBlock block) =>
      _tablesShownAsSource.Any(it => it != block && it.Source.Start <= block.Text.Source.Start && block.Text.Source.End <= it.Source.End);

   static bool IsSourceKnownOf(IReadOnlyList<RenderedBlock> blocks) =>
      blocks.All(it => it.Text.IsOfCharsInOrder) && blocks.Zip(blocks.Skip(1)).All(it => it.First.Text.Source.End <= it.Second.Text.Source.Start);

   void ReadBlocksIn(ContainerBlock blocks, PlaceOfBlocks place)
   {
      foreach(var block in blocks) Read(block, place);
   }

   void Read(Block block, PlaceOfBlocks place)
   {
      switch(block)
      {
         case HtmlBlock html when IsForReading && html.IsNothingButComments: Hide(html, place.Containers); break;
         case LinkReferenceDefinitionGroup definitions when IsForReading: foreach(var definition in definitions) Hide(definition, place.Containers); break;
         case AlertBlock alert: ReadAlert(alert, place); break;
         case QuoteBlock quote: ReadQuote(quote, place); break;
         case ListBlock list: ReadList(list, place); break;
         case MarkdigTable table: ReadTable(table, place.Containers); break;
         case HeadingBlock heading: ReadHeading(heading, place.Containers); break;
         case ParagraphBlock paragraph: ReadParagraph(paragraph, place.Containers); break;
         case YamlFrontMatterBlock frontMatter: _blocks.Add(FrontMatterReader.Read(_markdown, frontMatter)); break;
         case FencedCodeBlock code: _blocks.Add(new FencedCodeReader(_markdown, place.Containers).Read(code)); break;
         case MarkdigCodeBlock code: _blocks.Add(new IndentedCodeReader(_markdown, place).Read(code)); break;
         case MarkdigCodeInclusion line: _blocks.Add(new CodeInclusionLine(place.Containers, ReaderOfText(place.Containers).ReadAsSource(RangeOf(line)), line.Inclusion)); break;
         case ThematicBreakBlock thematicBreak: _blocks.Add(new ThematicBreak(place.Containers, RangeOf(thematicBreak))); break;
         case LeafBlock leaf: _blocks.Add(AsSource(RangeOf(leaf), place.Containers)); break;
         case ContainerBlock container: ReadBlocksIn(container, place); break;
      }
   }

   ///<summary>Reads <paramref name="block"/> as a block that isn't shown, as the source that it is shown as where the text is written.</summary>
   void Hide(Block block, BlockContainers containers)
   {
      var source = AsSource(RangeOf(block), containers);
      _blocks.Add(source);
      _hidden.Add(source);
   }

   static SourceRange RangeOf(MarkdownObject it) => new(it.Span.Start, it.Span.End + 1);

   SourceBlock AllAsSource => AsSource(new SourceRange(0, _markdown.Length), BlockContainers.None);

   SourceBlock AsSource(SourceRange range, BlockContainers containers) => new(containers, ReaderOfText(containers).ReadAsSource(range));

   TextReader ReaderOfText(BlockContainers containers, int shift = 0, int start = 0) => new(_markdown, containers, shift, start) { Dialect = _dialect };

   void ReadQuote(QuoteBlock quote, PlaceOfBlocks place)
   {
      var inTheQuote = place.In(new Quote(), _markdown.ColumnAt(EndOfTheQuoteMark()));

      if(quote.Count == 0)
         _blocks.Add(Paragraph.EmptyAt(_markdown.EndOfLineAt(Math.Min(quote.Span.End + 1, _markdown.Length)), inTheQuote.Containers));
      else
         ReadBlocksIn(quote, inTheQuote);

      int EndOfTheQuoteMark() => new Quote().EndOfItsPrefix(_markdown, quote.Span.Start) ?? quote.Span.Start;
   }

   void ReadAlert(AlertBlock alert, PlaceOfBlocks place)
   {
      var reader = new AlertReader(_markdown, alert);
      var inTheAlert = place.In(reader.Container, _markdown.ColumnAt(reader.EndOfTheQuoteMark));

      _blocks.Add(reader.ReadTitle(inTheAlert.Containers));
      ReadBlocksIn(alert, inTheAlert);
   }

   void ReadList(ListBlock list, PlaceOfBlocks place)
   {
      var numberOfTheFirst = list.IsOrdered ? int.Parse(list.OrderedStart!, CultureInfo.InvariantCulture) : (int?)null;

      foreach(var (index, item) in list.Cast<ListItemBlock>().Index()) ReadItem(item, numberOfTheFirst + index, place);
   }

   //bug: Markdig ends an item whose marker is alone on its line at the first blank line in it, also after a list: the b of "- \n  - a\n\n    b" is in no item. CommonMark ends it only at a blank line right after the marker.
   //   So a list in an empty item is shown wrong once there's a blank line in it, as before an empty item: BlankLinesBeforeEmptyItems. Markdig's ListBlockParser would have to be replaced or corrected.
   void ReadItem(ListItemBlock item, int? number, PlaceOfBlocks place)
   {
      var reader = new ListItemReader(_markdown, item, number, place, () => ReaderOfText(place.Containers));

      if(item.Count == 0)
      {
         _blocks.Add(reader.ReadEmpty());
         return;
      }

      var placeOfItsBlocks = reader.PlaceOfItsBlocks;
      if(reader.HasAnEmptyLineBeforeAList) _blocks.Add(reader.ReadTheEmptyLine(placeOfItsBlocks.Containers));
      ReadBlocksIn(item, placeOfItsBlocks);
   }

   void ReadTable(MarkdigTable table, BlockContainers containers)
   {
      if(new TableReader(_markdown, containers, table, () => ReaderOfText(containers)).Read() is {} blocks)
      {
         _blocks.AddRange(blocks);
         _tablesShownAsSource.AddRange(blocks.OfType<SourceBlock>());
      }
      else
         _isTheSourceOfATableUnknown = true;
   }

   void ReadHeading(HeadingBlock heading, BlockContainers containers)
   {
      if(heading.IsSetext) ReadUnderlinedHeading(heading, containers);
      else ReadMarkedHeading(heading, containers);
   }

   void ReadUnderlinedHeading(HeadingBlock heading, BlockContainers containers)
   {
      if(ReaderOfText(containers).Read(heading.Inline) is {} text) _blocks.Add(new Heading(containers, text, RangeOf(heading), heading.Level));
   }

   void ReadMarkedHeading(HeadingBlock heading, BlockContainers containers)
   {
      var endOfMarks = heading.Span.Start + heading.Level;

      if(_markdown.SkipSpaces(endOfMarks) == endOfMarks)
         _blocks.Add(new Paragraph(containers, ReaderOfText(containers).ReadAsText(RangeOf(heading)))); // So far, it may be the start of anything, such as of #5.
      else
         _blocks.Add(new Heading(containers,
                                 ReaderOfText(containers, ShiftOfTheText()).Read(heading.Inline) ?? RenderedText.EmptyAt(endOfMarks + 1),
                                 new SourceRange(heading.Span.Start, _markdown.EndOfLineAt(heading.Span.Start)),
                                 heading.Level));

      // Markdig doesn't count a tab that the text starts with.
      int ShiftOfTheText()
      {
         var startOfText = _markdown.SkipSpaces(endOfMarks);
         return _markdown[endOfMarks..startOfText].Contains('\t', StringComparison.Ordinal) && heading.Inline?.FirstChild is {} first ? startOfText - first.Span.Start : 0;
      }
   }

   ///<summary>Markdig leaves the tabs after the last cells of rows in a paragraph of its own. No other paragraph is only white space, unless that is written as entities.</summary>
   void ReadParagraph(ParagraphBlock paragraph, BlockContainers containers)
   {
      if(paragraph.Inline?.FirstChild is TaskList box && !IsForReading) ReadTask(box, containers);
      else if(ReaderOfText(containers).Read(paragraph.Inline) is {} text && !text.Chars.All(IsWrittenAsSpaceOrTab)) _blocks.Add(new Paragraph(containers, text));
   }

   void ReadTask(TaskList box, BlockContainers containers)
   {
      var (startOfTheBox, endOfTheBox) = RangeOf(box);
      var startOfText = _markdown.SkipSpaces(endOfTheBox);
      var text = ReaderOfText(containers, start: startOfText).Read(box.Parent) ?? RenderedText.EmptyAt(startOfText);

      _blocks.Add(new TaskParagraph(containers, text, new SourceRange(startOfTheBox, text.Source.End), box.Checked));
   }

   bool IsWrittenAsSpaceOrTab(RenderedChar it) => it.Source.Length == 1 && _markdown[it.Source.Start] is ' ' or '\t';
}
