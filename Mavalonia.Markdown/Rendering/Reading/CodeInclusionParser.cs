using Markdig.Parsers;
using Markdig.Syntax;
using Mavalonia.Markdown.CodeInclusions;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>Has Markdig parse a line that includes code as a block of its own, as docfx does, also right after a line of a paragraph.</summary>
class CodeInclusionParser : BlockParser
{
   internal CodeInclusionParser() => OpeningCharacters = ['['];

   public override BlockState TryOpen(BlockProcessor processor)
   {
      if(processor.IsCodeIndent || DocfxCodeInclusion.Read(processor.Line.ToString()) is not {} inclusion) return BlockState.None;

      processor.NewBlocks.Push(new MarkdigCodeInclusion(this, inclusion) { Column = processor.Column, Span = new SourceSpan(processor.Start, processor.Line.End) });
      return BlockState.BreakDiscard;
   }
}
