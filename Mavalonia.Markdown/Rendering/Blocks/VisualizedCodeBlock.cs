using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering.Blocks;

///<summary>Code that is shown as its visualization: the diagram that it describes, or the two sides of the change that it says. All of that stands for all of the code, so it's selected as a whole. It's copied as the code, with its fences in the markdown.</summary>
abstract class VisualizedCodeBlock : CodeBlock
{
   ///<param name="code">The code.</param>
   ///<param name="visualized">The text that is visualized: that of the code, or what it was before.</param>
   private protected VisualizedCodeBlock(CodeBlock code, string visualized) : base(code.Containers, RenderedText.StandingFor(code.Text.Source, visualized, new TextFormatting(TextFormats.Code)), code.Source, code.Language, hasNoLine: false)
   {
      Code = code;
      EndOfTheOpeningFence = code.EndOfTheOpeningFence;
      IsEndedByAFence = code.IsEndedByAFence;
   }

   ///<summary>The visualization of <paramref name="code"/>, which <see cref="CodeBlock.CanBeVisualized"/>.</summary>
   internal static VisualizedCodeBlock Of(CodeBlock code) => code.DescribesDiagram ? new DiagramBlock(code) : new DiffBlock(code);

   ///<summary>The code that it's shown in place of, or below while a person writes that.</summary>
   internal CodeBlock Code { get; }
}
