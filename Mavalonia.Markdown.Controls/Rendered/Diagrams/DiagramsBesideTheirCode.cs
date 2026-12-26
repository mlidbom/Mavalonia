using AvaloniaEdit.Document;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>The diagrams that are shown below the code that describes them, where that is edited.</summary>
///<remarks>
/// Most of what a person writes isn't a diagram until the end of the line, or of the block. The diagram that the code described before stays until then,<br/>
/// as otherwise all that is below would jump up and down while they write. So this remembers what each block of code last described.
///</remarks>
sealed class DiagramsBesideTheirCode
{
   readonly TextDocument _document;

   ///<summary>What the code that starts at an anchor described when a diagram could last be drawn of it. The anchors move with the code as the document is edited.</summary>
   readonly List<(TextAnchor Start, string Description)> _latest = [];

   internal DiagramsBesideTheirCode(TextDocument document) => _document = document;

   ///<summary>What to show below <paramref name="code"/>, of which <paramref name="drawn"/> comes: the diagram, or why there is none, over the one that there was before if there was any.</summary>
   internal IReadOnlyList<RenderedBlock> Below(CodeBlock code, DrawnDiagram drawn)
   {
      if(drawn.IsDrawn)
      {
         Remember(code);
         return [new DiagramBlock(code)];
      }

      var error = new DiagramErrorBlock(code, drawn.Error);
      return DescribedBefore(code) is {} before ? [DiagramBlock.Outdated(code, before), error] : [error];
   }

   void Remember(CodeBlock code)
   {
      _latest.RemoveAll(it => it.Start.IsDeleted || IsTheStartOf(code, it.Start));
      _latest.Add((_document.CreateAnchor(code.Source.Start), code.Text.Value));
   }

   ///<summary>Null when it hasn't been a diagram before.</summary>
   string? DescribedBefore(CodeBlock code) => _latest.Where(it => IsTheStartOf(code, it.Start)).Select(it => it.Description).FirstOrDefault();

   static bool IsTheStartOf(CodeBlock code, TextAnchor anchor) => !anchor.IsDeleted && anchor.Offset == code.Source.Start;
}
