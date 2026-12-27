using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Changes;

///<summary>Moves a block into other containers, without changing which blocks it is between. The text of the block is retained, so that what an application has attached to it goes along.</summary>
class BlockMove
{
   readonly RenderedMarkdown _rendered;
   readonly RenderedBlock _block;
   readonly BlockContainers _containers;

   internal BlockMove(RenderedMarkdown rendered, RenderedBlock block, BlockContainers containers)
   {
      _rendered = rendered;
      _block = block;
      _containers = containers;
   }

   string Source => _rendered.Source;
   RenderedBlock? Previous => _rendered.BlockBefore(_block);
   RenderedBlock? Next => _rendered.BlockAfter(_block);

   ///<summary>Whether the block has a marker of a list item before it, as it had. It has none as a paragraph after another block in an item.</summary>
   bool StaysAListItem => _block.Containers.Innermost is ListItem && _containers.Innermost is ListItem item && IsEntered(item);

   //bug: Throws an ArgumentOutOfRangeException when the block before ends after the end of this one, as a table may that a line with a backslash at its end is read from, too.
   //   Making a list of all of "a | b\n-|-\nc\\\nd | e" does. The block should be left as it is then, as when no way keeps all text.
   internal SourceChange Change() => Change(isAsFarInAsItWas: false);

   ///<summary>The ways to do it, the best first: with the lines of the block in line with one another, or else as far in as they were.</summary>
   ///<remarks>A line that is far enough in is a part of the text above it, though it would be the start of another block in line with that, such as <c>- b</c> or <c>1) b</c>.</remarks>
   internal IEnumerable<SourceChange> Ways()
   {
      yield return Change();
      yield return Change(isAsFarInAsItWas: true);
   }

   SourceChange Change(bool isAsFarInAsItWas)
   {
      var (start, textBefore) = Previous is null ? (Source.StartOfLineAt(_block.Source.Start), "") : (Previous.Source.End, SeparatorFrom(Previous));
      var (end, textAfter) = Next is null || StaysAListItem ? (_block.Text.Source.End, "") : (Source.StartOfLineAt(Next.Source.Start), SeparatorFrom(Next));

      return SourceChange.Replace(_rendered, new SourceRange(start, end), [textBefore + _containers.PrefixOfALine(isTheFirstOf: IsEntered), ..TextOfTheBlock(isAsFarInAsItWas), textAfter]);
   }

   bool IsEntered(BlockContainer container) => Previous?.IsInside(container) != true;

   ///<summary>Without a blank line between them, blocks could become one. Not so the items of a list, which their markers keep apart.</summary>
   string SeparatorFrom(RenderedBlock other) =>
      StaysAListItem || GoesIntoTheListOf(other) ? Source.LineBreak : new LineBreaksInside(_rendered, _containers.SharedWith(other.Containers)).BlankLine + Source.LineBreak;

   ///<summary>Whether the block goes into a list item of the list that <paramref name="other"/> is in.</summary>
   bool GoesIntoTheListOf(RenderedBlock other) =>
      _containers.Innermost is ListItem item
   && other.Containers.SharedWith(_containers).Count == _containers.Count - 1
   && other.Containers.OutermostFirst.ElementAtOrDefault(_containers.Count - 1) is ListItem itemOfTheOther
   && itemOfTheOther.LooksLike(item);

   ///<summary>Outside a list there are no tasks, so what is left of one there is its text.</summary>
   int StartOfWhatIsMoved => _block is TaskParagraph && _containers.Innermost is not ListItem ? _block.Text.Source.Start : _block.Source.Start;

   ///<summary>Its lines, each after the first with the new prefix, whatever the line break before it is shown as: it may be shown as nothing, such as one in the target of a link, or as a space in code.</summary>
   IEnumerable<MarkdownPart> TextOfTheBlock(bool isAsFarInAsItWas)
   {
      var start = StartOfWhatIsMoved;
      for(var endOfLine = Source.EndOfLineAt(start); endOfLine < _block.Text.Source.End; endOfLine = Source.EndOfLineAt(start))
      {
         var startOfTheNextLine = Source.StartOfLineAfter(endOfLine)!.Value;
         yield return new SourceRange(start, startOfTheNextLine);
         yield return _containers.PrefixOfTheirLines;
         start = IsBeforeAnEmptyLastLine(endOfLine) ? _block.Text.Source.End
                 : isAsFarInAsItWas ? _block.Containers.EndOfTheirPrefixes(Source, startOfTheNextLine)
                 : _block.Containers.StartOfTextOnTheLineAfter(Source, endOfLine);
      }

      yield return new SourceRange(start, _block.Text.Source.End);
   }

   ///<summary>Whether nothing is on the line after the one that ends at <paramref name="endOfLine"/>, the last of the block, but maybe the mark of a quote: all from there to the end of the block is a line break that is shown.</summary>
   ///<remarks>After the last line break that is shown, there may also be something that isn't, such as the target of a link whose text ends with that line break.</remarks>
   bool IsBeforeAnEmptyLastLine(int endOfLine) => _block.Text.Chars is [.., { IsLineBreak: true } lineBreak] && lineBreak.Source.Contains(endOfLine) && lineBreak.Source.End == _block.Text.Source.End;
}
