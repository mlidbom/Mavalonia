using System.Text.RegularExpressions;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Specifications;

///<summary>Lists that are indented with tabs, as the same lists indented with spaces, and what is rendered of either, for the two to be compared.</summary>
static partial class ExpandedTabs
{
   const int ColumnsOfATab = 4;

   ///<summary><paramref name="markdown"/>, with spaces in place of the tabs before the text of each line, up to the next column that is a multiple of four.</summary>
   internal static string In(string markdown) => string.Join('\n', markdown.Split('\n').Select(InALine));

   static string InALine(string line)
   {
      var indentation = Indentation().Match(line).Value;
      return indentation.Aggregate("", (expanded, character) => expanded + (character == '\t' ? new string(' ', ColumnsOfATab - expanded.Length % ColumnsOfATab) : character)) + line[indentation.Length..];
   }

   ///<summary>Spaces, tabs, the marks of quotes, and the markers of list items.</summary>
   [GeneratedRegex(@"^([ \t>]|([-*+]|\d+[.)])(?=[ \t]))*")]
   private static partial Regex Indentation();

   ///<summary>Each block with its text, and with each container that it's in by the number of the first block in that: so whether two blocks are in the same item can be told.</summary>
   internal static IReadOnlyList<string> Describe(RenderedMarkdown rendered)
   {
      return [..rendered.Blocks.Select(it => $"{string.Concat(it.Containers.OutermostFirst.Select(DescribeContainer))}{it.GetType().Name} \"{it.Text.Value}\"")];

      string DescribeContainer(BlockContainer container) => $"{(container as ListItem)?.ShownNumber ?? container.GetType().Name} of block {rendered.Blocks.Index().First(it => it.Item.IsInside(container)).Index} > ";
   }
}
