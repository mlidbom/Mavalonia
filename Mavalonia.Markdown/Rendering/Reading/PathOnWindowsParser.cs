using Markdig.Helpers;
using Markdig.Parsers;
using Markdig.Parsers.Inlines;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>Has Markdig read each backslash of a <see cref="PathOnWindows"/>, and the punctuation after it, as text. Here we depart from CommonMark, to which they are an escape.</summary>
///<remarks>
/// Only a backslash that stands alone is read so: of two or more in a row, all but the first two of <c>\\server\</c> are left to be read as CommonMark says. So <c>C:\Dev\\_a</c> shows one.<br/>
/// The markup that a path is in can end right after its last backslash, as in <c>**C:\Dev\**</c>. No markup starts there, so <c>C:\a\*, D:\b\*</c> has none.
/// </remarks>
class PathOnWindowsParser : InlineParser
{
   const char Separator = PathOnWindows.Separator;
   const char Pipe = '|';
   const char Asterisk = '*';

   internal PathOnWindowsParser() => OpeningCharacters = [Separator, Asterisk, '_', '~'];

   public override bool Match(InlineProcessor processor, ref StringSlice slice) => slice.CurrentChar == Separator ? MatchSeparators(processor, ref slice) : MatchDelimitersAfterAPath(processor, ref slice);

   bool MatchSeparators(InlineProcessor processor, ref StringSlice slice)
   {
      if(PathAt(slice.Start, processor, slice) is not {} path || EndOfTheSeparatorsShownAt(slice.Start, slice.Text, path) is not {} endOfSeparators) return false;

      AddText(upTo: EndOfThePunctuationAt(endOfSeparators, slice.Text, path), processor, ref slice);
      return true;
   }

   static void AddText(int upTo, InlineProcessor processor, ref StringSlice slice)
   {
      processor.Inline = new LiteralInline(new StringSlice(slice.Text, slice.Start, upTo - 1))
                         {
                            Span = new SourceSpan(processor.GetSourcePosition(slice.Start, out var line, out var column), processor.GetSourcePosition(upTo - 1)),
                            Line = line,
                            Column = column
                         };
      slice.Start = upTo;
   }

   ///<summary>Null when the backslashes at <paramref name="start"/> are to be read as CommonMark says.</summary>
   static int? EndOfTheSeparatorsShownAt(int start, string text, PathOnWindows path)
   {
      if(StandsAlone(start, text)) return start + 1;

      var isTheStartOfAServer = start == path.Start && text[start + 2] != Separator;
      return isTheStartOfAServer ? start + 2 : null;
   }

   static bool StandsAlone(int separator, string text) => (separator == 0 || text[separator - 1] != Separator) && (separator + 1 == text.Length || text[separator + 1] != Separator);

   ///<summary>A pipe right after the path is text too, so that in a table it doesn't end the cell: see <see cref="TableCellEX.TakeTheBackslashOutOfEscapedPipesAfterPaths"/>.</summary>
   static int EndOfThePunctuationAt(int start, string text, PathOnWindows path)
   {
      if(start == path.End) return start < text.Length && text[start] == Pipe ? start + 1 : start;

      var end = start;
      while(end < path.End && text[end] != Separator && text[end].IsAsciiPunctuation()) end++;
      return end;
   }

   ///<summary>Delimiters such as <c>**</c> right after the last backslash of a path end the markup that the path is in. When it's in none, they are text.</summary>
   bool MatchDelimitersAfterAPath(InlineProcessor processor, ref StringSlice slice)
   {
      if(!IsRightAfterTheLastSeparatorOfAPath(processor, slice)) return false;

      var afterDelimiters = slice;
      if(IsInMarkupOf(slice.CurrentChar, processor) && processor.Parsers.FindExact<EmphasisInlineParser>()!.Match(processor, ref afterDelimiters))
      {
         ((EmphasisDelimiterInline)processor.Inline!).Type = DelimiterType.Close;
         slice = afterDelimiters;
      }
      else
         AddText(upTo: EndOfTheRunAt(slice.Start, slice), processor, ref slice);

      return true;
   }

   bool IsRightAfterTheLastSeparatorOfAPath(InlineProcessor processor, StringSlice slice)
   {
      var last = slice.Start - 1;
      return last >= 0 && slice.Text[last] == Separator && StandsAlone(last, slice.Text) && PathAt(last, processor, slice) is {} path && path.End == slice.Start;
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

   static int EndOfTheRunAt(int start, StringSlice slice)
   {
      var end = start;
      while(end <= slice.End && slice.Text[end] == slice.Text[start]) end++;
      return end;
   }

   PathOnWindows? PathAt(int index, InlineProcessor processor, StringSlice slice)
   {
      if(processor.ParserStates[Index] is not PathsInAWord paths || !paths.AreInTheWordAt(index)) processor.ParserStates[Index] = paths = new PathsInAWord(slice.Text, index);
      return paths.At(index);
   }
}
