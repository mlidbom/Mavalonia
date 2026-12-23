using Markdig.Extensions.Tables;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>How the cells of a table that Markdig parses are read as GitHub reads them.</summary>
static class TableCellEX
{
   extension(TableCell @this)
   {
      ///<summary>In a cell, <c>\|</c> is a pipe that doesn't end the cell, in code too. Markdig leaves the backslash in the code.</summary>
      internal void TakeTheBackslashOutOfEscapedPipesInCode()
      {
         foreach(var code in @this.Descendants<CodeInline>()) code.Content = code.Content.Replace(@"\|", "|", StringComparison.Ordinal);
      }

      ///<summary>The only way to write a pipe in a cell is <c>\|</c>, so after a path such as <c>C:\Dev</c> too, its backslash isn't one of the path. Outside a table it is: see <see cref="SeparatorsOfPathsParser"/>.</summary>
      internal void TakeTheBackslashOutOfEscapedPipesAfterPaths()
      {
         foreach(var pipe in @this.Descendants<LiteralInline>().Where(it => it.Content.Match(@"\|")))
         {
            pipe.Content.SkipChar();
            pipe.IsFirstCharacterEscaped = true;
         }
      }
   }
}
