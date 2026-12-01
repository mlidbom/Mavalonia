using Xunit;

namespace Mavalonia.Markdown.Specifications.Rendering;

///<summary>Paths on Windows that CommonMark would read otherwise than as written in markdown, since a backslash in them is before punctuation.</summary>
static class PathsOnWindows
{
   public static TheoryData<string> WithABackslashBeforePunctuation =>
   [
      @"C:\Users\someone\.claude\dev_docs\cloyd\the-tree-of-the-documents.md",
      @"C:\a\_b.md",
      @"C:\a\#b.md",
      @"C:\a\(b.md",
      @"d:\a\_b.png"
   ];
}
