namespace Mavalonia.Markdown.CodeInclusions;

///<summary>What is shown of the code that a <see cref="CodeInclusion"/> includes: the code, or why there is none.</summary>
sealed class IncludedCode
{
   IncludedCode(CodeInclusion inclusion, string text, bool isMissing, string target)
   {
      Inclusion = inclusion;
      Text = text;
      IsMissing = isMissing;
      Target = target;
   }

   ///<param name="inclusion">What to include.</param>
   ///<param name="file">The text of the file that it's to be included from. Null when there is none.</param>
   internal static IncludedCode Of(CodeInclusion inclusion, string? file)
   {
      if(file is null) return Missing(inclusion, $"There is no file {inclusion.Path} that can be shown");

      var codeFile = new CodeFile(file);
      if(inclusion.Part.In(codeFile) is not {} lines) return Missing(inclusion, $"{inclusion.Path} has no {inclusion.Part.Description}");

      return new IncludedCode(inclusion, codeFile.CodeOn(lines, withMarkers: inclusion.Part is not PartOfAFile.Named), isMissing: false, TargetOf(inclusion, lines));
   }

   static IncludedCode Missing(CodeInclusion inclusion, string why) => new(inclusion, why, isMissing: true, inclusion.Path);

   ///<summary>All of a file is the file itself.</summary>
   static string TargetOf(CodeInclusion inclusion, IReadOnlyList<LinesOfAFile> lines) =>
      inclusion.Part is PartOfAFile.All ? inclusion.Path : $"{inclusion.Path}#{new LinesOfAFile(lines.Min(it => it.First), lines.Max(it => it.Last)).InALink}";

   internal CodeInclusion Inclusion { get; }

   ///<summary>The code, or, when <see cref="IsMissing"/>, why there is none, for whoever reads the markdown.</summary>
   internal string Text { get; }

   ///<summary>Whether there is no such file, or no such part of it.</summary>
   internal bool IsMissing { get; }

   ///<summary>Where a link to the code leads: the path as the markdown says it, and the lines, such as <c>file.cs#L12-L16</c>. Only the path when all of the file is included, or when the code <see cref="IsMissing"/>.</summary>
   internal string Target { get; }
}
