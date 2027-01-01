using Mavalonia.Markdown.Editing.Looks;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Changes;

///<summary>Replaces what is shown in a range with other text. The blocks that the range starts and ends in become one.</summary>
///<remarks>
/// To replace only the source of the range is often wrong: taking the last letter out of <c>**b**</c> leaves <c>****</c>, and adding a space to <c>**b**</c> gives <c>**b **</c>, which isn't bold.<br/>
/// So it's tried first, and what comes of it is compared with how the result is to look. If it looks different, markup around the range is written anew, until it looks right.
/// </remarks>
partial class TextReplacement
{
   readonly RenderedMarkdown _rendered;
   readonly RenderedPosition _start;
   readonly RenderedPosition _end;
   readonly FormattedText _text;
   readonly int _endOfSpacesAfterTheRange;
   readonly FormattedText _textBefore;
   readonly FormattedText _textAfter;
   readonly FormattedText _textAfterwards;
   readonly IReadOnlyList<ExpectedLooks> _looksThatAreRight;

   internal TextReplacement(RenderedRange replaced, FormattedText text) : this(replaced, text, endOfSpacesAfterTheRange: replaced.End.Offset) {}

   ///<summary>Inserts <paramref name="text"/> at <paramref name="caret"/>, and with it the <see cref="Caret.SpacesBeforeItThatAreNotShown"/>, which are shown before it.</summary>
   internal TextReplacement(Caret caret, FormattedText text) :
      this(caret.EmptyRange, FormattedText.Typed(caret.SpacesBeforeItThatAreNotShown, TextFormatting.None).Followed(by: text), endOfSpacesAfterTheRange: caret.SpacesBeforeItThatAreNotShown.Length > 0 ? caret.Offset : caret.Position.Offset) {}

   ///<param name="replaced">What is replaced of what is shown.</param>
   ///<param name="text">What is shown there instead.</param>
   ///<param name="endOfSpacesAfterTheRange">The offset after the spaces after the range that aren't shown, and are replaced with it. That of the end of the range when there are none.</param>
   TextReplacement(RenderedRange replaced, FormattedText text, int endOfSpacesAfterTheRange) : this(replaced, text, endOfSpacesAfterTheRange, TextBefore(replaced), TextAfter(replaced)) {}

   ///<param name="replaced">What is replaced of what is shown.</param>
   ///<param name="text">What is shown there instead.</param>
   ///<param name="endOfSpacesAfterTheRange">The offset after the spaces after the range that aren't shown, and are replaced with it. That of the end of the range when there are none.</param>
   ///<param name="textBefore">The text before the range in its first block, formatted as it's to be afterwards.</param>
   ///<param name="textAfter">The text after the range in its last block, formatted as it's to be afterwards.</param>
   TextReplacement(RenderedRange replaced, FormattedText text, int endOfSpacesAfterTheRange, FormattedText textBefore, FormattedText textAfter)
   {
      (_rendered, _start, _end) = replaced;
      _text = text;
      _endOfSpacesAfterTheRange = endOfSpacesAfterTheRange;
      _textBefore = textBefore;
      _textAfter = textAfter;
      if(text.Length == 0 && _textAfter.Length == 0) _textBefore = _textBefore.WithSoftLineBreaksAtItsEnd;

      _textAfterwards = _textBefore.Followed(by: text).Followed(by: _textAfter);
      var mayLeaveWhiteSpaceThatIsNotShown = text.IsWhiteSpace || text.Chars[^1].IsLineBreak || _start.Block is TableCell; // White space that was beside what is deleted or after a line break, or that is typed at the start of a line or the end of a cell.
      _looksThatAreRight = mayLeaveWhiteSpaceThatIsNotShown ? [LooksWith(_textAfterwards), LooksWith(_textAfterwards.WithoutWhiteSpaceThatIsNotShownIn(_start.Block))] : [LooksWith(_textAfterwards)];

      ExpectedLooks LooksWith(FormattedText textOfTheBlock) => ExpectedLooks.OfReplacing(_rendered, _start.Block, _end.Block, BlockLooks.Of(_start.Block, textOfTheBlock));
   }

   static FormattedText TextBefore(RenderedRange range) => FormattedText.Of(range.Rendered, range.Start.Block)[..range.Start.Index];

   static FormattedText TextAfter(RenderedRange range)
   {
      var text = FormattedText.Of(range.Rendered, range.End.Block)[range.End.Index..];
      return range.IsInOneBlock ? text : text.WithItsLinesInside(range.Rendered, range.Start.Block.Containers);
   }

   ///<summary>The least change that looks right. Null when none does.</summary>
   internal SourceChange? ThatLooksRight() => ThatLooksRight(tryFirst: Plain());

