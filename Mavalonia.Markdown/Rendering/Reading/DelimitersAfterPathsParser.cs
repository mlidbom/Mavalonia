using Markdig.Helpers;
using Markdig.Parsers;
using Markdig.Parsers.Inlines;
using Markdig.Syntax.Inlines;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>Has Markdig read delimiters such as <c>**</c> right after the last backslash of a <see cref="PathOnWindows"/> as the end of the markup that the path is in, as in <c>**C:\Dev\**</c>.</summary>
///<remarks>When it's in none, they are text: no markup starts there, so <c>C:\a\*, D:\b\*</c> has none.</remarks>
class DelimitersAfterPathsParser : InlineParser
{
   const char Asterisk = '*';

   internal DelimitersAfterPathsParser() => OpeningCharacters = [Asterisk, '_', '~'];

   public override bool Match(InlineProcessor processor, ref StringSlice slice)
   {
      if(!IsRightAfterTheLastSeparatorOfAPath(slice, processor)) return false;

      if(!EndMarkup(processor, ref slice)) processor.ReadAsText(ref slice, EndOfTheDelimiters(slice));
      return true;
   }

   bool IsRightAfterTheLastSeparatorOfAPath(StringSlice slice, InlineProcessor processor)
   {
      var before = slice.Start - 1;
      if(before < 0 || slice.Text[before] != PathOnWindows.Separator) return false;

      var paths = PathsInAToken.At(before, slice, processor, this);
      return paths.IsShownSeparatorAt(before) && paths.EndOfThePathAt(before) == slice.Start;
   }

   ///<summary>False when there is no markup of these delimiters to end.</summary>
   static bool EndMarkup(InlineProcessor processor, ref StringSlice slice)
   {
      var afterTheDelimiters = slice; // Markdig moves it also when it finds that they are no markup.
      if(!IsInMarkupOf(slice.CurrentChar, processor) || !processor.Parsers.FindExact<EmphasisInlineParser>()!.Match(processor, ref afterTheDelimiters)) return false;

      ((EmphasisDelimiterInline)processor.Inline!).Type = DelimiterType.Close;
      slice = afterTheDelimiters;
      return true;
   }

   ///<summary>Whether there is markup of <paramref name="delimiter"/> that may be open. Until all of a text is parsed, Markdig has what follows a delimiter inside it.</summary>
   static bool IsInMarkupOf(char delimiter, InlineProcessor processor)
   {
      for(var inline = processor.Inline; inline is not null; inline = inline.Parent)
         if(inline is EmphasisDelimiterInline opening && opening.DelimiterChar == delimiter && opening.Type.HasFlag(DelimiterType.Open)) return !IsOfAnyFile(opening);

      return false;
   }

   ///<summary>Whether it's an asterisk such as that of <c>*.log</c>, so that <c>*.log in C:\a\*</c> has no markup.</summary>
   static bool IsOfAnyFile(EmphasisDelimiterInline delimiters) => delimiters is { DelimiterChar: Asterisk, DelimiterCount: 1, Content: var asterisk } && asterisk.Text[asterisk.End + 1] == '.';

   static int EndOfTheDelimiters(StringSlice slice)
   {
      var end = slice.Start;
      while(end <= slice.End && slice.Text[end] == slice.CurrentChar) end++;
      return end;
   }
}
