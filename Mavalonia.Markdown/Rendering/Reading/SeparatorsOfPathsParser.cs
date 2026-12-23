using Markdig.Helpers;
using Markdig.Parsers;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>Has Markdig read each backslash of a <see cref="PathOnWindows"/>, and the punctuation after it, as text. Here we depart from CommonMark, to which they are an escape.</summary>
///<remarks>The backslashes that <see cref="PathsOnWindows.IsShownSeparatorAt"/> isn't true of are left to be read as CommonMark says. So <c>C:\Dev\\_a</c> shows one.</remarks>
class SeparatorsOfPathsParser : InlineParser
{
   const char Pipe = '|';

   internal SeparatorsOfPathsParser() => OpeningCharacters = [PathOnWindows.Separator];

   public override bool Match(InlineProcessor processor, ref StringSlice slice)
   {
      var paths = PathsInAToken.At(slice.Start, slice, processor, this);
      if(!paths.IsShownSeparatorAt(slice.Start)) return false;

      var endOfThePath = paths.EndOfThePathAt(slice.Start)!.Value;
      var end = slice.Start;
      while(paths.IsShownSeparatorAt(end)) end++;

      processor.ReadAsText(ref slice, end: end == endOfThePath ? EndOfThePipeAfterThePath(slice.Text, end) : EndOfThePunctuation(slice.Text, end, endOfThePath));
      return true;
   }

   ///<summary>So that in a table it doesn't end the cell: see <see cref="TableCellEX.TakeTheBackslashOutOfEscapedPipesAfterPaths"/>.</summary>
   static int EndOfThePipeAfterThePath(string text, int start) => start < text.Length && text[start] == Pipe ? start + 1 : start;

   static int EndOfThePunctuation(string text, int start, int endOfThePath)
   {
      var end = start;
      while(end < endOfThePath && text[end] != PathOnWindows.Separator && text[end].IsAsciiPunctuation()) end++;
      return end;
   }
}
