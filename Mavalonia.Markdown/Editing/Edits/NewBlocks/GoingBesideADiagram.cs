using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits.NewBlocks;

///<summary>Goes to an empty paragraph beside the diagram that the caret is at, on the side that the caret is on: what is written there isn't written in the code of the diagram, which isn't seen.</summary>
class GoingBesideADiagram
{
   readonly Caret _caret;
   readonly DiagramBlock _diagram;

   GoingBesideADiagram(Caret caret, DiagramBlock diagram)
   {
      _caret = caret;
      _diagram = diagram;
   }

   ///<summary>Null when <paramref name="caret"/> is at no diagram.</summary>
   internal static GoingBesideADiagram? At(Caret caret) => caret.Block is DiagramBlock diagram ? new GoingBesideADiagram(caret, diagram) : null;

   internal SourceChange Change() => _caret.IsAtTheStartOfItsBlock ? new GoingToAnEmptyParagraphBefore(_caret.Rendered, _diagram).Change() : new GoingToAnEmptyParagraphAfter(_caret.Rendered, _diagram).Change();
}
