using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering.Blocks;

///<summary>Code that is shown as the diagram that it describes. All of the diagram stands for all of the code, so it's selected as a whole. It's copied as the code.</summary>
sealed class DiagramBlock : CodeBlock
{
   ///<summary>The diagram that <paramref name="code"/> describes.</summary>
   internal DiagramBlock(CodeBlock code) : this(code, code.Text.Value) {}

   DiagramBlock(CodeBlock code, string description) : base(code.Containers, TextOf(description, code.Text.Source), code.Source, code.Language, hasNoLine: false) {}

   ///<summary>The diagram of <paramref name="descriptionBefore"/>, which <paramref name="code"/> was before it became code that no diagram can be drawn of.</summary>
   internal static DiagramBlock Outdated(CodeBlock code, string descriptionBefore) => new(code, descriptionBefore) { IsOutdated = true };

   ///<summary>Whether the code has become another since.</summary>
   internal bool IsOutdated { get; private init; }

   static RenderedText TextOf(string description, SourceRange code)
   {
      var formatting = new TextFormatting(TextFormats.Code);
      return new RenderedText([..description.Select(it => new RenderedChar(it, code, formatting))], [], code);
   }
}
