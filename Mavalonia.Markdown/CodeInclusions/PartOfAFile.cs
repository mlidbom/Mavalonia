namespace Mavalonia.Markdown.CodeInclusions;

///<summary>Which of the code in a file is included.</summary>
abstract class PartOfAFile
{
   ///<summary>The lines of <paramref name="file"/> that it is. Null when the file has no such part.</summary>
   internal abstract IReadOnlyList<LinesOfAFile>? In(CodeFile file);

   ///<summary>What there is none of when <see cref="In"/> finds nothing, such as <c>region or tag a</c>.</summary>
   internal abstract string Description { get; }

   ///<summary>All of the file.</summary>
   internal sealed class All : PartOfAFile
   {
      internal override IReadOnlyList<LinesOfAFile> In(CodeFile file) => [file.AllLines];
      internal override string Description => "code";
   }

   ///<summary>The region or tag that is named <paramref name="name"/>.</summary>
   internal sealed class Named(string name) : PartOfAFile
   {
      internal override IReadOnlyList<LinesOfAFile>? In(CodeFile file) => file.LinesNamed(name) is {} lines ? [lines] : null;
      internal override string Description => $"region or tag {name}";
   }

   ///<summary>The lines with these numbers, as far as the file has them.</summary>
   internal sealed class Numbered(IReadOnlyList<LinesOfAFile> lines) : PartOfAFile
   {
      internal override IReadOnlyList<LinesOfAFile>? In(CodeFile file) => lines.Select(file.WhatThereIsOf).OfType<LinesOfAFile>().ToList() is { Count: > 0 } found ? found : null;
      internal override string Description => $"line {string.Join(", ", lines)}";
   }
}
