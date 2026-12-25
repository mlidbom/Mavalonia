namespace Mavalonia.Markdown.CodeInclusions;

///<summary>The text of a file with code in it, by its lines.</summary>
sealed class CodeFile
{
   readonly string[] _lines;
   readonly DocfxMarkedParts _marked;

   internal CodeFile(string text)
   {
      _lines = text.ReplaceLineEndings("\n").Split('\n');
      if(_lines is [_, .., ""]) _lines = _lines[..^1]; // A line break ends the last line, rather than starting another.
      _marked = new DocfxMarkedParts(_lines);
   }

   internal LinesOfAFile AllLines => new(1, _lines.Length);

   ///<summary>Those of <paramref name="lines"/> that there are. Null when there are none.</summary>
   internal LinesOfAFile? WhatThereIsOf(LinesOfAFile lines) => new LinesOfAFile(Math.Max(lines.First, 1), Math.Min(lines.Last, _lines.Length)) is var found && found.First <= found.Last ? found : null;

   ///<inheritdoc cref="DocfxMarkedParts.LinesNamed"/>
   internal LinesOfAFile? LinesNamed(string name) => _marked.LinesNamed(name);

   ///<summary>The code on <paramref name="lines"/>, without the lines that mark parts of it, unless <paramref name="withMarkers"/>, and without the indentation that all of it has.</summary>
   internal string CodeOn(IEnumerable<LinesOfAFile> lines, bool withMarkers)
   {
      var shown = lines.SelectMany(it => Enumerable.Range(it.First, it.Last - it.First + 1))
                       .Where(it => withMarkers || !_marked.IsMarker(it))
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
}
