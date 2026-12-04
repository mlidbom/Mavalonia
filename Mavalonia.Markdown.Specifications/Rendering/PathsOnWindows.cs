using Xunit;

namespace Mavalonia.Markdown.Specifications.Rendering;

///<summary>Drive-letter paths, UNC paths and paths relative to the current or parent directory whose backslashes CommonMark would read as escapes.</summary>
static class PathsOnWindows
{
   public static TheoryData<string> WithABackslashBeforePunctuation =>
   [
      @"C:\Users\someone\.claude\dev_docs\cloyd\the-tree-of-the-documents.md",
      @"C:\a\_b.md",
      @"C:\a\#b.md",
      @"C:\a\(b.md",
      @"d:\a\_b.png",
      @"\\server\share",
      @"\\server\share\_archive\notes.md",
      @".\_archive\notes.md",
      @"..\_archive\notes.md"
   ];
}
