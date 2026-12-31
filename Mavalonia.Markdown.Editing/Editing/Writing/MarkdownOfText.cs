using System.Text.RegularExpressions;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Writing;

///<summary>Writes text that isn't markdown as markdown that shows it. What looks like markup in it must not become that.</summary>
///<remarks>
/// Most of what could be markup isn't where it is, such as the asterisk of <c>2 * 3</c>, and looks better unescaped. So as little as possible is escaped, and what comes of it is verified by rendering it.
/// </remarks>
static partial class MarkdownOfText
{
   ///<summary>Markdown that shows <paramref name="text"/>, lines of plain text, as they are: the lines between blank lines are a paragraph, and the blank lines stay.</summary>
   internal static string OfLines(string text) =>
      string.Concat(BlankLines().Split(text.ReplaceLineEndings("\n")).Select((part, number) => IsBlankLines(number) || part.Length == 0 ? part : InAParagraph(FormattedText.Typed(part, TextFormatting.None))));

   ///<summary>Whether the part number <paramref name="number"/> of what <see cref="BlankLines"/> splits is what it splits at, as every other part is.</summary>
   static bool IsBlankLines(int number) => number % 2 == 1;

   ///<summary>The blank lines between paragraphs, and those before the first and after the last, with the line breaks around them.</summary>
   [GeneratedRegex(@"(^\s*\n|\n\s*\n|\n\s*$)")]
   private static partial Regex BlankLines();

   internal static string InAParagraph(FormattedText text) => FirstWayThatLooksRight(text, it => it, it => it is Paragraph, MarkdownDialect.ForEditing);

   internal static string InAHeading(int level, FormattedText text) => FirstWayThatLooksRight(text, it => new string('#', level) + " " + it, it => it is Heading heading && heading.Level == level, MarkdownDialect.ForEditing);

   internal static string InACell(FormattedText text) => InACell(text, MarkdownDialect.ForEditing);

   ///<param name="text">The text.</param>
   ///<param name="dialect">What the cell is read as: with the objects that are in <paramref name="text"/>.</param>
   internal static string InACell(FormattedText text, MarkdownDialect dialect)
   {
      const string delimiterRow = "\n|---|";
      return FirstWayThatLooksRight(text, it => $"| {it} |{delimiterRow}", it => it is TableCell, dialect)[2..^(2 + delimiterRow.Length)];
   }

   ///<summary>Some formatting has no markdown that shows it, such as that of the quoted word of <c>a"b"c</c>. Then the text is written without any.</summary>
   static string FirstWayThatLooksRight(FormattedText text, Func<string, string> inTheBlock, Func<RenderedBlock, bool> isTheBlock, MarkdownDialect dialect)
   {
      return WaysThatLookRight(text).FirstOrDefault() ?? WaysThatLookRight(text.WithoutFormatting).FirstOrDefault() ?? inTheBlock(text.WithoutFormatting.WithPunctuationEscaped.MarkdownWithoutFormatting);

      IEnumerable<string> WaysThatLookRight(FormattedText toWrite) => WaysToWrite(toWrite).Select(inTheBlock).Where(it => LooksRight(it, toWrite));

      bool LooksRight(string markdown, FormattedText written) => RenderedMarkdown.Of(markdown, dialect).Blocks is [{ Containers.Count: 0 } block] && isTheBlock(block) && written.LooksLike(block.Text);
   }

   static IEnumerable<string> WaysToWrite(FormattedText text) => WaysToEscape(text).SelectMany(InlineMarkdownWriter.WaysToWrite);

   static IEnumerable<FormattedText> WaysToEscape(FormattedText text)
   {
      yield return text;
      yield return text.WithTheStartOfItsLinesEscaped;
      yield return text.WithMarkupEscapedOutsidePaths;
      yield return text.WithMarkupEscapedOutsidePaths.WithTheStartOfItsLinesEscaped;
      yield return text.WithMarkupEscaped;
      yield return text.WithMarkupEscaped.WithTheStartOfItsLinesEscaped;
      yield return text.WithPunctuationEscaped;
   }
}
