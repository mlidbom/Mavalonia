using AvaloniaEdit.Document;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing;

///<summary>A diagram whose code is edited apart from its document, such as in a window of its own. The document may be changed meanwhile, so the diagram is found in it again.</summary>
class EditedDiagram
{
   readonly TextDocument _document;

   ///<summary>
   /// Inside the fence that the code starts with, so that it's gone once that fence is, such as when all of the document is replaced.<br/>
   /// One at the start of the fence would stay when what is replaced, or removed, starts there too, and another diagram may be there then.
   ///</summary>
   readonly TextAnchor _insideTheFence;

   ///<param name="document">The document.</param>
   ///<param name="block">The diagram, as it's rendered of the document now.</param>
   internal EditedDiagram(TextDocument document, CodeBlock block)
   {
      _document = document;
      _insideTheFence = document.CreateAnchor(block.Source.Start + 1);
      Code = block.Text.Value;
   }

   ///<summary>The code, as it was when the diagram began to be edited.</summary>
   internal string Code { get; }

   ///<summary>Where the block of the diagram starts in the document. Null once its fence is gone.</summary>
   internal int? Position => _insideTheFence.IsDeleted ? null : _insideTheFence.Offset - 1;

   internal bool IsIn(TextDocument document) => _document == document;

   ///<summary>The block of the diagram that has <paramref name="code"/> and starts at <paramref name="position"/>. When none does, it's the one that has the code, if there is just one.</summary>
   internal static CodeBlock? Find(RenderedEditor editor, int? position, string code)
   {
      var diagrams = DiagramsIn(editor).Where(it => it.Text.Value == code).ToList();
      return diagrams.Find(it => it.Source.Start == position) ?? (diagrams is [var only] ? only : null);
   }

   static IEnumerable<CodeBlock> DiagramsIn(RenderedEditor editor) => editor.Rendered.Blocks.OfType<CodeBlock>().Where(it => it.IsInTheLanguageOfDiagrams);

   ///<summary>Puts <paramref name="code"/> in place of that of the diagram.</summary>
   ///<param name="editor">An editor, which may be of another document by now.</param>
   ///<param name="code">The code.</param>
   ///<param name="evenIfChangedMeanwhile">Whether to replace also what somebody else has changed the code into since.</param>
   internal DiagramReplacementOutcome ReplaceIn(RenderedEditor editor, string code, bool evenIfChangedMeanwhile)
   {
      if(FindIn(editor) is not {} block) return DiagramReplacementOutcome.Gone;
      if(block.Text.Value != Code && !evenIfChangedMeanwhile) return DiagramReplacementOutcome.ChangedMeanwhile;

      editor.ReplaceCode(block, code);
      return DiagramReplacementOutcome.Replaced;
   }

   ///<summary>The block that the diagram is in <paramref name="editor"/> now. Once its fence is gone, it's the one diagram that has the same code, if there is just one. Null when it's none, or when another document is edited.</summary>
   internal CodeBlock? FindIn(RenderedEditor editor)
   {
      if(!IsIn(editor.Document)) return null;

      return _insideTheFence.IsDeleted ? Find(editor, position: null, Code) : DiagramsIn(editor).FirstOrDefault(it => it.Source.Contains(_insideTheFence.Offset));
   }
}
