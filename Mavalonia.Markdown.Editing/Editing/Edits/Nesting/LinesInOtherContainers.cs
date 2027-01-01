using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.Nesting;

///<summary>Writes lines of blocks that go from some containers into others, such as those of a list inside an item that leaves its own list, so that they are as far in as their new containers put them. The text on them is retained.</summary>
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

   ///<summary>The lines of <paramref name="range"/>, which starts at the start of a line, with the line breaks between them. They are as far in from their containers as they were.</summary>
   internal IReadOnlyList<MarkdownPart> In(SourceRange range) => In(range, IndentationOf(range));

   ///<summary>As <see cref="In(SourceRange)"/>, but with the line that is the least far in from its containers <paramref name="indentation"/> spaces from them, and the others as much further in than that as they were.</summary>
   internal IReadOnlyList<MarkdownPart> In(SourceRange range, int indentation)
   {
      var indentationBefore = IndentationOf(range);
      var lines = StartsOfLinesIn(range).Select(it => LineAt(it, range.End, indentationBefore, indentation));
      return [..lines.SelectMany((line, number) => number == 0 ? line : [_source.LineBreak, ..line])];
   }

   ///<summary>With that of the empty line that the range ends on, if it does.</summary>
   IEnumerable<int> StartsOfLinesIn(SourceRange range) => _source.StartsOfLinesFrom(range.Start).TakeWhile(it => it <= range.End);

   ///<summary>How far in from its containers the line is that is the least far in. A list may be up to three spaces further in than it needs to be.</summary>
   int IndentationOf(SourceRange range) =>
      StartsOfLinesIn(range).Where(IsInTheContainers).Select(it => _before.EndOfTheirPrefixes(_source, it))
                            .Where(it => _source.SkipSpaces(it) < _source.EndOfLineAt(it))
                            .Select(it => _source.SkipSpaces(it) - it)
                            .DefaultIfEmpty(0).Min();

   bool IsInTheContainers(int startOfLine) => _before.ColumnAfterAllOfTheirPrefixes(_source, startOfLine) is not null;

   ///<summary>The line up to <paramref name="end"/>, if it goes on after that. One without the prefixes of all the containers it's inside, such as a blank line, or one that continues a paragraph without being indented, stays as it is.</summary>
   IReadOnlyList<MarkdownPart> LineAt(int startOfLine, int end, int indentationBefore, int indentation)
   {
      var endOfLine = Math.Min(end, _source.EndOfLineAt(startOfLine));
      if(!IsInTheContainers(startOfLine)) return [new SourceRange(startOfLine, endOfLine)];

      var startOfTheText = Math.Min(endOfLine, _before.EndOfTheirPrefixes(_source, startOfLine) + indentationBefore);
      return [new SourceRange(startOfLine, _shared.EndOfTheirPrefixes(_source, startOfLine)), _prefixOfTheNew + new string(' ', indentation), new SourceRange(startOfTheText, endOfLine)];
   }
}
