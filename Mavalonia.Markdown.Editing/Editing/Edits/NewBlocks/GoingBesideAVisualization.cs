using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits.NewBlocks;

///<summary>Goes to an empty paragraph beside the visualization of code, such as a diagram, that the caret is at, on the side that the caret is on: what is written there isn't written in the code, which isn't edited there.</summary>
class GoingBesideAVisualization
{
   readonly Caret _caret;
   readonly VisualizedCodeBlock _visualization;

   GoingBesideAVisualization(Caret caret, VisualizedCodeBlock visualization)
   {
      _caret = caret;
      _visualization = visualization;
   }

   ///<summary>Null when <paramref name="caret"/> is at none.</summary>
   internal static GoingBesideAVisualization? At(Caret caret) => caret.Block is VisualizedCodeBlock visualization ? new GoingBesideAVisualization(caret, visualization) : null;

   internal SourceChange Change() => _caret.IsAtTheStartOfItsBlock ? new GoingToAnEmptyParagraphBefore(_caret.Rendered, _visualization).Change() : new GoingToAnEmptyParagraphAfter(_caret.Rendered, _visualization).Change();
}
