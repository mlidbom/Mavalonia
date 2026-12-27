using System.Text.RegularExpressions;
using Markdig.Syntax.Inlines;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>What the links and images that Markdig parses have as their label, and where they lead.</summary>
static partial class LinkInlineEX
{
   extension(LinkInline @this)
   {
      ///<summary>Markdig gives a link without a label that is defined elsewhere, such as <c>[][a]</c>, a text without chars as its label, but none to <c>[](a)</c>. Without it, both are read alike.</summary>
      internal void TakeAnEmptyLabelAway()
      {
         if(@this.FirstChild is LiteralInline { Content.IsEmpty: true, NextSibling: null } label) label.Remove();
      }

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

   //refactor: PathOnWindows says what a path on Windows is in text, and this what it is where a link leads, which is less: ~\, %NAME%\ and $env:NAME\ start none here,
   //   so [~\_a](~\_a) shows ~\_a, and leads to ~_a. One definition should do for both. It changes where links lead, so it's to be agreed first.
   ///<summary>The prefixes that distinguish a path on Windows in markdown are a drive such as <c>C:\</c>,
   /// <c>.\</c> or <c>..\</c>, or a UNC path with both a server and a share, such as <c>\\server\share</c>.</summary>
   [GeneratedRegex(@"^(?:[A-Za-z]:\\|\.{1,2}\\|\\\\[^\\/]+\\[^\\/])")]
   private static partial Regex StartOfAPathOnWindows();
}
