using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>Puts the text of a block together, from its first char to its last.</summary>
class RenderedTextBuilder
{
   readonly string _markdown;
   readonly BlockContainers _containers;
   readonly int _start;
   readonly List<RenderedChar> _chars = [];
   readonly List<InlineMarkup> _markups = [];
   readonly List<InlineObject> _objects = [];

   ///<param name="markdown">All of the markdown that the block is in.</param>
   ///<param name="containers">The containers that the block is inside.</param>
   ///<param name="start">Where the text starts. Chars that stand for what is before that are left out.</param>
   internal RenderedTextBuilder(string markdown, BlockContainers containers, int start)
   {
      _markdown = markdown;
      _containers = containers;
      _start = start;
   }

   internal bool IsEmpty => _chars.Count == 0;

   ///<summary>The text. There must be at least one char in it.</summary>
   internal RenderedText Text => new(_chars, _markups, new SourceRange(Start, End), _objects);

   int Start => _markups.Where(it => it.FirstIndex == 0).Select(it => it.Source.Start).Append(_chars[0].Source.Start).Min();

   ///<summary>Where the source of the text ends, with the markup that ends there.</summary>
   internal int End => _markups.Where(it => it.EndIndex == _chars.Count).Select(it => it.Source.End).Append(_chars[^1].Source.End).Max();

   internal void Add(char value, SourceRange source, TextFormatting formatting)
   {
      if(source.Start >= _start) _chars.Add(new RenderedChar(value, source, formatting));
   }

   ///<summary>Tells that <paramref name="inlineObject"/> is written in the text. What is shown of it is added as chars.</summary>
   internal void AddObject(InlineObject inlineObject) => _objects.Add(inlineObject);

   ///<summary>Adds the line break that is at <paramref name="start"/>. What precedes the text on the next line belongs to it.</summary>
   internal void AddLineBreak(int start, TextFormatting formatting) => Add('\n', new SourceRange(start, _containers.StartOfTextOnTheLineAfter(_markdown, start)), formatting);

   ///<summary>Adds the markdown in <paramref name="range"/> as it is written.</summary>
   internal void AddSource(SourceRange range, TextFormatting formatting)
   {
      for(var offset = range.Start; offset < range.End; offset = _chars[^1].Source.End)
      {
         if(offset == _markdown.EndOfLineAt(offset))
            AddLineBreak(offset, formatting);
         else
            Add(_markdown[offset], new SourceRange(offset, offset + 1), formatting);
      }
   }

   ///<summary>Adds the spaces from <paramref name="offset"/> to the end of the line, when there is nothing else. Markdown ignores them, but a person who has just typed one has to see it.</summary>
   internal void AddSpacesBeforeTheEndOfTheLine(int offset)
   {
      var end = _markdown.SkipSpaces(offset);
      if(end == _markdown.EndOfLineAt(end)) AddSource(new SourceRange(offset, end), TextFormatting.None);
   }

   ///<summary>Where the spaces before <paramref name="offset"/> start that haven't been added.</summary>
   internal int StartOfTheSpacesBefore(int offset)
   {
      var endOfWhatIsAdded = IsEmpty ? offset : _chars[^1].Source.End;
      while(offset > endOfWhatIsAdded && _markdown[offset - 1] is ' ' or '\t') offset--;
      return offset;
   }

   ///<summary>Adds the chars that <paramref name="addContent"/> does, as formatted by the markup in <paramref name="range"/>.</summary>
   internal void AddMarkup(SourceRange range, SourceRange content, TextFormatting itsFormatting, Action addContent)
   {
      var firstIndex = _chars.Count;
      addContent();
      _markups.Add(new InlineMarkup(range, content, firstIndex, _chars.Count, itsFormatting));
   }

   ///<summary>The text that has been added of the markdown from <paramref name="offset"/> on.</summary>
   internal string TextFrom(int offset) => string.Concat(_chars.Skip(IndexOfTheFirstCharFrom(offset)).Select(it => it.Value));

   ///<summary>Whether an object has been added that is written at <paramref name="offset"/> or after it.</summary>
   internal bool HasAnObjectFrom(int offset) => _objects is [.., var latest] && latest.Markup.Start >= offset; // They are in the order of the markdown, but for one that others are inside of, which is after those.

   ///<summary>Puts <paramref name="link"/>, as one char, in place of its text, which is what has been added last.</summary>
   internal void PutInPlaceOfItsText(DrawableLink link, TextFormatting formatting)
   {
      var start = IndexOfTheFirstCharFrom(link.Markup.Start);
      _chars.RemoveRange(start, _chars.Count - start);
      _markups.RemoveAll(it => it.Source.Start >= link.Markup.Start);
      Add(InlineObject.StandIn, link.Markup, formatting with { InlineObject = link });
   }

   int IndexOfTheFirstCharFrom(int offset) => _chars.BinarySearchForTheFirst(it => it.Source.Start >= offset); // They are in the order of the markdown.
}