   ///<summary>The least change that looks right: <paramref name="tryFirst"/>, if it does. Null when none does.</summary>
   internal SourceChange? ThatLooksRight(SourceChange tryFirst) => ThatLooksRightWithTheEscapesThatThereAre(tryFirst) ?? (IsOfAPath(tryFirst) || PutsAnythingAfterWhatWouldBreakItsMarkup ? AllEscapesWrittenAnew().FirstOrDefault(LooksRight) : null);

   ///<summary>As <see cref="ThatLooksRight(SourceChange)"/>, but null too when what is around the new text has to be escaped otherwise than it is, as beside a <see cref="PathOnWindows"/>.</summary>
   internal SourceChange? ThatLooksRightWithTheEscapesThatThereAre(SourceChange tryFirst)
   {
      if(PathThatIsMadeWrittenAsItIs().FirstOrDefault(LooksRight) is {} withThePathAsItIs) return withThePathAsItIs;
      if(LooksRight(tryFirst) && !IsCaretInsideEscape(tryFirst)) return tryFirst;
      if(ReplaceWithSoftLineBreakAfter() is {} softened && LooksRight(softened)) return softened;
      if(LooksRight(tryFirst)) return WithTheNewTextInserted(tryFirst);

      return MarkupThatTouchesTheRangeWrittenAnew().Where(LooksRight).MinBy(it => it.Replacement.Length - it.Replaced.Length)
          ?? AllMarkupWrittenAnew().Concat(EmptyLinesWritten()).FirstOrDefault(LooksRight)
          ?? WithTheEmptyLinesAfterItsTextAsParagraphs();
   }

   ///<summary>
   /// The replacement, with the <see cref="BlockMarker"/> escaped that is all there is before it on its line. Null when there is none.<br/>
   /// With <c>5</c> deleted, the dash of <c>-5 the</c> is before a space, which would make a list item of the line. So would a line break after <c>1.</c>. Only a space that is typed is to do that.
   ///</summary>
   internal TextReplacement? WithTheBlockMarkerBeforeItEscaped => IsRightAfterABlockMarker ? WithTheStartOfItsLineEscaped : null;

   ///<summary>
   /// As <see cref="WithTheBlockMarkerBeforeItEscaped"/>, and also where the replacement would make a task of a list item. Null when it's neither.<br/>
   /// With <c>5</c> deleted, <c>[x]</c> of <c>[x5] the</c> is before a space, which would make it the box of a task. Only what is typed is to do that.
   ///</summary>
   internal TextReplacement? WithTheMarkerOrTheBoxBeforeItEscaped => IsRightAfterABlockMarker || MakesATask ? WithTheStartOfItsLineEscaped : null;

   bool IsRightAfterABlockMarker => BlockMarker.IsAllOf(_start.TextBeforeItOnItsLine);

   bool MakesATask => _start.Block is not TaskParagraph && Plain() is var plain && plain.After.PositionAt(plain.Caret).Block is TaskParagraph;

   TextReplacement WithTheStartOfItsLineEscaped
   {
      get
      {
         var startOfTheLine = new RenderedRange(_rendered, _start.StartOfItsLine, _start);
         return new TextReplacement(startOfTheLine with { End = _end }, FormattedText.In(startOfTheLine).WithTheStartOfItsLinesEscaped.Followed(by: _text), _endOfSpacesAfterTheRange);
      }
   }

   internal bool LooksRight(SourceChange change) => _looksThatAreRight.Any(it => it.AreThoseOf(change.After));

   ///<summary>Replaces only the source of the range.</summary>
   internal SourceChange Plain() => SourceChange.Replace(_rendered, SourceOfTheRange, _text.MarkdownWithoutFormatting);

   ///<summary>A backslash that is typed right before that of a hard line break is escaped by it, or escapes it.</summary>
   static bool IsCaretInsideEscape(SourceChange change) => change.After.PositionAt(change.Caret).Block.Text.Chars.Any(it => it is { Value: '\\', Source: { Length: 2, Start: var start } } && start + 1 == change.Caret);

   ///<summary>As <see cref="Plain"/>, without the backslash that makes a hard one of the line break right after the range: after a <see cref="PathOnWindows"/>, it would be a part of that. Null when there is none.</summary>
   SourceChange? ReplaceWithSoftLineBreakAfter() =>
      _textAfter.Chars is [{ IsBackslashLineBreak: true }, ..] ? WithTheNewTextInserted(SourceChange.Replace(_rendered, new SourceRange(SourceOfTheRange.Start, _end.Block.Text.Chars[_end.Index].Source.Start + 1), _text.MarkdownWithoutFormatting)) : null;

