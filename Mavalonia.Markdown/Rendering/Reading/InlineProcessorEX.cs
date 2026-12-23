using Markdig.Helpers;
using Markdig.Parsers;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace Mavalonia.Markdown.Rendering.Reading;

static class InlineProcessorEX
{
   extension(InlineProcessor @this)
   {
      ///<summary>Reads what is from the start of <paramref name="slice"/> up to <paramref name="end"/> as text, and moves the slice on to there.</summary>
      internal void ReadAsText(ref StringSlice slice, int end)
      {
         @this.Inline = new LiteralInline(new StringSlice(slice.Text, slice.Start, end - 1))
                        {
                           Span = new SourceSpan(@this.GetSourcePosition(slice.Start, out var line, out var column), @this.GetSourcePosition(end - 1)),
                           Line = line,
                           Column = column
                        };
         slice.Start = end;
      }
   }
}
