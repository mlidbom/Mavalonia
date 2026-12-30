using Mavalonia.Markdown.Differences.Versions;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Diffs.Versions;

///<summary>The code of a <see cref="Diff"/>, as it was before the change or as it is after that, written as markdown.</summary>
sealed class DiffVersion : RenderedVersion
{
   readonly IReadOnlyList<WrittenPart> _parts;

   ///<param name="markdown">What is written.</param>
   ///<param name="parts">The names of files and the lines that this version has, in the order in which the diff has them.</param>
   internal DiffVersion(string markdown, IReadOnlyList<WrittenPart> parts) : base(markdown) => _parts = parts;

   ///<returns>Where this version has what of <paramref name="diffCode"/> it has: a range for each line of the version.</returns>
   ///<param name="diffCode">A part of the block whose text the diff was read from.</param>
   ///<remarks>It looks at the parts that <paramref name="diffCode"/> reaches into alone, so finding thousands of links is quick in a long diff too.</remarks>
   internal IEnumerable<PlainTextRange> Find(PartOfABlock diffCode)
   {
      for(var index = _parts.BinarySearchForTheFirst(it => it.End > diffCode.Start); index < _parts.Count && _parts[index].Start < diffCode.End; index++)
      {
         var part = _parts[index];
         var (start, end) = (Math.Max(diffCode.Start, part.Start), Math.Min(diffCode.End, part.End));
         if(start < end) yield return new PlainTextRange(Lines[part.Line].Range.Start + start - part.Start, end - start);
      }
   }

   ///<summary>A part of the code of the diff that is one of the <see cref="RenderedVersion.Lines"/>: the name of a file, or a line of that.</summary>
   ///<param name="Start">The index of its first char in the code.</param>
   ///<param name="Length">How many chars it has.</param>
   ///<param name="Line">The index of the line.</param>
   internal readonly record struct WrittenPart(int Start, int Length, int Line)
   {
      ///<summary>The index after that of its last char.</summary>
      internal int End => Start + Length;
   }
}
