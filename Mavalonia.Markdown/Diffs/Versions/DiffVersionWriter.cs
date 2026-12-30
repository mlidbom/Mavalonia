using Mavalonia.Markdown.Differences;
using Mavalonia.Markdown.Differences.Versions;
using Mavalonia.Markdown.Editing.Writing;

namespace Mavalonia.Markdown.Diffs.Versions;

///<summary>Writes a <see cref="DiffVersion"/>, hunk by hunk.</summary>
sealed class DiffVersionWriter
{
   readonly DifferenceKind _ownLines;
   readonly List<string> _blocks = [];

   ///<summary>How many lines a person sees of what is written so far.</summary>
   int _lineCount;

   ///<summary>What a fence says of code in the file that is being written: the extension of that, which the language is found by.</summary>
   string _language = "";

   readonly List<DiffVersion.WrittenPart> _writtenParts = [];

   ///<param name="ownLines">The lines that only this version has: those that were removed, or those that were added.</param>
   internal DiffVersionWriter(DifferenceKind ownLines) => _ownLines = ownLines;

   ///<summary>What is written.</summary>
   internal DiffVersion CreateVersion() => new(string.Join("\n\n", _blocks), _writtenParts);

   ///<summary>Writes what this version has of <paramref name="hunk"/>: a header that says where it is, and its lines.</summary>
   ///<param name="hunk">The hunk.</param>
   ///<param name="side">Where it is in this version.</param>
   ///<returns>The lines of the header. Empty when the diff doesn't say where the hunk is, and when there is no such file in this version.</returns>
   internal LineSpan Write(DiffHunk hunk, DiffHunkSide side)
   {
      var lines = hunk.Lines.Where(it => it.Kind == DifferenceKind.Unchanged || it.Kind == _ownLines).ToList();
      if(side.File is {} file)
      {
         _language = Path.GetExtension(file.Text).TrimStart('.');
         _writtenParts.Add(new DiffVersion.WrittenPart(file.Start, file.Text.Length, _lineCount)); // The first line of the header.
      }

      var header = WriteHeader([..DescribeFile(side), ..DescribePlace(side, lines.Count)]);
      if(lines.Count > 0) WriteCode(lines);
      return header;
   }

   LineSpan WriteHeader(IReadOnlyList<string> lines)
   {
      if(lines.Count > 0) _blocks.Add(string.Join("\\\n", lines));
      return AddLines(lines.Count);
   }

   void WriteCode(IReadOnlyList<DiffLine> lines)
   {
      var code = string.Join('\n', lines.Select(it => it.Text.ReplaceLineEndings(" "))); // Such as a form feed in the middle of a line, which would be the end of one in markdown.
      _blocks.Add(string.Join('\n', MarkdownOfCode.Lines(code, _language)));
      var written = AddLines(lines.Count);
      _writtenParts.AddRange(lines.Select((line, index) => new DiffVersion.WrittenPart(line.Start, line.Text.Length, written.Start + index)));
   }

   ///<returns>The <paramref name="count"/> lines that are after those written before.</returns>
   LineSpan AddLines(int count)
   {
      var added = new LineSpan(_lineCount, count);
      _lineCount = added.End;
      return added;
   }

   static IEnumerable<string> DescribeFile(DiffHunkSide side) => side.File is {} file ? [$"**{MarkdownOfCode.InLine(file.Text)}**"] : [];

   static IEnumerable<string> DescribePlace(DiffHunkSide side, int lineCount) => (side.FirstLine, lineCount) switch
   {
      (null, _) => [],
      ({} before, 0) => [$"After line {before}"],
      ({} only, 1) => [$"Line {only}"],
      ({} first, _) => [$"Lines {first}–{first + lineCount - 1}"]
   };
}
