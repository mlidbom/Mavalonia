using Markdig.Syntax.Inlines;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>Where the links and images that Markdig parses lead.</summary>
static class LinkInlineEX
{
   extension(LinkInline @this)
   {
      ///<summary>
      /// Has a link or an image whose markdown says it leads to a path on Windows, such as <c>C:\Users\someone\.claude\a.md</c>, lead there as written.<br/>
      /// Markdig reads a backslash before punctuation as an escape, as CommonMark says, and leaves it out of <see cref="LinkInline.Url"/>:
      /// that link would lead to <c>C:\Users\someone.claude\a.md</c>.
      ///</summary>
      ///<param name="markdown">The markdown that Markdig parsed.</param>
      internal void ReadAPathOnWindowsAsWritten(string markdown)
      {
         var written = markdown.Substring(@this.UrlSpan.Start, @this.UrlSpan.Length);
         var destination = written is ['<', .., '>'] ? written[1..^1] : written;
         if(IsAPathOnWindows(destination)) @this.Url = destination;
      }
   }

   ///<summary>Whether <paramref name="destination"/> starts with a drive letter, such as <c>C:\</c>.</summary>
   static bool IsAPathOnWindows(string destination) => destination is [var drive, ':', '\\', ..] && char.IsAsciiLetter(drive);
}
