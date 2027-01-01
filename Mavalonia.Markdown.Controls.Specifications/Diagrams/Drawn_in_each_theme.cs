using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Styling;
using Compze.Must;
using Mavalonia.Markdown.Controls.Rendered.Diagrams;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams;

public class Drawn_in_each_theme
{
   ///<summary>A view that shows the diagram of <paramref name="description"/>, and a frame of it.</summary>
   static (ViewInAWindow View, RenderedFrame Frame) Draw(string description, ThemeVariant theme)
   {
      var view = new ViewInAWindow(ADiagram.InMarkdown(description), theme);
      view.Window.RenderFramesUntil(() => view.IsDrawnAsDiagram(description));
      return (view, view.Window.RenderFrame()); // A new frame, as the diagram may have been laid out after the last one was rendered.
   }

   ///<summary>A frame of the diagram of <paramref name="description"/> in <paramref name="view"/>, on a page and in a box that are gray in every theme. So two of them differ only in the diagram itself.</summary>
   static RenderedFrame RenderOnGray(ViewInAWindow view, string description)
   {
      view.ScrollViewer.Background = Brushes.Gray;
      view.ScrollViewer.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden; // It has the colours of the theme, and is there where the diagram is higher than the window.
      view.View.CodeBackground = Brushes.Gray; // Opaque: the colour of the box is otherwise mixed with one of the theme.
      view.Window.RenderFramesUntil(() => view.IsDrawnAsDiagram(description));
      return view.Window.RenderFrame();
   }

   ///<summary>One of each type that a person can insert.</summary>
   [XFOnUIThread] public void each_type_of_diagram_is_as_large_and_has_other_colours()
   {
      foreach(var example in DiagramExamples.WithButtons.Concat(DiagramExamples.Others))
      {
         var (name, description) = (example.Name, example.Source);
         var (light, dark) = (Draw(description, ThemeVariant.Light), Draw(description, ThemeVariant.Dark));
         light.Frame.SaveForInspectionAs($"{name} in the light theme");
         dark.Frame.SaveForInspectionAs($"{name} in the dark theme");
         var hasOtherColours = RenderOnGray(light.View, description).Fingerprint != RenderOnGray(dark.View, description).Fingerprint;
         new { name, dark.View.BoundsOf(description).Size, hasOtherColours }.Must().Be(new { name, light.View.BoundsOf(description).Size, hasOtherColours = true });
      }
   }

   ///<summary>Of a box, which has one in Mermaid's own themes. It's what is behind the diagram, seen through a little black.</summary>
   [XFOnUIThread] public void a_box_has_a_shadow()
   {
      const string description = "flowchart TD\n    a[One]";
      var (view, frame) = Draw(description, ThemeVariant.Light);
      var area = view.PixelsOf(description);
      var background = frame.ColorAt(area.TopLeft + new PixelPoint(2, 2));
      var shadow = (byte)Math.Round(background.R * 0.94);
      var colours = from x in Enumerable.Range(area.X, area.Width) from y in Enumerable.Range(area.Y, area.Height) select frame.ColorAt(new PixelPoint(x, y));
      colours.Count(it => it.R == it.G && Math.Abs(it.R - shadow) <= 1).Must().BeGreaterThan(200);
   }
}
