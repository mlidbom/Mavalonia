using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Edits.Deletion;
using Mavalonia.Markdown.Editing.Edits.NewBlocks;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Edits;

///<summary>Where text that is typed or pasted goes: to the caret, or in place of text that is selected.</summary>
///<remarks>
/// Selected text is replaced in one change, rather than deleted before the new text is inserted. Markdown shows no white space at the start of a line, nor at either end of a cell,<br/>
/// so with the first word of <c>Here the</c> deleted, the space after it isn't shown, and the caret can only be after it: what is inserted there ends up joined to the next word.
/// </remarks>
class InsertionTarget
{
   ///<summary>Stands for the text to insert while we find out what to write around it. White space beside a letter is shown, so that it can be seen to stay.</summary>
   const string Letter = "x";

   ///<summary>Null when there is text to replace.</summary>
   readonly Caret? _caret;

   ///<summary>Null when no markdown shows the letter and what is beside it as they're to be formatted.</summary>
   readonly Lazy<SourceChange?> _changeToALetterThatLooksRight;
   readonly Lazy<SourceChange?> _changeToALetterInOtherFormatting;

   InsertionTarget(RenderedRange replaced, Caret? caret)
   {
      Replaced = replaced;
      _caret = caret;
      _changeToALetterThatLooksRight = new Lazy<SourceChange?>(() => ReplacementByALetter.ThatLooksRight());
      _changeToALetterInOtherFormatting = new Lazy<SourceChange?>(() => ReplacementByALetter.ThatShowsAllTextInOtherFormatting());
   }

   internal static InsertionTarget At(Caret caret) => new(caret.EmptyRange, caret);

   ///<param name="text">The text to replace. The blocks that it starts and ends in become one.</param>
   internal static InsertionTarget InPlaceOf(RenderedRange text) => new(text, caret: null);

   ///<summary>The same in <paramref name="part"/>.</summary>
   internal InsertionTarget In(PartOfADocument part) => _caret is {} caret ? At(part.CaretAt(caret)) : InPlaceOf(part.RangeOf(Replaced));

   ///<summary>The text that goes away. Empty at the caret.</summary>
   internal RenderedRange Replaced { get; }

   internal RenderedMarkdown Rendered => Replaced.Rendered;
   internal RenderedBlock Block => Replaced.Start.Block;
   ///<summary>The offset in the markdown where it starts.</summary>
   internal int Offset => _caret?.Offset ?? Replaced.Start.Offset;

   ///<summary>The text of its block before it.</summary>
   internal string TextBeforeIt => _caret?.TextBeforeIt ?? Block.Text.Value[..Replaced.Start.Index];
   internal string TextBeforeItOnItsLine => Replaced.Start.TextBeforeItOnItsLine;

   ///<summary>The formatting that the markup around it, without that of <see cref="Replaced"/> alone, gives text that is inserted.</summary>
   internal TextFormatting Formatting
   {
      get
      {
         if(Replaced.IsEmpty) return CaretWithoutTheReplacedText.Formatting;
         if(CaretWithoutTheReplacedText.Index < Replaced.Start.Index) return TextFormatting.None; // The space before it isn't shown at the end of a cell, so the caret is before that, maybe in other markup.

         var formatting = CaretWithoutTheReplacedText.Formatting;
         return formatting.Link is null ? formatting : formatting with { Link = Block.Text.FormattingAt(Replaced.Start.Offset).Link }; // The same link as that of the text around it, so that it stays one.
      }
   }

   ///<summary>What is rendered when <see cref="Replaced"/> is deleted, and nothing inserted.</summary>
   internal RenderedMarkdown RenderedWithoutTheReplacedText => CaretWithoutTheReplacedText.Rendered;

   ///<summary>Where the caret is when <see cref="Replaced"/> is deleted, and nothing inserted.</summary>
   Caret CaretWithoutTheReplacedText => field ??= _caret ?? new Caret(Deletion.After, Replaced.ByNumbers.In(Deletion.After).Start.Offset);

   SourceChange Deletion => field ??= new DeletingText(Replaced).Change();

   ///<summary>The object that text that is inserted is right before. Null when it's before none.</summary>
   internal InlineObject? ObjectAfterIt => Replaced.End.CharAfter?.ShownObject;

   ///<summary>Whether bold, italic or strikethrough starts or ends where text is inserted. What is right beside their delimiters decides whether those are markup.</summary>
   internal bool IsBesideDelimitersOfAFormat => FormatsWithDelimitersOf(Replaced.Start.CharBefore) != FormatsWithDelimitersOf(Replaced.End.CharAfter);

   static TextFormats FormatsWithDelimitersOf(RenderedChar? renderedChar) => (renderedChar?.Formatting.Formats ?? TextFormats.None) & FormattedChar.FormatsWithDelimiters;

   ///<summary>Whether <paramref name="markdown"/>, inserted, is in a <see cref="PathOnWindows"/>, such as a word between the last two backslashes of <c>\\\</c>.</summary>
   internal bool IsInAPathWith(string markdown) => Insert(markdown) is var insertion && PathOnWindows.IsInATokenAtAnEndOf(insertion.Written, insertion.After.Source);

