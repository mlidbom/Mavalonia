using System.Collections.Concurrent;
using Markdig;
using Markdig.Extensions.EmphasisExtras;
using Markdig.Extensions.Tables;
using Markdig.Parsers;
using Markdig.Parsers.Inlines;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>Has Markdig parse markdown, with the markup that we render.</summary>
static class MarkdigParser
{
   ///<summary>How deep inlines may be, the blocks that they are inside counted too. Markdig itself can't write what is much deeper as HTML.</summary>
   const int Deepest = 100;

   static readonly ConcurrentDictionary<MarkdownDialect, MarkdownPipeline> Pipelines = [];

   internal static MarkdownPipeline PipelineFor(MarkdownDialect dialect) => Pipelines.GetOrAdd(dialect.WithoutObjectsAndVisualizations, PipelineOf); // The images, links and diagrams change as they're loaded and drawn, and as the caret moves, and Markdig parses them all the same.

   static MarkdownPipeline PipelineOf(MarkdownDialect dialect)
   {
      var builder = dialect.IsForReading ? PipelineOfWhatIsOnlyRead() : PipelineWithoutTheMarkupThatPeopleTypeWithoutMeaningTo();
      if(dialect.ReadsFrontMatter) builder.UseYamlFrontMatter();
      if(dialect.IncludesCode) builder.BlockParsers.Insert(0, new CodeInclusionParser());

      return builder.Build();
   }

   ///<summary>Null when blocks or inlines are inside one another deeper than they can be read, which nobody writes: hundreds deep.</summary>
   internal static MarkdownDocument? Parse(string markdown, MarkdownDialect dialect)
   {
      if(ParseUnlessBlocksAreTooDeep(markdown, PipelineFor(dialect)) is not {} document) return null;

      var leaves = document.Descendants<LeafBlock>().ToList();
      foreach(var leaf in leaves) leaf.Inline?.TakeWhatFollowsDelimitersOutOfThem();
      foreach(var cell in document.Descendants<TableCell>())
      {
         cell.TakeTheBackslashOutOfEscapedPipesInCode();
         cell.TakeTheBackslashOutOfEscapedPipesAfterPaths();
         cell.PutBackTheWhiteSpaceInsideLinks(markdown);
      }

      if(leaves.Any(IsTooDeep)) return null;

      foreach(var link in document.Descendants<LinkInline>().ToList())
      {
         link.TakeAnEmptyLabelAway();
         link.ReadAPathOnWindowsAsWritten(markdown);
      }

      return document;
   }

   static bool IsTooDeep(LeafBlock leaf) => leaf.Inline?.AreInsideOneAnotherDeeperThan(Deepest - DepthOf(leaf)) == true;

   static int DepthOf(Block block) => block.Parent is {} parent ? DepthOf(parent) + 1 : 0;

   static MarkdownDocument? ParseUnlessBlocksAreTooDeep(string markdown, MarkdownPipeline pipeline)
   {
      try
      {
         return Markdig.Markdown.Parse(markdown, pipeline);
      }
      catch(ArgumentException limitExceeded) when(limitExceeded.Message.Contains("depth limit", StringComparison.Ordinal)) // Markdig has no other way to tell.
      {
         return null;
      }
   }

   ///<param name="boxes">Reads the boxes of tasks, in place of the parser that Markdig adds where there is none of its kind.</param>
   static MarkdownPipelineBuilder PipelineOfAllDialects(BoxOfATaskParser boxes)
   {
      var builder = new MarkdownPipelineBuilder().UsePreciseSourceLocation()
                                                 .UsePipeTables()
                                                 .UseEmphasisExtras(EmphasisExtraOptions.Strikethrough)
                                                 .UseTaskLists();
      builder.InlineParsers.Insert(0, new SeparatorsOfPathsParser());
      builder.InlineParsers.Insert(1, new DelimitersAfterPathsParser());
      builder.InlineParsers.InsertBefore<LinkInlineParser>(boxes);

      return builder;
   }

   static MarkdownPipelineBuilder PipelineOfWhatIsOnlyRead() => PipelineOfAllDialects(new BoxOfATaskParser(mayEndALine: true)).UseAutoLinks().UseAlertBlocks();

   static MarkdownPipelineBuilder PipelineWithoutTheMarkupThatPeopleTypeWithoutMeaningTo()
   {
      var builder = PipelineOfAllDialects(new BoxOfATaskParser(mayEndALine: false));
      builder.BlockParsers.Find<ParagraphBlockParser>()!.ParseSetextHeadings = false; // Typing a dash to start a list under a line would turn that line into a heading.
      builder.BlockParsers.TryRemove<IndentedCodeBlockParser>(); // Typing spaces at the start of a line would turn it into code.

      return builder;
   }
}
