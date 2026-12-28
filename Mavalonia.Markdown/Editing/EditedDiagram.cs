using AvaloniaEdit.Document;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing;

///<summary>A diagram whose code is edited apart from its document, such as in a window of its own. The document may be changed meanwhile, so the diagram is found in it again.</summary>
class EditedDiagram
{
   readonly TextDocument _document;

   ///<summary>Gone once the fence that the code starts with is, such as when all of the document is replaced.</summary>
   readonly TextAnchor _start;

   ///<param name="document">The document.</param>
   ///<param name="block">The diagram, as it's rendered of the document now.</param>
   internal EditedDiagram(TextDocument document, CodeBlock block)
   {
      _document = document;
      _start = document.CreateAnchor(block.Source.Start);
      _start.MovementType = AnchorMovementType.AfterInsertion;
      Code = block.Text.Value;
   }

   ///<summary>The code, as it was when the diagram began to be edited.</summary>
   internal string Code { get; }

   ///<summary>Whether the diagram is <paramref name="block"/>, as it's rendered of the document now.</summary>
   internal bool IsAt(CodeBlock block) => !_start.IsDeleted && _start.Offset == block.Source.Start;

   ///<summary>Puts <paramref name="code"/> in place of that of the diagram.</summary>
   ///<param name="editor">An editor, which may be of another document by now.</param>
   ///<param name="code">The code.</param>
   ///<param name="evenIfChangedMeanwhile">Whether to replace also what somebody else has changed the code into since.</param>
   internal DiagramReplacementOutcome ReplaceIn(RenderedEditor editor, string code, bool evenIfChangedMeanwhile)
   {
      if(editor.Document != _document || FindIn(editor.Rendered) is not {} block) return DiagramReplacementOutcome.Gone;
      if(block.Text.Value != Code && !evenIfChangedMeanwhile) return DiagramReplacementOutcome.ChangedMeanwhile;

      editor.ReplaceCode(block, code);
      return DiagramReplacementOutcome.Replaced;
   }

   ///<summary>Where its start is no longer known, it's the one diagram that has the same code, if there is just one.</summary>
   CodeBlock? FindIn(RenderedMarkdown rendered)
   {
      var diagrams = rendered.Blocks.OfType<CodeBlock>().Where(it => it.IsInTheLanguageOfDiagrams).ToList();
      if(!_start.IsDeleted) return diagrams.Find(it => it.Source.Start == _start.Offset);

      return diagrams.Where(it => it.Text.Value == Code).Take(2).ToList() is [var only] ? only : null;
   }
}
