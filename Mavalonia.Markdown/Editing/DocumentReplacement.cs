using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing;

///<summary>Text of a document that is replaced by other text. It tells where the lines that end before, in and after it end afterwards.</summary>
class DocumentReplacement
{
   readonly int _start;
   readonly string _removed;
   readonly string _inserted;
   readonly int _lengthOfSameStart;

   ///<param name="start">The offset of the text.</param>
   ///<param name="removed">The text that is replaced.</param>
   ///<param name="inserted">The text that takes its place.</param>
   internal DocumentReplacement(int start, string removed, string inserted)
   {
      _start = start;
      _removed = removed;
      _inserted = inserted;
      _lengthOfSameStart = removed.AsSpan().CommonPrefixLength(inserted);
   }

   int EndOfRemoved => _start + _removed.Length;

   ///<summary>Whether the character at <paramref name="offset"/> is replaced, also by the same one after others.</summary>
   internal bool HasReplaced(int offset) => _start + _lengthOfSameStart <= offset && offset < EndOfRemoved;

   ///<summary>Where the line that ends at <paramref name="endOfLine"/> ends afterwards. Null when its line break is gone.</summary>
   ///<remarks>With as many line breaks inserted as removed, each is the same as before.</remarks>
   internal int? MoveEndOfLine(int endOfLine)
   {
      if(endOfLine < _start + _lengthOfSameStart) return endOfLine;
      if(endOfLine >= EndOfRemoved) return endOfLine + _inserted.Length - _removed.Length;
      if(_removed.Count(it => it == '\n') != _inserted.Count(it => it == '\n')) return null;

      var number = _removed.AsSpan(0, endOfLine - _start).Count('\n');
      return _start + _inserted.StartsOfLinesFrom(0).Skip(number).Select(_inserted.EndOfLineAt).First();
   }
}
