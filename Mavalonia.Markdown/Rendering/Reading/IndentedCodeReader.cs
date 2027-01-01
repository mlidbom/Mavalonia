using Mavalonia.Markdown.Rendering.Texts;
using CodeBlock = Mavalonia.Markdown.Rendering.Blocks.CodeBlock;
using MarkdigCodeBlock = Markdig.Syntax.CodeBlock;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>Reads a block of code that is code since its lines are indented.</summary>
class IndentedCodeReader
{
   const int ColumnsOfIndentation = 4;

   static readonly TextFormatting Formatting = new(TextFormats.Code);

   readonly string _markdown;
   readonly PlaceOfBlocks _place;

   internal IndentedCodeReader(string markdown, PlaceOfBlocks place)
   {
      _markdown = markdown;
      _place = place;
   }

   internal CodeBlock Read(MarkdigCodeBlock code)
   {
      var startsOfLines = _markdown.StartsOfLinesFrom(_markdown.StartOfLineAt(code.Span.Start)).Take(code.Lines.Count).ToList();
      var lines = startsOfLines.Select(CodeOnTheLineAt).ToList();
      var source = new SourceRange(StartOfIndentation(startsOfLines[0]).Offset, lines[^1].End);

      return new CodeBlock(_place.Containers, TextOfLines.Read(_markdown, lines, Formatting), source, language: "", hasNoLine: false);
   }

   (LineColumn Start, int End) CodeOnTheLineAt(int startOfLine) => (StartOfIndentation(startOfLine).SkipSpaces(_markdown, ColumnsOfIndentation), _markdown.EndOfLineAt(startOfLine));

   ///<summary>The prefixes of the containers aren't on a line that is the first of one of them, nor on a blank line.</summary>
   LineColumn StartOfIndentation(int startOfLine)
   {
      var areAllPrefixesThere = _place.Containers.OfTheLineAt(_markdown, startOfLine).Count == _place.Containers.Count;
      return areAllPrefixesThere ? _place.Containers.ColumnAfterTheirPrefixes(_markdown, startOfLine) : LineColumn.WithNumber(_place.Column, _markdown, startOfLine);
   }
}