   SourceRange SourceOfTheRange => new(_start.IsAtTheEndOfItsBlock && _start.Block != _end.Block ? _start.Block.Text.Source.End : _start.Offset, _endOfSpacesAfterTheRange);

   ///<summary>The markup that the range touches, or that only white space separates from it.</summary>
   IEnumerable<SourceChange> MarkupThatTouchesTheRangeWrittenAnew() =>
   [
      ..MarkupWrittenAnew(FirstText.StartOfMarkupThatTouches(_start.Index), LastText.EndOfMarkupThatTouches(_end.Index)),
      ..MarkupWrittenAnew(FirstText.StartOfMarkupThatTouches(FirstText.SkipWhiteSpaceBefore(_start.Index)), LastText.EndOfMarkupThatTouches(LastText.SkipWhiteSpaceAfter(_end.Index)))
   ];

   IEnumerable<SourceChange> AllMarkupWrittenAnew() => MarkupWrittenAnew(0, LastText.Length);

   ///<summary>With a space typed after the <c>in</c> of <c>inC:\Dev\\_a</c>, there is a <see cref="PathOnWindows"/> that was none. A path is written without escapes, so they go away. None when there is no such path, or it has no escapes.</summary>
   IEnumerable<SourceChange> PathThatIsMadeWrittenAsItIs()
   {
      if(IsShownWithAPathBefore || !IsToBeShownWithAPath) return [];

      var withPathsAsTheyAre = _textAfterwards.WithPathsAsTheyAreIn(ChangedTokens);
      return withPathsAsTheyAre.MarkdownWithoutFormatting == _textAfterwards.MarkdownWithoutFormatting ? [] : ChangedTokensOrAllWrittenAnewAs(withPathsAsTheyAre);
   }

   IEnumerable<SourceChange> AllEscapesWrittenAnew() => _textAfterwards.WaysToWriteElsewhere.SelectMany(ChangedTokensOrAllWrittenAnewAs);

   ///<summary>Only the tokens that are changed, and all of the block, written as they are in <paramref name="textAfterwards"/>.</summary>
   IEnumerable<SourceChange> ChangedTokensOrAllWrittenAnewAs(FormattedText textAfterwards)
   {
      var (start, end) = ChangedTokens;
      return [..WrittenAnew(SourceFrom(start, LastText.Length - (textAfterwards.Length - end)), textAfterwards[start..end]), ..WrittenAnew(SourceFrom(0, LastText.Length), textAfterwards)];
   }

   ///<summary>Where the new text is in that of the block afterwards.</summary>
   SourceRange NewText => new(_textBefore.Length, _textBefore.Length + _text.Length);

   ///<summary>Where the tokens that the new text is in or beside are in the text of the block afterwards.</summary>
   SourceRange ChangedTokens => new(_textAfterwards.Value.TokenAt(NewText.Start).Start, _textAfterwards.Value.TokenAt(NewText.End).End);

   ///<summary>
   /// A backslash right before a line break is a part of that, and isn't shown, unless it's escaped, or the line break is the last of the paragraph, until something is typed after it.<br/>
   /// One right before punctuation, or before where markup starts or ends, would escape that, and an exclamation mark right before a link would make an image of it, unless they're escaped themselves.
   ///</summary>
   bool PutsAnythingAfterWhatWouldBreakItsMarkup =>
      Enumerable.Range(NewText.Start - 1, _text.Length + 2)
                .Where(it => it > 0 && it < _textAfterwards.Length)
                .Any(it => _textAfterwards.Chars[it].IsBrokenBy(_textAfterwards.Chars[it - 1]))
   || _textAfterwards.Chars is [.., { Value: '\\', Formatting: var formatting }] && formatting != TextFormatting.None;

   bool IsShownWithAPathBefore => PathOnWindows.IsInATokenAtAnEndOf(SourceRange.EmptyAt(_start.Index), FirstText.Value) || PathOnWindows.IsInATokenAtAnEndOf(SourceRange.EmptyAt(_end.Index), LastText.Value);
   bool IsToBeShownWithAPath => PathOnWindows.IsInATokenAtAnEndOf(NewText, _textAfterwards.Value);

   ///<summary>Whether the new text, or a token that is changed, has a <see cref="PathOnWindows"/>: as it's written before the change or after <paramref name="change"/>, or as it's to be shown. In any other token, a backslash is read as before.</summary>
   internal bool IsOfAPath(SourceChange change) =>
      PathOnWindows.In(_text.Value).Any()
   || new RenderedRange(_rendered, _start, _end).TouchesATokenWithAPath
   || PathOnWindows.IsInATokenAtAnEndOf(change.Written, change.After.Source)
   || IsToBeShownWithAPath;

