using System.Buffers;
using System.Globalization;
using System.Text;

namespace Mavalonia.Markdown.Diffs.Reading;

///<summary>
/// Reads the name of a file that git has written in quotes, as C has a string. Unless git is set up otherwise, it does that for each name with a letter that ASCII doesn't have:<br/>
/// it writes the bytes that the letter is in UTF-8, each as a backslash and three octal digits, such as <c>"a/Caf\303\251.md"</c> for <c>a/Café.md</c>.
///</summary>
sealed class QuotedNameReader
{
   ///<summary>That of a byte: the backslash and the digits.</summary>
   const int LengthOfByte = 4;

   const int MaxBytesOfRune = 4;

   readonly string _written;
   readonly int _start;

   ///<param name="name">One that <see cref="IsQuoted"/>.</param>
   ///<param name="start">The index of its first quote in the code that the diff is read from.</param>
   internal QuotedNameReader(string name, int start) => (_written, _start) = (name[1..^1], start + 1);

   internal static bool IsQuoted(string name) => name is ['"', .., '"'];

   ///<summary>Reads what is between the quotes.</summary>
   internal IEnumerable<DiffFileName.WrittenChar> ReadChars()
   {
      var index = 0;
      while(index < _written.Length)
      {
         var (shown, length) = ReadAt(index);
         foreach(var value in shown) yield return new DiffFileName.WrittenChar(value, _start + index, _start + index + length);
         index += length;
      }
   }

   ///<returns>What is written at <paramref name="index"/>, and how many chars that is written with. What a person couldn't see in a line, such as a tab, stays as it's written.</returns>
   (string Shown, int Length) ReadAt(int index)
   {
      if(Rune.DecodeFromUtf8(ReadBytesAt(index), out var rune, out var byteCount) == OperationStatus.Done && IsShownInLine(rune)) return (rune.ToString(), byteCount * LengthOfByte);

      return _written.AsSpan(index) is ['\\', '"' or '\\', ..] ? (_written.Substring(index + 1, 1), 2) : (_written.Substring(index, 1), 1);
   }

   ///<returns>The bytes that are written one after the other from <paramref name="index"/> on, as many as a <see cref="Rune"/> may have. Empty when none is written there.</returns>
   byte[] ReadBytesAt(int index)
   {
      return [..Enumerable.Range(0, MaxBytesOfRune).Select(it => FindByteAt(index + it * LengthOfByte)).TakeWhile(it => it is not null).Select(it => it!.Value)];

      byte? FindByteAt(int start) =>
         start < _written.Length && _written.AsSpan(start) is ['\\', >= '0' and <= '3' and var high, >= '0' and <= '7' and var middle, >= '0' and <= '7' and var low, ..]
            ? (byte)((high - '0') * 64 + (middle - '0') * 8 + (low - '0'))
            : null;
   }

   static bool IsShownInLine(Rune rune) => Rune.GetUnicodeCategory(rune) is not (UnicodeCategory.Control or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator);
}
