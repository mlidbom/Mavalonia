using Markdig.Extensions.Yaml;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;
using CodeBlock = Mavalonia.Markdown.Rendering.Blocks.CodeBlock;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>Reads YAML front matter, as a block of YAML code: the lines between the <c>---</c> that the text starts with and the next line that is <c>---</c> or <c>...</c>.</summary>
static class FrontMatterReader
{
   const string Language = "yaml";

   static readonly TextFormatting Formatting = new(TextFormats.Code);

   internal static CodeBlock Read(string markdown, YamlFrontMatterBlock frontMatter)
   {
      var startOfTheLastLine = markdown.StartOfLineAt(frontMatter.Span.End);
      var lines = markdown.StartsOfLinesFrom(markdown.StartOfLineAfter(0)!.Value)
                          .TakeWhile(it => it < startOfTheLastLine)
                          .Select(it => new SourceRange(it, markdown.EndOfLineAt(it)))
                          .ToList();

      var text = lines.Count == 0 ? RenderedText.EmptyAt(markdown.EndOfLineAt(0)) : TextOfLines.Read(markdown, lines, Formatting);
      return new CodeBlock(BlockContainers.None, text, new SourceRange(0, markdown.EndOfLineAt(startOfTheLastLine)), Language, hasNoLine: lines.Count == 0);
   }
}
