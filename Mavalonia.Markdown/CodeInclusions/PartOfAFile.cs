namespace Mavalonia.Markdown.CodeInclusions;

///<summary>Which of the code in a file is included.</summary>
abstract class PartOfAFile
{
   ///<summary>The lines of <paramref name="file"/> that it is. Null when the file has no such part.</summary>
   internal abstract IReadOnlyList<LinesOfAFile>? In(CodeFile file);

   ///<summary>What there is none of when <see cref="In"/> finds nothing, such as <c>region or tag a</c>.</summary>
   internal abstract string Description { get; }

   ///<summary>Whether the lines that mark parts of the code by name are shown.</summary>
   internal virtual bool ShowsMarkers => true;

   ///<summary>What a link to the part has after the path of the file, for the <paramref name="lines"/> that it is <see cref="In"/> the file, such as <c>#L12-L16</c>.</summary>
   internal virtual string EndOfALinkTo(IReadOnlyList<LinesOfAFile> lines) => $"#{new LinesOfAFile(lines.Min(it => it.First), lines.Max(it => it.Last)).InALink}";

   ///<summary>All of the file. A link to it is one to the file itself.</summary>
   internal sealed class All : PartOfAFile
   {
      internal override IReadOnlyList<LinesOfAFile> In(CodeFile file) => [file.AllLines];
      internal override string Description => "code";
      internal override string EndOfALinkTo(IReadOnlyList<LinesOfAFile> lines) => "";
   }

   ///<summary>The region or tag that is named <paramref name="name"/>.</summary>
   internal sealed class Named(string name) : PartOfAFile
   {
      internal override IReadOnlyList<LinesOfAFile>? In(CodeFile file) => file.LinesNamed(name) is {} lines ? [lines] : null;
      internal override string Description => $"region or tag {name}";
      internal override bool ShowsMarkers => false;
   }

   ///<summary>The lines with these numbers, as far as the file has them.</summary>
   internal sealed class Numbered(IReadOnlyList<LinesOfAFile> lines) : PartOfAFile
   {
      internal override IReadOnlyList<LinesOfAFile>? In(CodeFile file) => lines.Select(file.WhatThereIsOf).OfType<LinesOfAFile>().ToList() is { Count: > 0 } found ? found : null;
      internal override string Description => $"line {string.Join(", ", lines)}";
   }
}
