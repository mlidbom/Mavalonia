using System.Text.RegularExpressions;

namespace Mavalonia.Markdown.CodeInclusions;

///<summary>The text of a file with code in it, and what is marked in it by name.</summary>
///<remarks>
/// As in docfx, a part is marked by the lines before and after it, in any case of letters: by <c>#region a</c> and <c>#endregion</c>, or by <c>&lt;a&gt;</c> and <c>&lt;/a&gt;</c> in comments, such as <c>// &lt;a&gt;</c>.<br/>
/// Unlike there, the comments of any language do, whichever language the code is in.
///</remarks>
sealed partial class CodeFile
{
   ///<summary>What a tag may start with that isn't said where code is included, as Microsoft's documentation does it: <c>#a</c> is <c>&lt;snippeta&gt;</c> too.</summary>
   const string PrefixOfATag = "snippet";

   readonly string[] _lines;

   ///<summary>The lines that mark where a part starts or ends, which aren't shown.</summary>
   readonly HashSet<int> _markers = [];

   readonly Dictionary<string, LinesOfAFile> _named = new(StringComparer.OrdinalIgnoreCase);

   internal CodeFile(string text)
   {
      _lines = text.ReplaceLineEndings("\n").Split('\n');
      if(_lines is [_, .., ""]) _lines = _lines[..^1]; // A line break ends the last line, rather than starting another.
      FindWhatIsMarked();
   }

   internal LinesOfAFile AllLines => new(1, _lines.Length);

   ///<summary>Those of <paramref name="lines"/> that there are. Null when there are none.</summary>
   internal LinesOfAFile? WhatThereIsOf(LinesOfAFile lines) => new LinesOfAFile(Math.Max(lines.First, 1), Math.Min(lines.Last, _lines.Length)) is var found && found.First <= found.Last ? found : null;

   ///<summary>The lines of the region or tag that is named <paramref name="name"/>, between those that mark it. Of several, those of the last, as in docfx. Null when there is none, or none that ends.</summary>
   internal LinesOfAFile? LinesNamed(string name) => _named.TryGetValue(name, out var lines) || _named.TryGetValue(PrefixOfATag + name, out lines) ? lines : null;

   ///<summary>The code on <paramref name="lines"/>, without the lines that mark parts of it, unless <paramref name="withMarkers"/>, and without the indentation that all of it has.</summary>
   internal string CodeOn(IEnumerable<LinesOfAFile> lines, bool withMarkers)
   {
      var shown = lines.SelectMany(it => Enumerable.Range(it.First, it.Last - it.First + 1))
                       .Where(it => withMarkers || !_markers.Contains(it))
                       .Select(it => _lines[it - 1])
                       .ToList();
      var indentation = IndentationOfAll(shown);

      return string.Join('\n', shown.Select(it => string.IsNullOrWhiteSpace(it) ? "" : it[indentation..]));
   }

   ///<summary>How many spaces or tabs all of <paramref name="lines"/> start with, but for those that are blank.</summary>
   static int IndentationOfAll(IEnumerable<string> lines)
   {
      var indentations = lines.Where(it => !string.IsNullOrWhiteSpace(it)).Select(it => it[..^it.TrimStart().Length]).ToList();
      return indentations.Count == 0 ? 0 : indentations.Aggregate((one, other) => one[..one.AsSpan().CommonPrefixLength(other)]).Length;
   }

   void FindWhatIsMarked()
   {
      var regions = new Stack<(string Name, int Line)>();
      var tags = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

      foreach(var (index, line) in _lines.Index())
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
