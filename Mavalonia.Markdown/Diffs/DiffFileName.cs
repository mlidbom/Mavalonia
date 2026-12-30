using Mavalonia.Markdown.Diffs.Reading;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Diffs;

///<summary>The name of a file, without what isn't of it where it's written, such as the <c>a/</c> that git writes before it.</summary>
sealed class DiffFileName : IDiffText
{
   readonly IReadOnlyList<WrittenChar> _chars;

   DiffFileName(IReadOnlyList<WrittenChar> chars)
   {
      _chars = chars;
      Text = string.Concat(chars.Select(it => it.Value));
   }

   ///<param name="written">What the diff has where the name is. Programs other than git write after a tab when the file was changed.</param>
   ///<param name="start">The index of its first char in the code that the diff is read from.</param>
   internal static DiffFileName Read(string written, int start)
   {
      var name = written.Split('\t')[0].Trim();
      var startOfName = start + written.IndexOf(name, StringComparison.Ordinal);
      return new DiffFileName(QuotedNameReader.IsQuoted(name) ? [..new QuotedNameReader(name, startOfName).ReadChars()] : [..name.Select((it, index) => new WrittenChar(it, startOfName + index, startOfName + index + 1))]);
   }

   public string Text { get; }

   internal bool IsEmpty => _chars.Count == 0;

   ///<remarks>Only of a name that isn't empty, as is <see cref="End"/>.</remarks>
   public int Start => _chars[0].Start;

   public int End => _chars[^1].End;

   ///<summary>The name without its first <paramref name="count"/> chars.</summary>
   internal DiffFileName Skip(int count) => new([.._chars.Skip(count)]);

   public (int Start, int Length) FindShown(int start, int end)
   {
      var first = _chars.BinarySearchForTheFirst(it => it.End > start);
      return (first, _chars.BinarySearchForTheFirst(it => it.Start >= end) - first);
   }

   ///<param name="Value">A char of the name.</param>
   ///<param name="Start">The index in the code of the first char that it's written with, which can be more than one: see <see cref="QuotedNameReader"/>.</param>
   ///<param name="End">The index after that of the last.</param>
   internal readonly record struct WrittenChar(char Value, int Start, int End);
}
