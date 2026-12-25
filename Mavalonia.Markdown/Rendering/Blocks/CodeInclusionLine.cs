using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering.Blocks;

///<summary>A line that includes code from a file, such as <c>[!code-csharp[](file.cs#region)]</c>, shown as it is written, where the dialect reads it: see <see cref="MarkdownDialect.WithIncludedCode"/>.</summary>
///<remarks>The controls show the code too: a <c>MarkdownEditor</c> under the line, and a <c>MarkdownView</c> in place of it.</remarks>
public class CodeInclusionLine : SourceBlock
{
   internal CodeInclusionLine(BlockContainers containers, RenderedText text, CodeInclusion inclusion) : base(containers, text) => Inclusion = inclusion;

   internal CodeInclusion Inclusion { get; }

   internal override bool EndsWithItsLastLine => true;

   internal override bool IsTheSameKindAs(RenderedBlock other) => other is CodeInclusionLine;
}
