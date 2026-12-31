using AvaloniaEdit.Document;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing;

///<summary>A diagram that is in its document, and is found there again.</summary>
class ExistingDiagram : EditedDiagram
{
   ///<summary>
   /// Inside the fence that the code starts with, so that it's gone once that fence is, such as when all of the document is replaced.<br/>
   /// One at the start of the fence would stay when what is replaced, or removed, starts there too, and another diagram may be there then.
   ///</summary>
   readonly TextAnchor _insideTheFence;

   ///<param name="id">Its <see cref="EditedDiagram.Id"/>.</param>
   ///<param name="document">The document.</param>
   ///<param name="block">The diagram, as it's rendered of the document now.</param>
   internal ExistingDiagram(Guid id, TextDocument document, CodeBlock block) : base(id, document, block.Text.Value) => _insideTheFence = document.CreateAnchor(block.Source.Start + 1);

   internal override bool IsNew => false;
   internal override int? Position => _insideTheFence.IsDeleted ? null : _insideTheFence.Offset - 1;

   private protected override DiagramWriteOutcome WriteInTheDocumentOf(RenderedEditor editor, string code, bool evenIfChangedMeanwhile)
   {
      if(FindIn(editor) is not {} block) return DiagramWriteOutcome.Gone;
      if(block.Text.Value != Code && !evenIfChangedMeanwhile) return DiagramWriteOutcome.ChangedMeanwhile;

      editor.ReplaceCode(block, code);
      return DiagramWriteOutcome.Written;
   }

   ///<summary>Once its fence is gone, it's the one diagram that has the same code, if there is just one.</summary>
   private protected override CodeBlock? FindInTheDocumentOf(RenderedEditor editor) =>
      _insideTheFence.IsDeleted ? Find(editor, position: null, Code) : DiagramsIn(editor).FirstOrDefault(it => it.Source.Contains(_insideTheFence.Offset));

   ///<summary>The block of the diagram that has <paramref name="code"/> and starts at <paramref name="position"/>. When none does, it's the one that has the code, if there is just one.</summary>
   internal static CodeBlock? Find(RenderedEditor editor, int? position, string code)
   {
      var diagrams = DiagramsIn(editor).Where(it => it.Text.Value == code).ToList();
      return diagrams.Find(it => it.Source.Start == position) ?? (diagrams is [var only] ? only : null);
   }

   static IEnumerable<CodeBlock> DiagramsIn(RenderedEditor editor) => editor.Rendered.Blocks.OfType<CodeBlock>().Where(it => it.IsInTheLanguageOfDiagrams);
}
