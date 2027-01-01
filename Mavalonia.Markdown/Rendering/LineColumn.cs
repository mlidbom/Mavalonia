namespace Mavalonia.Markdown.Rendering;

///<summary>A column of a line of markdown, and the character that is there. As CommonMark has it, a tab goes on to the next column that is a multiple of four, so several columns in a row can be in one tab.</summary>
///<param name="Offset">The offset of the character.</param>
///<param name="Number">How many columns are before it on its line.</param>
readonly record struct LineColumn(int Offset, int Number)
{
   internal const int ColumnsOfATab = 4;

   ///<summary>The first column of the character at <paramref name="offset"/>.</summary>
   internal static LineColumn At(string markdown, int offset)
   {
      var column = new LineColumn(markdown.StartOfLineAt(offset), 0);
      while(column.Offset < offset) column = column.AfterTheCharacter(markdown);
      return column;
   }

   ///<summary>The column with <paramref name="number"/> on the line that starts at <paramref name="startOfLine"/>, or the end of that line, when it's shorter.</summary>
   internal static LineColumn WithNumber(int number, string markdown, int startOfLine)
   {
      var column = new LineColumn(startOfLine, 0);
      for(var endOfLine = markdown.EndOfLineAt(startOfLine); column.Number < number && column.Offset < endOfLine;) column = column.AfterTheCharacter(markdown, upTo: number);
      return column;
   }

   internal LineColumn AfterTheCharacter(string markdown) => new(Offset + 1, markdown[Offset] == '\t' ? Number + ColumnsOfATab - Number % ColumnsOfATab : Number + 1);

   ///<summary>As the other, but no further than to the column with the number <paramref name="upTo"/>, which may be in a tab.</summary>
   LineColumn AfterTheCharacter(string markdown, int upTo) => AfterTheCharacter(markdown) is var after && after.Number <= upTo ? after : this with { Number = upTo };

   ///<summary>The column after the spaces and tabs from here on, but at most <paramref name="columns"/> further in.</summary>
   internal LineColumn SkipSpaces(string markdown, int columns)
   {
      var (column, last) = (this, Number + columns);
      while(column.Number < last && column.IsAtASpace(markdown)) column = column.AfterTheCharacter(markdown, upTo: last);
      return column;
   }

   ///<summary>The column <paramref name="columns"/> further in. Null when something else than spaces and tabs is before it, or the line ends there.</summary>
   internal LineColumn? SkipAllOf(string markdown, int columns) => SkipSpaces(markdown, columns) is var column && column.Number == Number + columns ? column : null;

   ///<summary>Whether a space or a tab is there.</summary>
   internal bool IsAtASpace(string markdown) => Offset < markdown.Length && markdown[Offset] is ' ' or '\t';

   ///<summary>How many columns are left of the tab that it is inside. None, when it is at the start of a character.</summary>
   internal int ColumnsLeftOfATab(string markdown) => Offset < markdown.Length && markdown[Offset] == '\t' && At(markdown, Offset).Number < Number ? AfterTheCharacter(markdown).Number - Number : 0;
}
