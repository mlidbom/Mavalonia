using Mavalonia.Markdown.Editing.Looks;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Changes;

///<summary>The ways to write a replacement that leaves empty lines in a block, so that they are shown. To markdown, a blank line is only the end of a paragraph.</summary>
partial class TextReplacement
{
   ///<summary>None when the replacement leaves no empty line.</summary>
   IEnumerable<SourceChange> EmptyLinesWritten() => EmptyLinesInsideTheParagraphWritten().Concat(EmptyLastLineBetweenBlankLines());

   IEnumerable<SourceChange> EmptyLinesInsideTheParagraphWritten()
   {
      var textAfterwards = _textAfterwards.WithItsEmptyLinesWritten;
      var textThatIsShown = _textAfterwards.WithoutWhiteSpaceThatIsNotShownIn(FirstBlock).WithItsEmptyLinesWritten; // A line of white space alone is empty too.
      if(FirstBlock is not Paragraph || textThatIsShown.MarkdownWithoutFormatting == _textAfterwards.MarkdownWithoutFormatting) yield break;

      yield return OnlyTheNewText();
      foreach(var change in TheNewTextAndTheCharAfterIt().Concat(WrittenAnew(AllOfTheText, textAfterwards)).Concat(AllThatIsShownWrittenAnew())) yield return change;

      SourceChange OnlyTheNewText() => WithTheNewTextInserted(SourceChange.Replace(_rendered, SourceOfTheRange, textAfterwards[NewText.Start..NewText.End].MarkdownWithoutFormatting + BackslashBeforeTheCharAfterIt()));

      string BackslashBeforeTheCharAfterIt() => NewText.End < textAfterwards.Length && textAfterwards.Chars[NewText.End] != _textAfterwards.Chars[NewText.End] ? @"\" : "";

      IEnumerable<SourceChange> TheNewTextAndTheCharAfterIt() =>
         _end.IsAtTheEndOfItsBlock ? [] : WrittenAnew(SourceFrom(_start.Index, _end.Index + 1), textAfterwards[NewText.Start..(NewText.End + 1)]);

      IEnumerable<SourceChange> AllThatIsShownWrittenAnew()
      {
         var caret = new PositionByNumbers(_rendered.NumberOf(FirstBlock), _textBefore.Followed(by: _text).WithoutWhiteSpaceThatIsNotShownIn(FirstBlock).Length);
         return InlineMarkdownWriter.WaysToWrite(textThatIsShown).Select(it => SourceChange.Replace(_rendered, AllOfTheText, it).WithTheCaretAt(caret));
      }
   }

   SourceRange AllOfTheText => SourceFrom(0, LastText.Length);

   IEnumerable<SourceChange> EmptyLastLineBetweenBlankLines()
   {
      if(FirstBlock is not (Paragraph or Heading)) return [];

      return _textAfterwards switch
      {
         { IsWhiteSpace: true } => BetweenBlankLines(AllOfTheText, _textAfterwards), // No markup is left without text to format.
         { Chars: [.., { IsLineBreak: true }] } => BetweenBlankLines(SourceOfTheRange, _text),
         _ => []
      };

      IEnumerable<SourceChange> BetweenBlankLines(SourceRange range, FormattedText text) => BlankLines.WaysToReplace(range, text.MarkdownWithoutFormatting).Select(WithTheNewTextInserted);
   }

   BlankLinesBeside BlankLines => new(_rendered, FirstBlock, _end.Block);

   ///<summary>The replacement, with the empty lines after the text of the paragraph as empty paragraphs. Null when there are none, or they don't look right.</summary>
   ///<remarks>No markdown shows a paragraph whose last two lines are empty, nor one of empty lines alone.</remarks>
   SourceChange? WithTheEmptyLinesAfterItsTextAsParagraphs()
   {
      var lengthOfTheText = _textAfterwards.LengthWithoutLineBreaksAtItsEnd;
      var lineBreaksOfTheText = lengthOfTheText == 0 ? 0 : 1; // The one that ends its last line.
      var countOfEmptyParagraphs = _textAfterwards.Length - lengthOfTheText - lineBreaksOfTheText;
      if(FirstBlock is not Paragraph || countOfEmptyParagraphs < 1) return null;

      var startIndex = Math.Min(_start.Index, lengthOfTheText);
      var range = new SourceRange(FirstText.EndOfSourceUpTo(startIndex), Math.Max(LastText.Source.End, _endOfSpacesAfterTheRange));
      var emptyParagraphs = string.Concat(Enumerable.Repeat(new LineBreaksInside(_rendered, FirstBlock.Containers).BetweenParagraphs, countOfEmptyParagraphs));
      var expectedLooks = ExpectedLooks.OfReplacing(_rendered, FirstBlock, _end.Block, [BlockLooks.Of(FirstBlock, _textAfterwards[..lengthOfTheText]), ..Enumerable.Repeat(BlockLooks.OfAParagraph(FirstBlock.Containers, FormattedText.Empty), countOfEmptyParagraphs)]);

      return BlankLines.WaysToReplace(range, _textAfterwards[startIndex..lengthOfTheText].MarkdownWithoutFormatting + emptyParagraphs)
                       .FirstOrDefault(it => expectedLooks.AreThoseOf(it.After))?
                       .WithTheCaretAt(PositionOfTheCaret());

      PositionByNumbers PositionOfTheCaret()
      {
         var number = _rendered.NumberOf(FirstBlock);
         var lineBreaksBeforeIt = NewText.End - lengthOfTheText;
         return lineBreaksBeforeIt <= 0 ? new PositionByNumbers(number, NewText.End) : PositionByNumbers.AtTheStartOf(number + Math.Max(1, lineBreaksBeforeIt - lineBreaksOfTheText));
      }
   }
}