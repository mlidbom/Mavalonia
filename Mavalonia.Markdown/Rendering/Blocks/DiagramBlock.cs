namespace Mavalonia.Markdown.Rendering.Blocks;

///<summary>Code that is shown as the diagram that it describes.</summary>
sealed class DiagramBlock : VisualizedCodeBlock
{
   ///<summary>The diagram that <paramref name="code"/> describes.</summary>
   internal DiagramBlock(CodeBlock code) : this(code, code.Text.Value) {}

   DiagramBlock(CodeBlock code, string description) : base(code, description) {}

   ///<summary>The diagram of <paramref name="descriptionBefore"/>, which <paramref name="code"/> was before it became code that no diagram can be drawn of.</summary>
   internal static DiagramBlock Outdated(CodeBlock code, string descriptionBefore) => new(code, descriptionBefore) { IsOutdated = true };

   ///<summary>Whether the code has become another since.</summary>
   internal bool IsOutdated { get; private init; }
}
