namespace Mavalonia.Markdown.Rendering;

///<summary>What we need to find in a markdown text, by its characters alone.</summary>
static class MarkdownTextEX
{
   static readonly char[] CharactersOfLineBreaks = ['\r', '\n'];

   extension(SourceRange range)
   {
      ///<summary>Includes both characters of a Windows line break wherever the range includes one of them.</summary>
      internal SourceRange IncludingWholeLineBreaksIn(string markdown) =>
         new(markdown.IsInsideALineBreak(range.Start) ? range.Start - 1 : range.Start,
             markdown.IsInsideALineBreak(range.End) ? range.End + 1 : range.End);

      ///<summary>What is in the range of <paramref name="text"/>.</summary>
      internal string In(string text) => text[range.Start..range.End];
   }

   extension(ReadOnlySpan<char> @this)
   {
      internal bool IsWhiteSpaceWithoutLineBreak() => @this.IndexOfAnyExcept(' ', '\t') < 0;
   }

   extension(string @this)
   {
      ///<summary>The offset of the first character of the line that <paramref name="offset"/> is on.</summary>
      internal int StartOfLineAt(int offset)
      {
         var searchFrom = @this.IsInsideALineBreak(offset) ? offset - 2 : offset - 1;
         return searchFrom < 0 ? 0 : @this.LastIndexOfAny(CharactersOfLineBreaks, searchFrom) + 1;
      }

      ///<summary>The offset after the last character of the line that <paramref name="offset"/> is on: before its line break, if it has one.</summary>
      internal int EndOfLineAt(int offset)
      {
         if(@this.IsInsideALineBreak(offset)) return offset - 1;
         return @this.IndexOfAny(CharactersOfLineBreaks, offset) is var lineBreak and >= 0 ? lineBreak : @this.Length;
      }

      ///<summary>The offset of the first character of the line after the one that <paramref name="offset"/> is on. Null when that is the last line.</summary>
      internal int? StartOfLineAfter(int offset)
      {
         var endOfLine = @this.EndOfLineAt(offset);
         if(endOfLine == @this.Length) return null;

         return @this.IsInsideALineBreak(endOfLine + 1) ? endOfLine + 2 : endOfLine + 1;
      }

      ///<summary>The offsets that the lines start at, from the one that <paramref name="startOfFirst"/> starts.</summary>
      internal IEnumerable<int> StartsOfLinesFrom(int startOfFirst)
      {
         for(int? startOfLine = startOfFirst; startOfLine is {} start; startOfLine = @this.StartOfLineAfter(start)) yield return start;
      }

      ///<summary>The offset after the last character of the line before the one that <paramref name="offset"/> is on, which must not be the first.</summary>
      internal int EndOfLineBefore(int offset) => @this.EndOfLineAt(@this.StartOfLineAt(offset) - 1);

      ///<summary>How far into its line <paramref name="offset"/> is.</summary>
      internal int ColumnAt(int offset) => offset - @this.StartOfLineAt(offset);

      ///<summary>Whether <paramref name="offset"/> is between the two characters of a line break of Windows.</summary>
      bool IsInsideALineBreak(int offset) => offset > 0 && offset < @this.Length && @this[offset - 1] == '\r' && @this[offset] == '\n';

      ///<summary>Whether there is a backslash right before <paramref name="offset"/> that isn't escaped itself. Of the backslashes in a row, each escapes the next or is escaped.</summary>
      internal bool HasUnescapedBackslashBefore(int offset) => (offset - 1 - @this.AsSpan(0, offset).LastIndexOfAnyExcept('\\')) % 2 == 1;

      ///<summary>The offset of the first character from <paramref name="offset"/> that isn't a space or a tab.</summary>
      internal int SkipSpaces(int offset)
      {
         while(offset < @this.Length && @this[offset] is ' ' or '\t') offset++;
         return offset;
      }

      ///<summary>The token that <paramref name="offset"/> is in or beside: all that is around it as far as white space, such as <c>(C:\Dev\_a).</c></summary>
      internal SourceRange TokenAt(int offset)
      {
         var (start, end) = (offset, offset);
         while(start > 0 && !char.IsWhiteSpace(@this[start - 1])) start--;
         while(end < @this.Length && !char.IsWhiteSpace(@this[end])) end++;
         return new SourceRange(start, end);
      }

      ///<summary>The dashes in a row that <paramref name="offset"/> is among or beside. Empty when there are none.</summary>
      internal SourceRange DashesAt(int offset)
      {
         var (start, end) = (offset, offset);
         while(start > 0 && @this[start - 1] == '-') start--;
         while(end < @this.Length && @this[end] == '-') end++;
         return new SourceRange(start, end);
      }

      ///<summary>The line break that the text uses.</summary>
      internal string LineBreak => @this.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
   }
}
