using System.Text.RegularExpressions;
using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Edits.Tabs;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Edits;

///<summary>Some blocks of a document as a document of their own, in which an edit of them is worked out.</summary>
///<remarks>
/// To find out which change is right, an edit tries many, and renders what comes of each. In a long document, each rendering takes as long as many of such a part.<br/>
/// What is elsewhere in the document can change how a block is read. So a part is only used when its blocks are read in it as in the document, and the change only when the document is shown as it says after it.
///</remarks>
partial class PartOfADocument
{
   ///<summary>How many blocks are around those that are edited on each side, where nothing keeps them together with others: an edit looks at those before and after it.</summary>
   const int CountOfNeighbours = 2;

   readonly RenderedMarkdown _document;
   readonly int _numberOfTheFirstBlock;
   readonly int _countOfBlocks;
   readonly SourceRange _range;
   readonly RenderedMarkdown _original;

   ///<summary>Null when no line of the part is indented with a tab.</summary>
   readonly ExpandedTabs? _tabs;

   ///<param name="document">The document.</param>
   ///<param name="numberOfTheFirstBlock">The number in the document of the first block of the part.</param>
   ///<param name="countOfBlocks">How many of the document's blocks the part is of.</param>
   ///<param name="range">Where those are in the document.</param>
   ///<param name="original">The part, as it's written in the document.</param>
   PartOfADocument(RenderedMarkdown document, int numberOfTheFirstBlock, int countOfBlocks, SourceRange range, RenderedMarkdown original)
   {
      _document = document;
      _numberOfTheFirstBlock = numberOfTheFirstBlock;
      _countOfBlocks = countOfBlocks;
      _range = range;
      _original = original;
      _tabs = ExpandedTabs.Of(original);
   }

   ///<summary>As <see cref="WorkOut{TChange}(RenderedMarkdown,RenderedBlock,RenderedBlock,Func{PartOfADocument,TChange})"/>, for an edit of <paramref name="range"/>, which is given the same range of the part.</summary>
   internal static TChange WorkOut<TChange>(RenderedRange range, Func<RenderedRange, TChange> edit) where TChange : SourceChange? =>
      WorkOut(range.Rendered, range.Start.Block, range.End.Block, part => edit(part.RangeOf(range)));

   ///<summary>The change to <paramref name="document"/> that <paramref name="edit"/> makes to the part of it with the blocks from <paramref name="first"/> to <paramref name="last"/>, and some around them. Where it can't be worked out in a part, the part is all of the document.</summary>
   ///<returns>Null when <paramref name="edit"/> returns null.</returns>
   internal static TChange WorkOut<TChange>(RenderedMarkdown document, RenderedBlock first, RenderedBlock last, Func<PartOfADocument, TChange> edit) where TChange : SourceChange?
   {
      if(Around(document, first, last) is not {} part) return WorkOutInAllOf(document, edit);

      var change = edit(part);
      return change is null ? change : (TChange?)part.InTheDocument(part.WithTabs(change)) ?? WorkOutInAllOf(document, edit);
   }

   static TChange WorkOutInAllOf<TChange>(RenderedMarkdown document, Func<PartOfADocument, TChange> edit) where TChange : SourceChange?
   {
      var all = AllOf(document);
      var change = edit(all);
      return change is null ? change : (TChange)all.WithTabs(change);
   }

   ///<summary>What the part is rendered as, with spaces in place of the tabs that its lines are indented with. The link definitions that its blocks refer to may come after them.</summary>
   internal RenderedMarkdown Rendered => _tabs?.Rendered ?? _original;

   SourceChange WithTabs(SourceChange change) => _tabs is null ? change : new ChangeWithTabs(_tabs, change).Change();

   internal Caret CaretAt(Caret inTheDocument)
   {
      var offset = inTheDocument.Offset - _range.Start;
      if(_tabs is null) return new Caret(Rendered, offset);

      var (caret, shownAt) = (new Caret(Rendered, _tabs.Expand(offset)), NumbersOf(inTheDocument.Position));
      return Rendered.NumbersOf(caret.Position) == shownAt ? caret : new Caret(Rendered, Rendered.PositionNearestTo(shownAt).Offset); // That at the start of code that starts inside a tab is before the tab.
   }

   internal RenderedRange RangeOf(RenderedRange inTheDocument) => new RangeByNumbers(NumbersOf(inTheDocument.Start), NumbersOf(inTheDocument.End)).In(Rendered);

   internal RenderedBlock BlockWithNumber(int numberInTheDocument) => Rendered.Blocks[numberInTheDocument - _numberOfTheFirstBlock];

   ///<summary><paramref name="formatting"/>, which is that of a char of the document, or of what is typed beside one, with the link of the part that is the same: chars are in one link only when that is the same object.</summary>
   internal TextFormatting FormattingOf(TextFormatting formatting)
   {
      if(formatting.Link is not {} link) return formatting;

      var chars = _document.Blocks.Skip(_numberOfTheFirstBlock).Take(_countOfBlocks).SelectMany(it => it.Text.Chars).Zip(Rendered.Blocks.SelectMany(it => it.Text.Chars));
      return formatting with { Link = chars.FirstOrDefault(it => it.First.Formatting.Link == link).Second.Formatting.Link ?? link };
   }

