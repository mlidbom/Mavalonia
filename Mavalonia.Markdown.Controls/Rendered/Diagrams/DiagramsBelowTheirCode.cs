using AvaloniaEdit.Document;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>The diagrams that are shown below the code that describes them, where that is edited.</summary>
///<remarks>
/// Most of what a person writes isn't a diagram until the end of the line, or of the block. The diagram that the code described before stays until then,<br/>
/// as otherwise all that is below would jump up and down while they write. So this remembers what each block of code last described.
///</remarks>
sealed class DiagramsBelowTheirCode
{
   readonly TextDocument _document;

   ///<summary>What the code that starts at an anchor described when a diagram could last be drawn of it. The anchors move with the code as the document is edited.</summary>
   readonly List<(TextAnchor Start, string Description)> _latest = [];

   internal DiagramsBelowTheirCode(TextDocument document) => _document = document;

   ///<summary>What to show below <paramref name="code"/>, of which <paramref name="drawn"/> comes, null while it isn't drawn yet: the diagram, or else the one that there was before, if there was any, with why there is none now over it.</summary>
   internal IReadOnlyList<RenderedBlock> Below(CodeBlock code, DrawnDiagram? drawn)
   {
      if(drawn is { IsDrawn: true })
      {
         Remember(code);
         return [new DiagramBlock(code)];
      }

      IReadOnlyList<RenderedBlock> before = DescribedBefore(code) is {} description ? [DiagramBlock.Outdated(code, description)] : [];
      return drawn?.Error is {} error ? [..before, new DiagramErrorBlock(code, error)] : before;
   }

   ///<summary>Nothing is below <paramref name="diagram"/>, which is shown in place of its code. It's remembered, for when somebody else changes the code into what is no diagram.</summary>
   internal IReadOnlyList<RenderedBlock> Below(DiagramBlock diagram)
   {
      Remember(diagram);
      return [];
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
