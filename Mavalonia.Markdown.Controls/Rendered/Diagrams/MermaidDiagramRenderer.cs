using Avalonia.Svg.Skia;
using Mavalonia.Markdown.Controls.Rendered.Diagrams.SkiaDrawing;
using Mavalonia.Markdown.Controls.Rendered.Diagrams.SkiaDrawing.Texts;
using Mavalonia.Markdown.Diagrams;
using Mavalonia.Markdown.Diagrams.Mermaid;
using Svg;
using Svg.Model;
using SvgImage = Avalonia.Svg.Skia.SvgImage;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>Draws the diagrams that are described in Mermaid: Mermaid makes an SVG of each, and Svg.Skia an image of that.</summary>
sealed class MermaidDiagramRenderer : IDiagramRenderer
{
   ///<summary>Anyone may have written a diagram, such as an AI. A picture that it has loaded from the network could carry to somebody else what whoever wrote it knows.</summary>
   static readonly SvgParameters LoadingNothing = new(null!, null!, LoadOptions: new SvgDocumentLoadOptions { ExternalResources = SvgExternalResourcePolicy.SameDocumentAndDataOnly });

   readonly MermaidRenderer _mermaid;
   readonly SkiaSvgAdapter _adapter;

   internal MermaidDiagramRenderer()
   {
      var textMeasurer = new SkiaTextMeasurer();
      _mermaid = new MermaidRenderer(new TextMeasurerCache(textMeasurer));
      _adapter = new SkiaSvgAdapter(textMeasurer);
   }

   public DrawnDiagram Draw(string description, DiagramTheme theme)
   {
      var drawing = _mermaid.Draw(description, theme);
      if(!drawing.IsDrawn) return DrawnDiagram.NotDrawnFor(drawing.Error);

      var svg = SvgSource.LoadFromSvg(_adapter.Adapt(drawing.Svg), LoadingNothing);
      return DrawnDiagram.As(() => new SvgImage { Source = svg });
   }
}