   PositionByNumbers NumbersOf(RenderedPosition inTheDocument)
   {
      var numbers = _document.NumbersOf(inTheDocument);
      return numbers with { BlockNumber = numbers.BlockNumber - _numberOfTheFirstBlock };
   }

   static PartOfADocument AllOf(RenderedMarkdown document) => new(document, 0, document.Blocks.Count, new SourceRange(0, document.Source.Length), document);

   ///<summary>Null when the part would be all of the document, or its blocks aren't read by themselves as in the document.</summary>
   static PartOfADocument? Around(RenderedMarkdown document, RenderedBlock first, RenderedBlock last)
   {
      var borders = new Borders(document, first);
      var (start, end) = (borders.Before(document.NumberOf(first), CountOfNeighbours), borders.After(document.NumberOf(last), CountOfNeighbours));
      if(start == 0 && end == document.Blocks.Count) return null;

      var range = new SourceRange(borders.StartOfTheLineOf(start), end == document.Blocks.Count ? document.Source.Length : borders.EndOfTheLineOf(end - 1));
      var part = new PartOfADocument(document, start, end - start, range, RenderedMarkdown.Of(range.In(document.Source) + LinkDefinitionsFor(document, range), DialectOf(document, range)));
      return part.IsReadAsInTheDocument() ? part : null;
   }

   ///<summary>Those elsewhere in <paramref name="document"/> that say where a link in <paramref name="range"/> can lead, as they're written there.</summary>
   static string LinkDefinitionsFor(RenderedMarkdown document, SourceRange range)
   {
      var source = range.In(document.Source);
      var definitions = document.Blocks.OfType<SourceBlock>()
                                .Where(it => it.Source.End <= range.Start || it.Source.Start >= range.End)
                                .Where(it => LabelOfALinkDefinition().Match(it.Text.Value) is { Success: true, Groups: [_, var label] } && source.Contains(label.Value, StringComparison.OrdinalIgnoreCase))
                                .Select(it => it.Text.Value.ReplaceLineEndings(document.Source.LineBreak));
      var separator = document.Source.LineBreak + document.Source.LineBreak;
      return string.Concat(definitions.Select(it => separator + it));
   }

   [GeneratedRegex(@"^\[([^\]]+)\]:")]
   private static partial Regex LabelOfALinkDefinition();

   ///<summary>That of the document, with what it says of places in it said of the same in the part. Front matter is only at the start of a document.</summary>
   static MarkdownDialect DialectOf(RenderedMarkdown document, SourceRange range)
   {
      var dialect = document.Dialect.AfterReplacing(new SourceRange(range.End, document.Source.Length), 0).AfterReplacing(new SourceRange(0, range.Start), 0);
      return range.Start == 0 ? dialect : dialect.WithoutFrontMatter;
   }

   bool IsReadAsInTheDocument() =>
      _original.Blocks.Count >= _countOfBlocks
   && _original.Blocks.Skip(_countOfBlocks).All(it => it is SourceBlock)
   && _original.Source.LineBreak == _document.Source.LineBreak
   && _document.Blocks.Skip(_numberOfTheFirstBlock).Zip(_original.Blocks).Take(_countOfBlocks).All(it => IsTheSame(it.First, it.Second));

   bool IsTheSame(RenderedBlock inTheDocument, RenderedBlock inThePart) =>
      inTheDocument.LooksLike(inThePart)
   && AreTheSame(inTheDocument.Source, inThePart.Source)
   && AreTheSame(inTheDocument.Text.Source, inThePart.Text.Source)
   && inTheDocument.Containers.OutermostFirst.Zip(inThePart.Containers.OutermostFirst).All(it => it.First.PrefixOfItsFirstLine == it.Second.PrefixOfItsFirstLine && (it.First as ListItem)?.Number == (it.Second as ListItem)?.Number);

   bool AreTheSame(SourceRange inTheDocument, SourceRange inThePart) => inTheDocument.Start - _range.Start == inThePart.Start && inTheDocument.End - _range.Start == inThePart.End;

   ///<summary><paramref name="change"/>, which is one of the part, as one of the document. Null when the document isn't shown after it as the part and the rest of it are.</summary>
   SourceChange? InTheDocument(SourceChange change)
   {
      if(change.Replaced.End > _range.Length) return null; // It changes a link definition that isn't there in the document.

      var inTheDocument = change.InTheDocument(_document, _range);
      return change.ChangesNothing || IsShownAsItSays() ? inTheDocument : null;

      bool IsShownAsItSays()
      {
         var countOfTheRest = _document.Blocks.Count - _countOfBlocks;
         var countOfThePart = change.After.Blocks.Count - (Rendered.Blocks.Count - _countOfBlocks);
         var blocks = inTheDocument.After.Blocks;
         return blocks.Count == countOfTheRest + countOfThePart
             && _document.Blocks.Take(_numberOfTheFirstBlock).Concat(change.After.Blocks.Take(countOfThePart)).Concat(_document.Blocks.Skip(_numberOfTheFirstBlock + _countOfBlocks)).Zip(blocks).All(it => it.First.LooksLike(it.Second));
      }
   }
}
