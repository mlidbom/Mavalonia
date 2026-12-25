using System.Text.RegularExpressions;

namespace Mavalonia.Markdown.CodeInclusions;

///<summary>The parts of some code that are marked in it by name, as docfx marks them.</summary>
///<remarks>
/// A part is marked by the lines before and after it, in any case of letters: by <c>#region a</c> and <c>#endregion</c>, or by <c>&lt;a&gt;</c> and <c>&lt;/a&gt;</c> in comments, such as <c>// &lt;a&gt;</c>.<br/>
/// Unlike in docfx, the comments of any language do, whichever language the code is in.
///</remarks>
sealed partial class DocfxMarkedParts
{
   ///<summary>What a tag may start with that isn't said where code is included, as Microsoft's documentation does it: <c>#a</c> is <c>&lt;snippeta&gt;</c> too.</summary>
   const string PrefixOfATag = "snippet";

   ///<summary>The numbers of the lines that mark where a part starts or ends.</summary>
   readonly HashSet<int> _markers = [];

   readonly Dictionary<string, LinesOfAFile> _named = new(StringComparer.OrdinalIgnoreCase);

   ///<param name="code">The lines of the code.</param>
   internal DocfxMarkedParts(IEnumerable<string> code)
   {
      var regions = new Stack<(string Name, int Line)>();
      var tags = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

      foreach(var (index, line) in code.Index())
      {
         var number = index + 1;
         if(StartOfARegion().Match(line) is { Success: true } region) regions.Push((region.Groups["name"].Value, number));
         else if(EndOfARegion().IsMatch(line)) EndTheRegionBefore(number);
         else if(Tag().Match(line) is { Success: true } tag) ReadTheTag(tag.Groups["name"].Value, ends: tag.Groups["ends"].Success, number);
         else continue;

         _markers.Add(number);
      }

      void EndTheRegionBefore(int number)
      {
         if(regions.TryPop(out var started)) _named[started.Name] = new LinesOfAFile(started.Line + 1, number - 1);
      }

      void ReadTheTag(string name, bool ends, int number)
      {
         if(!ends) tags[name] = number;
         else if(tags.Remove(name, out var start)) _named[name] = new LinesOfAFile(start + 1, number - 1);
      }
   }

   ///<summary>Whether the line that is number <paramref name="line"/> marks where a part starts or ends, and so isn't shown as a part of another.</summary>
   internal bool IsMarker(int line) => _markers.Contains(line);

   ///<summary>The lines of the region or tag that is named <paramref name="name"/>, between those that mark it. Of several, those of the last, as in docfx. Null when there is none, or none that ends.</summary>
   internal LinesOfAFile? LinesNamed(string name) => _named.TryGetValue(name, out var lines) || _named.TryGetValue(PrefixOfATag + name, out lines) ? lines : null;

   ///<summary>Such as <c>#region a</c>, and Visual Basic's <c>#Region "a"</c>. The name is empty when there's none.</summary>
   [GeneratedRegex("""^\s*#\s*region\b\s*"?(?<name>.*?)"?\s*$""", RegexOptions.IgnoreCase)]
   private static partial Regex StartOfARegion();

   ///<summary>Such as <c>#endregion</c>, and Visual Basic's <c>#End Region</c>. What follows it says nothing.</summary>
   [GeneratedRegex(@"^\s*#\s*end\s*region\b", RegexOptions.IgnoreCase)]
   private static partial Regex EndOfARegion();

   ///<summary>Such as <c>// &lt;a&gt;</c> and <c>// &lt;/a&gt;</c>, in a comment of any language that docfx knows tags in.</summary>
   [GeneratedRegex(@"^\s*(//|/\*|<!--|--|\#|'|;|%|rem\b)\s*<\s*(?<ends>/)?\s*(?<name>[\w.-]+)\s*>\s*(\*/|-->)?\s*$", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture)]
   private static partial Regex Tag();
}