   ///<summary>Whether all text is shown after <paramref name="change"/> that is to be shown, but for backslashes that are missing or too many.</summary>
   internal bool IsWrongOnlyInBackslashes(SourceChange change) => IsRightButFor(['\\'], change);

   ///<summary>Whether <paramref name="change"/> shows all text that is to be shown, and with it delimiters of bold and the like that were markup before.</summary>
   internal bool ShowsDelimitersOfFormats(SourceChange change) => IsRightButFor(DelimitersOfFormats, change) && !ShowsAllText(change);

   ///<summary>Whether <paramref name="change"/> shows all text that is to be shown, and no other, however it's formatted.</summary>
   bool ShowsAllText(SourceChange change) => IsRightButFor([], change);

   ///<summary>Whether all text is shown after <paramref name="change"/> that is to be shown, but for any of <paramref name="characters"/> that are missing or too many.</summary>
   bool IsRightButFor(char[] characters, SourceChange change)
   {
      return WithoutTheCharacters(change.After.Blocks.Select(it => it.Text.Value)) == WithoutTheCharacters(TextsToBeShown());

      IEnumerable<string> TextsToBeShown() =>
      [
         .._rendered.Blocks.Take(_rendered.NumberOf(_start.Block)).Select(it => it.Text.Value),
         _textAfterwards.Value,
         .._rendered.Blocks.Skip(_rendered.NumberOf(_end.Block) + 1).Select(it => it.Text.Value)
      ];

      string WithoutTheCharacters(IEnumerable<string> texts) => string.Concat(string.Join('\n', texts).Where(it => !characters.Contains(it)));
   }

   ///<summary>The markup from <paramref name="startIndex"/> of the text of the first block to <paramref name="endIndex"/> of that of the last.</summary>
   IEnumerable<SourceChange> MarkupWrittenAnew(int startIndex, int endIndex) =>
      WrittenAnew(SourceFrom(startIndex, endIndex), _textBefore[startIndex..].Followed(by: _text).Followed(by: _textAfter[..(endIndex - _end.Index)]));

   SourceRange SourceFrom(int startIndex, int endIndex) => new(FirstText.StartOfSourceFrom(startIndex), Math.Max(LastText.EndOfSourceUpTo(endIndex), _endOfSpacesAfterTheRange));

   IEnumerable<SourceChange> WrittenAnew(SourceRange range, FormattedText text) => InlineMarkdownWriter.WaysToWrite(text).Select(it => WithTheNewTextInserted(SourceChange.Replace(_rendered, range, it)));

   RenderedBlock FirstBlock => _start.Block;
   RenderedText FirstText => _start.Block.Text;
   RenderedText LastText => _end.Block.Text;

   SourceChange WithTheNewTextInserted(SourceChange change)
   {
      return change.WithInserted(new SourceRange(OffsetOfTheEndOf(_textBefore), OffsetOfTheEndOf(_textBefore.Followed(by: _text))));

      int OffsetOfTheEndOf(FormattedText textUpToThere)
      {
         if(EndsInSpacesThatAreNotShown(textUpToThere)) return StartOfTheLineWithItsMarkup(textUpToThere);

         var index = _start.Block is TableCell ? textUpToThere.WithoutPlainSpacesAtItsStart.Length : textUpToThere.Length;
         var position = change.After.PositionNearestTo(_rendered.NumbersOf(_start with { Index = index }));
         return position.Block is TableCell && index > position.Index ? OffsetAfterSpaces(count: index - position.Index, position.Offset) : position.Offset;
      }

      bool EndsInSpacesThatAreNotShown(FormattedText textUpToThere) => _start.Block is Paragraph or Heading && textUpToThere.Chars is [.., { IsPlainSpace: true }] && textUpToThere.WithoutWhiteSpaceThatIsNotShownIn(_start.Block).Chars is [] or [.., { IsLineBreak: true }];

      // The text ends in spaces that aren't shown at the start of a line. They are before the markup that starts there.
      int StartOfTheLineWithItsMarkup(FormattedText textUpToThere)
      {
         var startOfTheLine = change.After.PositionNearestTo(_rendered.NumbersOf(_start with { Index = textUpToThere.WithoutWhiteSpaceThatIsNotShownIn(_start.Block).Length }));
         return startOfTheLine.Block.Text.StartOfSourceFrom(startOfTheLine.Index);
      }

      // The text ends in spaces that aren't shown at the end of the cell. They are after the markup that ends there.
      int OffsetAfterSpaces(int count, int endOfWhatIsShown) =>
         change.After.Source.IndexOf(new string(' ', count), endOfWhatIsShown, StringComparison.Ordinal) is var startOfTheSpaces and >= 0 ? startOfTheSpaces + count : endOfWhatIsShown;
   }
}
