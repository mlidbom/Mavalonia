using Markdig.Syntax;
using Mavalonia.Markdown.CodeInclusions;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>A line that includes code, among the blocks that Markdig parses.</summary>
class MarkdigCodeInclusion : LeafBlock
{
   internal MarkdigCodeInclusion(CodeInclusionParser parser, CodeInclusion inclusion) : base(parser) => Inclusion = inclusion;

   internal CodeInclusion Inclusion { get; }
}
