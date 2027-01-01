using Markdig.Syntax;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>Reads the marker of a list item, and from it where the blocks in the item are. Those are read as blocks anywhere are.</summary>
class ListItemReader
{
   ///<summary>After the marker and more spaces than this, the item's text starts after the first of them.</summary>
   const int MostSpacesAfterTheMarker = 4;

   readonly string _markdown;
   readonly ListItemBlock _item;
   readonly int? _number;
   readonly PlaceOfBlocks _place;
   readonly Func<TextReader> _readerOfText;
   readonly string _marker;

   internal ListItemReader(string markdown, ListItemBlock item, int? number, PlaceOfBlocks place, Func<TextReader> readerOfText)
   {
      _markdown = markdown;
      _item = item;
      _number = number;
      _place = place;
      _readerOfText = readerOfText;
      _marker = ReadMarker();
   }

   string ReadMarker()
   {
      var end = _item.Span.Start;
      while(char.IsAsciiDigit(_markdown[end])) end++;
      return _markdown[_item.Span.Start..(end + 1)];
   }

   int EndOfMarker => _item.Span.Start + _marker.Length;
   int EndOfLine => _markdown.EndOfLineAt(EndOfMarker);

   ///<summary>Where the blocks in the item are.</summary>
   internal PlaceOfBlocks PlaceOfItsBlocks => InTheItem(ColumnOfItsFirstBlock());

   ///<summary>Reads an item that has no blocks in it.</summary>
   internal Paragraph ReadEmpty() =>
      EndOfLine == EndOfMarker
         ? new Paragraph(_place.Containers, _readerOfText().ReadAsText(new SourceRange(_item.Span.Start, EndOfMarker))) // So far, it may be the start of anything, such as of -5.
         : Paragraph.EmptyAt(EndOfLine, InTheItem(ColumnAfterTheSpaceAfterTheMarker).Containers);

   ///<summary>Whether the item starts with a list that is on the line after its marker. The line of the marker is then an empty one of the item, where its text can be written.</summary>
   internal bool HasAnEmptyLineBeforeAList => _item is [ListBlock, ..] && _markdown.SkipSpaces(EndOfMarker) == EndOfLine;

   ///<summary>Reads the line with the marker, where <see cref="HasAnEmptyLineBeforeAList"/>.</summary>
   ///<param name="containers">Those that the blocks in the item are inside.</param>
   internal Paragraph ReadTheEmptyLine(BlockContainers containers) => Paragraph.EmptyAt(EndOfLine, containers);

   PlaceOfBlocks InTheItem(int column)
   {
      var start = ColumnThatItIsIndentedFrom();
      var indentation = Math.Max(0, _markdown.ColumnAt(_item.Span.Start) - start);
      var width = Math.Max(indentation + _marker.Length + 1, column - start); // No item is narrower than its marker and a space. That has to be said, since Markdig counts tabs in other ways than as chars.
      return _place.In(new ListItem(indentation, _marker, _number, width), column);
   }

   int ColumnOfItsFirstBlock()
   {
      var startOfText = _markdown.SkipSpaces(EndOfMarker);
      return startOfText < EndOfLine && startOfText - EndOfMarker <= MostSpacesAfterTheMarker ? _markdown.ColumnAt(startOfText) : ColumnAfterTheSpaceAfterTheMarker;
   }

   int ColumnAfterTheSpaceAfterTheMarker => _markdown.ColumnAt(EndOfMarker) + 1;

   ///<summary>On a line that isn't the first one inside a container, text may start at another column than on the first.</summary>
   int ColumnThatItIsIndentedFrom()
   {
      var startOfLine = _markdown.StartOfLineAt(_item.Span.Start);
      var isOnALineWithAllPrefixes = _place.Containers.OfTheLineAt(_markdown, startOfLine).Count == _place.Containers.Count;
      return isOnALineWithAllPrefixes ? _markdown.ColumnAt(_place.Containers.EndOfTheirPrefixes(_markdown, startOfLine)) : _place.Column;
   }
}
