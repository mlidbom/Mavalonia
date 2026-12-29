using AvaloniaEdit.Document;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing;

///<summary>A diagram whose code is edited apart from its document, such as in a window of its own. The document may be changed meanwhile.</summary>
abstract class EditedDiagram
{
   readonly TextDocument _document;

   private protected EditedDiagram(TextDocument document, string code)
   {
      _document = document;
      Code = code;
   }

   ///<summary>The code, as it was when the diagram began to be edited.</summary>
   internal string Code { get; }

   ///<summary>Whether the document gets it only once what is edited is written there.</summary>
   internal abstract bool IsNew { get; }

   ///<summary>Where its block starts in the document, or is to be put. Null when that isn't known any more.</summary>
   internal abstract int? Position { get; }

   internal bool IsIn(TextDocument document) => _document == document;

   ///<summary>Has the diagram in the document be the one that <paramref name="code"/> describes.</summary>
   ///<param name="editor">An editor, which may be of another document by now.</param>
   ///<param name="code">The code.</param>
   ///<param name="evenIfChangedMeanwhile">Whether to replace also what somebody else has changed the code into since.</param>
   internal DiagramWriteOutcome WriteIn(RenderedEditor editor, string code, bool evenIfChangedMeanwhile) => IsIn(editor.Document) ? WriteInTheDocumentOf(editor, code, evenIfChangedMeanwhile) : DiagramWriteOutcome.Gone;

   private protected abstract DiagramWriteOutcome WriteInTheDocumentOf(RenderedEditor editor, string code, bool evenIfChangedMeanwhile);

   ///<summary>The block that the diagram is in <paramref name="editor"/> now. Null when it's none, or when another document is edited.</summary>
   internal CodeBlock? FindIn(RenderedEditor editor) => IsIn(editor.Document) ? FindInTheDocumentOf(editor) : null;

   private protected abstract CodeBlock? FindInTheDocumentOf(RenderedEditor editor);
}
