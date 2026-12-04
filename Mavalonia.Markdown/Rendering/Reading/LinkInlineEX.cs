using System.Text.RegularExpressions;
using Markdig.Syntax.Inlines;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>Where the links and images that Markdig parses lead.</summary>
static partial class LinkInlineEX
{
   extension(LinkInline @this)
   {
      ///<summary>
      /// Restores <see cref="LinkInline.Url"/> from the markdown when a link or image leads to a path on Windows.<br/>
      /// Markdig treats a backslash before punctuation as a CommonMark escape, so a path such as
      /// <c>.\_archive\notes.md</c> would otherwise become <c>._archive\notes.md</c>.
      ///</summary>
      ///<param name="markdown">The markdown that Markdig parsed.</param>
      internal void ReadAPathOnWindowsAsWritten(string markdown)
      {
         var written = markdown.Substring(@this.UrlSpan.Start, @this.UrlSpan.Length);
         var destination = written is ['<', .., '>'] ? written[1..^1] : written;
         if(StartOfAPathOnWindows().IsMatch(destination)) @this.Url = destination;
      }
   }

   ///<summary>The prefixes that distinguish a path on Windows in markdown are a drive such as <c>C:\</c>,
   /// <c>.\</c> or <c>..\</c>, or a UNC path with both a server and a share, such as <c>\\server\share</c>.</summary>
   [GeneratedRegex(@"^(?:[A-Za-z]:\\|\.{1,2}\\|\\\\[^\\/]+\\[^\\/])")]
   private static partial Regex StartOfAPathOnWindows();
}
