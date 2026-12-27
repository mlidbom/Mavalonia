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
   readonly List<InlineImage> _images = [];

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
   internal RenderedText Text => new(_chars, _markups, new SourceRange(Start, End), _images);

   int Start => _markups.Where(it => it.FirstIndex == 0).Select(it => it.Source.Start).Append(_chars[0].Source.Start).Min();

   ///<summary>Where the source of the text ends, with the markup that ends there.</summary>
   internal int End => _markups.Where(it => it.EndIndex == _chars.Count).Select(it => it.Source.End).Append(_chars[^1].Source.End).Max();

   internal void Add(char value, SourceRange source, TextFormatting formatting)
   {
      if(source.Start >= _start) _chars.Add(new RenderedChar(value, source, formatting));
   }

   ///<summary>Tells that <paramref name="image"/> is written in the text. What is shown of it is added as chars.</summary>
   internal void AddImage(InlineImage image) => _images.Add(image);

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
}