   ///<summary>Whether <paramref name="markdown"/>, inserted, is a link right after an exclamation mark, which would make an image of it. In code, it's neither.</summary>
   internal bool MakesAnImageOf(string markdown) => TextBeforeIt.EndsWith('!', StringComparison.Ordinal) && markdown.StartsWith('[', StringComparison.Ordinal) && !Formatting.Has(TextFormats.Code);

   ///<summary>Whether text that is inserted is right before an object, or right after one.</summary>
   internal bool IsBesideAnObject => ObjectAfterIt is not null || Replaced.Start.CharBefore is { IsAnObject: true };

   ///<summary>Inserts <paramref name="markdown"/> into the text. Nothing around it is written anew but the markup that <see cref="Replaced"/> was in.</summary>
   ///<remarks>A <see cref="BlockMarker"/> is escaped where a space or a line break that is there already would make a list item or a heading of the line. Only a space that is inserted with it, or after it, does that.</remarks>
   internal SourceChange Insert(string markdown)
   {
      var insertion = InsertAsItIs(markdown);
      if(!BlockMarker.IsAllOf(TextBeforeItOnItsLine + markdown)) return insertion;

      var marker = FormattedText.Typed(markdown, Formatting);
      var markerShownAsText = ReplacementBy(marker);
      if(markerShownAsText.LooksRight(insertion)) return insertion;

      var escapedInsertion = InsertAsItIs(marker.WithTheStartOfItsLinesEscaped.MarkdownWithoutFormatting);
      return markerShownAsText.LooksRight(escapedInsertion) ? escapedInsertion : insertion;
   }

   ///<summary>Inserts <paramref name="text"/> as <paramref name="markdown"/>, which shows it by itself. Where that shows it otherwise there, it's written anew.<br/>
   /// Where no markdown shows it as it's formatted, it gets the format of the text that it replaces too. Where none shows that either, all text is shown in other formatting.</summary>
   internal SourceChange InsertText(FormattedText text, string markdown)
   {
      var insertion = Insert(markdown);
      var change = ReplacementBy(text).ThatLooksRight(tryFirst: insertion) ?? ReplacementBy(text.Inside(FormattingOfTheReplacedText)).ThatLooksRight() ?? ReplacementBy(text).ThatShowsAllTextInOtherFormatting() ?? insertion;
      return EndsWithALinkOfItsOwn(text) ? change.WithTheLinkBeforeTheCaretInserted : change;
   }

   bool EndsWithALinkOfItsOwn(FormattedText text) => text.Chars is [.., { Formatting.Link: {} link }] && link != Formatting.Link;

   TextFormatting FormattingOfTheReplacedText => Replaced.IsEmpty || Replaced.Start.IsAtTheEndOfItsBlock ? Formatting : Block.Text.Chars[Replaced.Start.Index].Formatting;

   ///<summary>Inserts <paramref name="text"/>, so that it's shown as it is formatted.</summary>
   internal TextReplacement ReplacementBy(FormattedText text) => _caret is {} caret ? new TextReplacement(caret, text) : new TextReplacement(Replaced, text);

   ///<summary>Inserts <paramref name="code"/> in <paramref name="block"/>, which is the code that it's in.</summary>
   internal SourceChange InsertCode(CodeBlock block, string code) => new CodeReplacement(Rendered, block, new SourceRange(Replaced.Start.Offset, Replaced.End.Offset), code).Change();

   ///<summary>Inserts <paramref name="markdown"/> as blocks of their own.</summary>
   internal SourceChange InsertBlocks(string markdown)
   {
      var insertion = new InsertingBlocks(CaretWithoutTheReplacedText, markdown).WithTheCaretAtTheirEnd();
      return Replaced.IsEmpty ? insertion : Deletion.FollowedBy(insertion);
   }

   SourceChange InsertAsItIs(string markdown)
   {
      var insertion = Replaced.IsEmpty ? SourceChange.Insert(Rendered, CaretWithoutTheReplacedText.Offset, markdown) : ReplaceBy(markdown);
      return insertion.WithTheCaretAt(insertion.After.SkipWhiteSpaceToTheStartOfALine(insertion.Caret));
   }

   SourceChange ReplaceBy(string markdown)
   {
      var byALetter = _changeToALetterThatLooksRight.Value ?? (CanBeShownWhereALetterCannot() ? null : _changeToALetterInOtherFormatting.Value) ?? ReplacementByALetter.Plain();
      var (replaced, replacement) = (byALetter.Replaced, byALetter.Replacement);
      var start = byALetter.Caret - Letter.Length;
      var (before, after) = (replacement[..(start - replaced.Start)], replacement[(start - replaced.Start + Letter.Length)..]);

      return SourceChange.Replace(Rendered, replaced, before + markdown + after).WithInserted(new SourceRange(start, start + markdown.Length));

      // After a space or a dot, bold text can start with a bracket, which it can't after a letter.
      bool CanBeShownWhereALetterCannot() => string.IsNullOrWhiteSpace(markdown) || ReplacementBy(FormattedText.Typed(markdown, Formatting)).ThatLooksRight() is not null;
   }

   TextReplacement ReplacementByALetter => field ??= ReplacementBy(FormattedText.Typed(Letter, Formatting));
}
