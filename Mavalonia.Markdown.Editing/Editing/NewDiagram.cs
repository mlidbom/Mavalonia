using AvaloniaEdit.Document;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing;

///<summary>A diagram that isn't in its document yet.</summary>
class NewDiagram : EditedDiagram
{
   ///<summary>It moves with the text before it, and is always somewhere, whatever is replaced.</summary>
   readonly TextAnchor _place;

   ///<param name="id">Its <see cref="EditedDiagram.Id"/>.</param>
   ///<param name="document">The document that it's for.</param>
   ///<param name="position">Where in that it's to be put. Outside of the text, it's the nearer end of that.</param>
   ///<param name="code">What it's before anything is changed.</param>
   internal NewDiagram(Guid id, TextDocument document, int position, string code) : base(id, document, code)
   {
      _place = document.CreateAnchor(Math.Clamp(position, 0, document.TextLength));
      _place.SurviveDeletion = true;
   }

   internal override bool IsNew => true;
   internal override int? Position => _place.Offset;

   private protected override CodeBlock? FindInTheDocumentOf(RenderedEditor editor) => null;

   private protected override DiagramWriteOutcome WriteInTheDocumentOf(RenderedEditor editor, string code, bool evenIfChangedMeanwhile)
   {
      editor.Select(TextSelection.CaretAt(_place.Offset));
      editor.AddDiagram(code);
      return DiagramWriteOutcome.Written;
   }
}
