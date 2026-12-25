using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering.Blocks;

///<summary>The code that a <see cref="CodeInclusionLine"/> includes. All of it stands for that line in the markdown, so it's selected and copied as a whole.</summary>
sealed class IncludedCodeBlock : CodeBlock
{
   internal IncludedCodeBlock(CodeInclusionLine line, IncludedCode code) : base(line.Containers, TextOf(code, line.Text.Source), line.Source, LanguageOf(code), hasNoLine: false) => Code = code;

   internal IncludedCode Code { get; }

   ///<summary>Not when it says why there's none.</summary>
   internal override bool HasCode => !Code.IsMissing;

   ///<summary>Why there's no code isn't code in any language.</summary>
   static string LanguageOf(IncludedCode code) => code.IsMissing ? "" : code.Inclusion.Language;

   ///<summary>Why there's no code is drawn as faintly as the line is.</summary>
   static RenderedText TextOf(IncludedCode code, SourceRange line)
   {
      var formatting = new TextFormatting(TextFormats.Code) { IsShownAsSource = code.IsMissing };
      return new RenderedText([..code.Text.Select(it => new RenderedChar(it, line, formatting))], [], line);
   }
}
