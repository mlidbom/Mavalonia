using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Edits.Tabs;

///<summary>What is before the text on each line of a markdown text: spaces and tabs, the marks of quotes and the markers of list items. The text of a line of code is the code.</summary>
class IndentationOfLines
{
   const char Tab = '\t';

   readonly string _source;
   readonly IReadOnlyList<RenderedBlock> _blocks;

   internal IndentationOfLines(RenderedMarkdown rendered)
   {
      _source = rendered.Source;
      _blocks = rendered.Blocks;
   }

   ///<summary>That of the line that starts at <paramref name="startOfLine"/>. All of a tab belongs to it that the text starts inside, as code may.</summary>
   internal SourceRange Of(int startOfLine)
   {
      var number = _blocks.BinarySearchForTheFirst(it => it.Text.Source.End >= startOfLine); // The blocks are in the order of the markdown.
      var block = number < _blocks.Count ? _blocks[number] : null;
      return new SourceRange(startOfLine, EndInside(block, startOfLine) ?? EndBefore(block, startOfLine) ?? EndOfSpacesAndMarksOfQuotes(startOfLine));
   }

   ///<summary>Null when the line isn't one of the text in <paramref name="block"/> after the first.</summary>
   int? EndInside(RenderedBlock? block, int startOfLine)
   {
      if((block is VisualizedCodeBlock visualization ? visualization.Code : block)?.Text is not {} text || text.Source.Start >= startOfLine) return null;

      var index = text.IndexAt(startOfLine - 1); // That of the line break, with which the indentation goes.
      if(index == text.Length) return null;

      var lineBreak = text.Chars[index].Source;
      if(lineBreak.Start >= startOfLine || lineBreak.End < startOfLine) return null;

      return StartsInsideATab(text, index + 1) ? lineBreak.End + 1 : lineBreak.End;
   }

   bool StartsInsideATab(RenderedText text, int index) => index < text.Length && text.Chars[index] is { Value: ' ', Source.Start: var start } && _source[start] == Tab;

   ///<summary>Null when <paramref name="block"/> doesn't start on the line.</summary>
   int? EndBefore(RenderedBlock? block, int startOfLine) => block?.Source.Start is {} start && start >= startOfLine && start <= _source.EndOfLineAt(startOfLine) ? start : null;

   int EndOfSpacesAndMarksOfQuotes(int startOfLine)
   {
      var end = startOfLine;
      while(end < _source.Length && _source[end] is ' ' or Tab or '>') end++;
      return end;
   }
}
