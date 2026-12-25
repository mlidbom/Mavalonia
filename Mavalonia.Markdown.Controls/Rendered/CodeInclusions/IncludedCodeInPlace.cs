using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered.CodeInclusions;

///<summary>Markdown as a <see cref="MarkdownView"/> displays it: with the code that its lines include in place of those lines, as far as it is loaded.</summary>
sealed class IncludedCodeInPlace
{
   readonly ReplacedRanges _replacedLines;

   ///<param name="markdown">The markdown, with the lines.</param>
   ///<param name="codeOf">The code that a line includes. Null while it isn't loaded.</param>
   internal IncludedCodeInPlace(RenderedMarkdown markdown, Func<CodeInclusion, IncludedCode?> codeOf)
   {
      Markdown = markdown;
      Displayed = markdown.WithIncludedCode(codeOf);
      _replacedLines = new ReplacedRanges([..markdown.Blocks.Zip(Displayed.Blocks).Where(it => it.Second is IncludedCodeBlock).Select(it => (RangeOf(it.First), it.Second.Text.Length))]);

      PlainTextRange RangeOf(RenderedBlock line) => markdown.PlainText.RangeOf(new PartOfABlock(line, 0, line.Text.Length));
   }

   internal RenderedMarkdown Markdown { get; }

   ///<summary><see cref="Markdown"/> itself when no code is in place of any line.</summary>
   internal RenderedMarkdown Displayed { get; }

   ///<inheritdoc cref="ReplacedRanges.Displayed(PlainTextRange)"/>
   internal PlainTextRange RangeDisplayed(PlainTextRange range) => _replacedLines.Displayed(range);
}
