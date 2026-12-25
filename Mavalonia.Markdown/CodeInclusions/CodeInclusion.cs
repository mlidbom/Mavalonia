namespace Mavalonia.Markdown.CodeInclusions;

///<summary>What a line of markdown says to include: the code in a file, or a part of it.</summary>
///<param name="written">The line, as it's written.</param>
///<param name="path">Where the file is, as the line says it.</param>
///<param name="language">The language that the code is in, such as <c>csharp</c>, or as its file ends, such as <c>cs</c>. Empty when neither says any.</param>
///<param name="part">Which of the code in the file is included.</param>
sealed class CodeInclusion(string written, string path, string language, PartOfAFile part)
{
   ///<summary>The line, as it's written. Two that are written the same include the same.</summary>
   internal string Written { get; } = written;

   internal string Path { get; } = path;
   internal string Language { get; } = language;
   internal PartOfAFile Part { get; } = part;
}
