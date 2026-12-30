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
      for(var index = _parts.BinarySearchForTheFirst(it => it.Code.End > diffCode.Start); index < _parts.Count && _parts[index].Code.Start < diffCode.End; index++)
      {
         var (code, line) = _parts[index];
         var (start, length) = code.FindShown(Math.Max(diffCode.Start, code.Start), Math.Min(diffCode.End, code.End));
         if(length > 0) yield return new PlainTextRange(Lines[line].Range.Start + start, length);
      }
   }

   ///<param name="Code">A part of the code of the diff.</param>
   ///<param name="Line">The index of the one of the <see cref="RenderedVersion.Lines"/> that shows it.</param>
   internal readonly record struct WrittenPart(IDiffText Code, int Line);
}
