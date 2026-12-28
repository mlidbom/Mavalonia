using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering.Blocks;

///<summary>Code that is shown as the diagram that it describes. All of the diagram stands for all of the code, so it's selected as a whole. It's copied as the code, with its fences in the markdown.</summary>
sealed class DiagramBlock : CodeBlock
{
   ///<summary>The diagram that <paramref name="code"/> describes.</summary>
   internal DiagramBlock(CodeBlock code) : this(code, code.Text.Value) {}

   DiagramBlock(CodeBlock code, string description) : base(code.Containers, RenderedText.StandingFor(code.Text.Source, description, new TextFormatting(TextFormats.Code)), code.Source, code.Language, hasNoLine: false)
   {
      Code = code;
      EndOfTheOpeningFence = code.EndOfTheOpeningFence;
      IsEndedByAFence = code.IsEndedByAFence;
   }

   ///<summary>The code that it's shown in place of, or below while a person writes that.</summary>
   internal CodeBlock Code { get; }

   ///<summary>The diagram of <paramref name="descriptionBefore"/>, which <paramref name="code"/> was before it became code that no diagram can be drawn of.</summary>
   internal static DiagramBlock Outdated(CodeBlock code, string descriptionBefore) => new(code, descriptionBefore) { IsOutdated = true };

   ///<summary>Whether the code has become another since.</summary>
   internal bool IsOutdated { get; private init; }
}
