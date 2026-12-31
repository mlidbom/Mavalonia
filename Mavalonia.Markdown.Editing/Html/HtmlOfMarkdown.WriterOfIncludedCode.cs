using Markdig.Renderers;
using Markdig.Renderers.Html;
using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Rendering.Reading;

namespace Mavalonia.Markdown.Html;

static partial class HtmlOfMarkdown
{
   ///<summary>Writes code that a line includes as any other block of code, and a line whose code isn't shown in place of it as a paragraph of text.</summary>
   class WriterOfIncludedCode(Func<CodeInclusion, IncludedCode?> codeShownFor) : HtmlObjectRenderer<MarkdigCodeInclusion>
   {
      protected override void Write(HtmlRenderer renderer, MarkdigCodeInclusion line)
      {
         if(codeShownFor(line.Inclusion) is { IsMissing: false } code)
            renderer.Write("<pre><code class=\"language-").WriteEscape(code.Inclusion.Language).Write("\">").WriteEscape(code.Text).WriteLine().WriteLine("</code></pre>");
         else
            renderer.Write("<p>").WriteEscape(line.Inclusion.Written).WriteLine("</p>");
      }
   }
}
