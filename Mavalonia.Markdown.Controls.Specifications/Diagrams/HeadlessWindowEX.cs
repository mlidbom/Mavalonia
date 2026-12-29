using Mavalonia.Markdown.Controls.Rendered.Diagrams;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams;

static class HeadlessWindowEX
{
   extension(HeadlessWindow @this)
   {
      ///<summary>
      /// Renders frames until each diagram that is shown is drawn, or can't be, as its description has an error.<br/>
      /// One that takes long to draw, as on a computer that is busy, is shown some frames after its code. What is around it, and the links in its caption, are elsewhere until then.
      ///</summary>
      internal void RenderFramesUntilDiagramsAreDrawn() => @this.RenderFramesUntil(() => !DrawnDiagrams.OfTheApplication.IsDrawing);
   }
}
