using Markdig.Extensions.Tables;
using Markdig.Helpers;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>How the cells of a table that Markdig parses are read as GitHub reads them.</summary>
static class TableCellEX
{
   ///<summary>Others, such as a no-break space, it leaves.</summary>
   static readonly char[] WhiteSpaceThatMarkdigTakesAway = [' ', '\t', '\n', '\v', '\f', '\r'];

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

      ///<summary>The white space around the text of a cell isn't a part of it, but that inside the brackets of a link is. Markdig takes that away too, from a link that the cell starts or ends with. A bare URL is a link without brackets.</summary>
      ///<param name="markdown">The markdown that Markdig parsed.</param>
      internal void PutBackTheWhiteSpaceInsideLinks(string markdown)
      {
         foreach(var literal in @this.Descendants<LinkInline>().Where(it => !it.IsAutoLink).SelectMany(it => it.Descendants<LiteralInline>())) literal.Content = new StringSlice(WithTheWhiteSpaceAroundIt(literal));

         string WithTheWhiteSpaceAroundIt(LiteralInline literal)
         {
            var written = markdown.Substring(literal.Span.Start, literal.Span.Length);
            var writtenWithoutIt = written.Trim(WhiteSpaceThatMarkdigTakesAway);
            return writtenWithoutIt.Length == 0 ? written : written.Replace(writtenWithoutIt, literal.Content.ToString().Trim(WhiteSpaceThatMarkdigTakesAway), StringComparison.Ordinal);
         }
      }
   }
}
