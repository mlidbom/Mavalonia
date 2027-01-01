using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Edits.NewBlocks;

///<summary>The text of the block that the caret is in, split in two there.</summary>
class TextSplit
{
   readonly Caret _caret;
   readonly RenderedMarkdown _rendered;
   readonly RenderedBlock _block;
   readonly FormattedText _text;
   readonly int _endOfFirst;
   readonly int _startOfSecond;

   internal TextSplit(Caret caret) : this(caret, FormattedText.Of(caret.Rendered, caret.Block)) {}

   ///<param name="caret">Where the text is split.</param>
   ///<param name="text">The text of the block, formatted as it's to be afterwards.</param>
   TextSplit(Caret caret, FormattedText text)
   {
      _caret = caret;
      _rendered = caret.Rendered;
      _block = caret.Block;
      _text = text;
      _endOfFirst = _block.Text.SkipLineBreaksBefore(caret.Index);
      _startOfSecond = _block.Text.SkipWhiteSpaceAfter(caret.Index);
   }

   internal FormattedText First => _text[.._endOfFirst];
   internal FormattedText Second => _text[_startOfSecond..];

   ///<summary>The same with no text bold, italic, struck through or code. Not all that is of the whole text can be of each of its two parts, such as code of a single space.</summary>
   internal TextSplit WithoutFormats => new(_caret, _text.Without(TextFormats.Bold | TextFormats.Italic | TextFormats.Strikethrough).Without(TextFormats.Code));

   ///<summary>The ways to put markdown between the two, the one that changes least first. The caret ends up <paramref name="caret"/> into the markdown.</summary>
   internal IEnumerable<SourceChange> With(string between, int caret) => [OnlyWith(between, caret), ..WithMarkupWrittenAnew(between, caret), ..WithTheRestOfTheBlockWrittenAnew(between, caret), ..WithTheWholeBlockWrittenAnew(between, caret)];

   ///<summary>Changes nothing else.</summary>
   SourceChange OnlyWith(string between, int caret)
   {
      var range = new SourceRange(_block.Text.EndOfSourceUpTo(_endOfFirst), _block.Text.StartOfSourceFrom(_startOfSecond));
      return SourceChange.Replace(_rendered, range, between).WithTheCaretAt(range.Start + caret);
   }

   ///<summary>Ends the markup that is split in the first, and starts it again in the second.</summary>
   IEnumerable<SourceChange> WithMarkupWrittenAnew(string between, int caret)
   {
      var end = _block.Text.EndOfMarkupThatTouches(_startOfSecond);
      return WrittenAnew(between, caret, StartOfMarkupThatIsSplit, end, _block.Text.EndOfSourceUpTo(end));
   }

   ///<summary>A heading may have marks after its text too, which mean nothing in another block.</summary>
   IEnumerable<SourceChange> WithTheRestOfTheBlockWrittenAnew(string between, int caret) => WrittenAnew(between, caret, StartOfMarkupThatIsSplit, _text.Length, _block.Source.End);

   ///<summary>The first may have to be written otherwise too, such as <c>\\\\server</c>, when it's split from the rest of a path.</summary>
   IEnumerable<SourceChange> WithTheWholeBlockWrittenAnew(string between, int caret) => WrittenAnew(between, caret, start: 0, _text.Length, _block.Source.End);

   ///<summary>Whether a backslash can be read otherwise in one of the two than in the whole: the token that is split has a <see cref="PathOnWindows"/>, or its second part has one by itself, or the first ends with a backslash.</summary>
   bool MayChangeABackslash => _caret.EmptyRange.TouchesATokenWithAPath || PathOnWindows.In(Second.MarkdownWithoutFormatting).Any() || First.Value.EndsWith('\\', StringComparison.Ordinal);

   int StartOfMarkupThatIsSplit => _block.Text.StartOfMarkupThatTouches(_endOfFirst);

   IEnumerable<SourceChange> WrittenAnew(string between, int caret, int start, int end, int endOfSource)
   {
      var range = new SourceRange(_block.Text.StartOfSourceFrom(start), endOfSource);

      return WaysToWrite(_text[start.._endOfFirst]).Zip(WaysToWrite(_text[_startOfSecond..end]))
                                                   .SelectMany(it => InlineMarkdownWriter.WaysToWrite(it.First).Zip(InlineMarkdownWriter.WaysToWrite(it.Second)))
                                                   .Select(it => SourceChange.Replace(_rendered, range, it.First + between + it.Second).WithTheCaretAt(range.Start + it.First.Length + caret));

      IEnumerable<FormattedText> WaysToWrite(FormattedText part) => MayChangeABackslash ? part.WaysToWriteElsewhere : [part];
   }
}
