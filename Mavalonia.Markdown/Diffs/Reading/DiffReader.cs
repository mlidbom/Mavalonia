namespace Mavalonia.Markdown.Diffs.Reading;

///<summary>Reads the <see cref="DiffHunk"/>s of a unified diff.</summary>
///<remarks>
/// What people and AIs write by hand is read too: with no lines that say which file and which lines it is, with wrong counts of lines, and without the space before the lines that weren't changed.
///</remarks>
sealed class DiffReader
{
   readonly IReadOnlyList<DiffSourceLine> _lines;

   ///<summary>The index of the line to read next.</summary>
   int _next;

   DiffReader(string code) => _lines = [..DiffSourceLine.Split(code)];

   internal static IReadOnlyList<DiffHunk> ReadHunks(string code)
   {
      var reader = new DiffReader(code);
      var hunks = new List<DiffHunk>();
      while(!reader.IsAtEnd) hunks.AddRange(reader.ReadHunksOfFile());
      return hunks;
   }

   List<DiffHunk> ReadHunksOfFile()
   {
      var file = ReadFile();
      SkipEmptyLines();
      var hunks = new List<DiffHunk>();
      do
      {
         var header = IsAtHunkHeader ? DiffHunkHeader.Parse(ReadLine().Text) : null;
         var lines = ReadLinesOfHunk(header);
         var isFirst = hunks.Count == 0;
         if(lines.Count > 0 || isFirst && file.IsNamed) hunks.Add(file.CreateHunk(header, lines, isFirst)); // One without lines is of a file that was only renamed.
      } while(IsAtHunkHeader);

      return hunks;
   }

   ///<summary>Reads what is said of a file above its hunks, if anything is.</summary>
   DiffFile ReadFile()
   {
      var file = IsAtGitLine ? ReadGitLines() : DiffFile.Unnamed;
      return IsAtNameLines ? DiffFile.ParseNameLines(ReadLine(), ReadLine()) : file;
   }

   DiffFile ReadGitLines()
   {
      var file = DiffFile.ParseGitLine(ReadLine());
      while(!IsAtEnd && !IsAtGitLine && !IsAtNameLines && !IsAtHunkHeader) file = file.WithGitDetail(ReadLine());
      return file;
   }

   ///<param name="header">Null when the hunk has none.</param>
   IReadOnlyList<DiffLine> ReadLinesOfHunk(DiffHunkHeader? header)
   {
      var lines = new List<DiffSourceLine>();
      while(!IsAtEnd && !IsAtHunkHeader && !IsAtGitLine && !IsAtNextFile()) lines.Add(ReadLine());
      return DiffHunkLines.Read(lines);

      bool IsAtNextFile() => IsAtNameLines && (header is null && lines.Count == 0 || IsHunkHeaderAt(_next + 2)); // A removed line and an added one can look as the names of a file do.
   }

   void SkipEmptyLines()
   {
      while(!IsAtEnd && _lines[_next].IsEmpty) _next++;
   }

   DiffSourceLine ReadLine() => _lines[_next++];

   bool IsAtEnd => _next == _lines.Count;

   bool IsAtGitLine => !IsAtEnd && DiffFile.IsGitLine(_lines[_next]);

   bool IsAtNameLines => _next + 1 < _lines.Count && DiffFile.AreNameLines(_lines[_next], _lines[_next + 1]);

   bool IsAtHunkHeader => IsHunkHeaderAt(_next);

   bool IsHunkHeaderAt(int index) => index < _lines.Count && DiffHunkHeader.IsHeader(_lines[index].Text);
}
