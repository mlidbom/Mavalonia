using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Changes;

///<summary>
/// Moves a block into other containers, without changing which blocks it is between.<br/>
/// The text of the block is retained, so that what an application has attached to it goes along. Only an image whose markup is on several lines is written anew, on one.
///</summary>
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

   RenderedBlock? Previous => _rendered.BlockBefore(_block);
   RenderedBlock? Next => _rendered.BlockAfter(_block);

   ///<summary>Whether the block has a marker of a list item before it, as it had. It has none as a paragraph after another block in an item.</summary>
   bool StaysAListItem => _block.Containers.Innermost is ListItem && _containers.Innermost is ListItem item && IsEntered(item);

   //bug: Throws an ArgumentOutOfRangeException when the block before ends after the end of this one, as a table may that a line with a backslash at its end is read from, too.
   //   Making a list of all of "a | b\n-|-\nc\\\nd | e" does. The block should be left as it is then, as when no way keeps all text.
   internal SourceChange Change()
   {
      var (start, textBefore) = Previous is null ? (_rendered.Source.StartOfLineAt(_block.Source.Start), "") : (Previous.Source.End, SeparatorFrom(Previous));
      var (end, textAfter) = Next is null || StaysAListItem ? (_block.Text.Source.End, "") : (_rendered.Source.StartOfLineAt(Next.Source.Start), SeparatorFrom(Next));

      return SourceChange.Replace(_rendered, new SourceRange(start, end), [textBefore + _containers.PrefixOfALine(isTheFirstOf: IsEntered), ..TextOfTheBlock(), textAfter]);
   }

   bool IsEntered(BlockContainer container) => Previous?.IsInside(container) != true;

   ///<summary>Without a blank line between them, blocks could become one. Not so the items of a list, which their markers keep apart.</summary>
   string SeparatorFrom(RenderedBlock other) =>
      StaysAListItem || GoesIntoTheListOf(other) ? _rendered.Source.LineBreak : new LineBreaksInside(_rendered, _containers.SharedWith(other.Containers)).BlankLine + _rendered.Source.LineBreak;

   ///<summary>Whether the block goes into a list item of the list that <paramref name="other"/> is in.</summary>
   bool GoesIntoTheListOf(RenderedBlock other) =>
      _containers.Innermost is ListItem item
   && other.Containers.SharedWith(_containers).Count == _containers.Count - 1
   && other.Containers.OutermostFirst.ElementAtOrDefault(_containers.Count - 1) is ListItem itemOfTheOther
   && itemOfTheOther.LooksLike(item);

   ///<summary>Outside a list there are no tasks, so what is left of one there is its text.</summary>
   int StartOfWhatIsMoved => _block is TaskParagraph && _containers.Innermost is not ListItem ? _block.Text.Source.Start : _block.Source.Start;

   IEnumerable<MarkdownPart> TextOfTheBlock()
   {
      var start = StartOfWhatIsMoved;
      foreach(var lastOfALine in _block.Text.Chars.Where(GoesOnToTheNextLine))
      {
         if(lastOfALine.ShownImage is {} image)
         {
            yield return new SourceRange(start, lastOfALine.Source.Start);
            yield return image.MarkupOnOneLine;
         }
         else
         {
            yield return new SourceRange(start, _rendered.Source.StartOfLineAfter(lastOfALine.Source.Start)!.Value);
            yield return _containers.PrefixOfTheirLines;
         }

         start = lastOfALine.Source.End;
      }

      yield return new SourceRange(start, _block.Text.Source.End);

      // What code shows as a space may be a line break too, and there may be some in the markup of an image.
      bool GoesOnToTheNextLine(RenderedChar it) => it.Source.End > _rendered.Source.EndOfLineAt(it.Source.Start);
   }
}
