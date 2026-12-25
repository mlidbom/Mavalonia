using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.CodeInclusions;

///<summary>Markdown as a <c>MarkdownView</c> displays it: with the code that its lines include in place of those lines, as far as it's known.</summary>
sealed class IncludedCodeInPlace
{
   readonly RenderedMarkdown _original;
   readonly IReadOnlyList<IncludedCode?> _codeOfTheLines;
   readonly ReplacedRanges _replacedLines;

   ///<param name="original">The markdown, with the lines.</param>
   ///<param name="codeOf">The code that a line includes. Null while it isn't known.</param>
   internal IncludedCodeInPlace(RenderedMarkdown original, Func<CodeInclusion, IncludedCode?> codeOf)
   {
      _original = original;
      _codeOfTheLines = CodeOfTheLinesOf(original, codeOf);

      var remaining = new Queue<IncludedCode?>(_codeOfTheLines);
      var replaced = new List<(PlainTextRange Range, int LengthDisplayed)>();
      Applied = _codeOfTheLines.Any(it => it is not null) ? original.With([..original.Blocks.Select(CodeInPlaceOf)]) : original;
      _replacedLines = new ReplacedRanges(replaced);

      RenderedBlock CodeInPlaceOf(RenderedBlock block)
      {
         if(block is not CodeInclusionLine line || remaining.Dequeue() is not {} code) return block;

         replaced.Add((original.PlainText.RangeOf(new PartOfABlock(line, 0, line.Text.Length)), code.Text.Length));
         return new IncludedCodeBlock(line, code);
      }
   }

   static List<IncludedCode?> CodeOfTheLinesOf(RenderedMarkdown markdown, Func<CodeInclusion, IncludedCode?> codeOf) => [..markdown.CodeInclusions.Select(codeOf)];

   ///<summary>The markdown with the code in place of the lines. The original itself when no code is.</summary>
   internal RenderedMarkdown Applied { get; }

   ///<summary>Whether another of <paramref name="original"/> and <paramref name="codeOf"/> would be the same, so that <see cref="Applied"/> needn't be laid out anew.</summary>
   internal bool IsOf(RenderedMarkdown original, Func<CodeInclusion, IncludedCode?> codeOf) => original == _original && CodeOfTheLinesOf(original, codeOf).SequenceEqual(_codeOfTheLines);

   ///<inheritdoc cref="ReplacedRanges.Displayed(PlainTextRange)"/>
   internal PlainTextRange Displayed(PlainTextRange range) => _replacedLines.Displayed(range);
}
