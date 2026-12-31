using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Validation;

///<summary>Finds the lines that include code that isn't there.</summary>
static class CodeInclusionValidator
{
   ///<returns>Null when the code is there.</returns>
   internal static async Task<BlockError?> FindErrorAsync(CodeInclusionLine line, ICodeFiles codeFiles)
   {
      var text = await codeFiles.TextOf(line.Inclusion.Path).ConfigureAwait(false);
      var included = IncludedCode.Of(line.Inclusion, text is null ? null : new CodeFile(text));
      return included.IsMissing ? new BlockError(line.Source.Start, $"{included.Text}.") : null;
   }
}
