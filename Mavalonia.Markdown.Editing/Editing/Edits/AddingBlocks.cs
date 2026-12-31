using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Edits.NewBlocks;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits;

///<summary>Adds blocks of their own where the caret is, such as a quote or a diagram.</summary>
class AddingBlocks
{
   readonly Caret _caret;

   internal AddingBlocks(Caret caret) => _caret = caret;

   ///<summary>Whether they can be added where the caret is. Where they can't, such as in code or a table, they go after that.</summary>
   internal bool IsPossible => _caret.Block is Paragraph or Heading;

   ///<summary>Goes to where they can be added.</summary>
   internal SourceChange GoToWhereItIsPossible() => GoingBesideAVisualization.At(_caret)?.Change() ?? new GoingToAnEmptyParagraphAfter(_caret.Rendered, _caret.Block is TableCell cell ? cell.Table.LastCell : _caret.Block).Change();

   internal InsertingBlocks Of(string markdown) => new(_caret, markdown);
}
