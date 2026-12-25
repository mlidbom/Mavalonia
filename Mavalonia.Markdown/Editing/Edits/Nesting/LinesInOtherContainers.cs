using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.Nesting;

///<summary>Writes lines of blocks that go from some containers into others, such as those of a list inside an item that leaves its own list, so that they are as far in as their new containers put them.</summary>
class LinesInOtherContainers
{
   readonly string _source;
   readonly BlockContainers _before;
   readonly BlockContainers _shared;
   readonly string _prefixOfTheNew;

   ///<param name="source">The markdown that the lines are in.</param>
   ///<param name="before">The containers that the lines are inside.</param>
   ///<param name="afterwards">The containers that they go into.</param>
   internal LinesInOtherContainers(string source, BlockContainers before, BlockContainers afterwards)
   {
      _source = source;
      _before = before;
      _shared = before.SharedWith(afterwards);
      _prefixOfTheNew = afterwards.WithoutTheOutermost(_shared.Count).PrefixOfTheirLines;
   }

   ///<summary>The lines of <paramref name="range"/>, which starts at the start of a line, with the line breaks between them.</summary>
   internal string In(SourceRange range) => string.Join(_source.LineBreak, _source.StartsOfLinesFrom(range.Start).TakeWhile(it => it < range.End).Select(it => LineAt(it, range.End)));

   ///<summary>The line up to <paramref name="end"/>, if it goes on after that. One without the prefixes of all the containers it's inside, such as a blank line, or one that continues a paragraph without being indented, stays as it is.</summary>
   string LineAt(int startOfLine, int end)
   {
      var endOfLine = Math.Min(end, _source.EndOfLineAt(startOfLine));
      if(_before.OfTheLineAt(_source, startOfLine).Count < _before.Count) return _source[startOfLine..endOfLine];

      return _source[startOfLine.._shared.EndOfTheirPrefixes(_source, startOfLine)] + _prefixOfTheNew + _source[_before.EndOfTheirPrefixes(_source, startOfLine)..endOfLine];
   }
}
