using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits.Deletion;

///<summary>Deletes text. The blocks that it starts and ends in become one.</summary>
class DeletingText
{
   readonly RenderedRange _deleted;

   internal DeletingText(RenderedRange deleted) => _deleted = deleted;

   internal SourceChange Change() => _deleted switch
   {
      { IsInOneBlock: true, Start.Block: VisualizedCodeBlock visualization } => DeleteThe(visualization),
      { IsInOneBlock: true, Start.Block: CodeBlock block } => DeleteCodeIn(block),
      _ => DeleteFormattedText()
   };

   ///<summary>All of it is deleted or none, as nothing can be selected in it. An empty paragraph is left for what is written in its place.</summary>
   SourceChange DeleteThe(VisualizedCodeBlock visualization) =>
      _deleted.IsEmpty ? SourceChange.OnlyMoveTheCaretTo(_deleted.Rendered, _deleted.Start) : new LeavingAnEmptyParagraph(_deleted.Rendered, inPlaceOf: visualization).ByRemoving(visualization.Source);

   SourceChange DeleteCodeIn(CodeBlock block) => new CodeReplacement(_deleted.Rendered, block, new SourceRange(_deleted.Start.Offset, _deleted.End.Offset), code: "").Change();

   //bug: Deleting all the text of the first cell of a row that is written without a pipe at its start takes the cell away: with the c of "a | b\n---|---\nc | d" deleted,
   //   " | d" is left, whose pipe is then the one at the start of the row, so d is shown in the first column, with the caret before it. A pipe has to be written before the empty cell.
   SourceChange DeleteFormattedText()
   {
      var replacement = new TextReplacement(_deleted, FormattedText.Empty);
      var plain = replacement.Plain();

      var change = replacement.ThatLooksRight(tryFirst: plain) ?? replacement.WithTheMarkerOrTheBoxBeforeItEscaped?.ThatLooksRight() ?? replacement.ThatShowsAllTextInOtherFormatting() ?? plain;
      return change.WithTheCaretAt(change.After.OffsetWhereTypingCanContinue(change.After.SkipWhiteSpaceToTheStartOfALine(change.Caret)));
   }
}
