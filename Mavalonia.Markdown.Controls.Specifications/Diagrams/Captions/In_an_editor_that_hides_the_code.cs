using Avalonia;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Captions;

///<summary>As it does unless a person is writing the code: see <see cref="In_an_editor"/> for that.</summary>
public class In_an_editor_that_hides_the_code
{
   static readonly string[] BothPages = [ShownLink.OnReadingClassDiagrams, ShownLink.OnWritingClassDiagrams];

   readonly EditorInAWindow _editor = new($"‸before\n\n{ADiagram.Markdown}\n\nafter");

   public In_an_editor_that_hides_the_code()
   {
      _editor.Editor.Background = Brushes.White;
      _editor.Window.RenderFramesUntil(() => _editor.Blocks[1].StartsWith("diagram", StringComparison.Ordinal));
   }

   Rect BoundsOfTheDiagram => _editor.BoundsOf(ADiagram.Description)[0];

   [XFOnUIThread] public void the_links_are_in_the_upper_part_of_the_diagram() =>
      ShownLink.In(_editor, new Rect(0, BoundsOfTheDiagram.Top, 800, 30)).Select(it => it.Target).Must().SequenceEqual(BothPages);

   [XFOnUIThread] public void it_is_shown_only_while_the_pointer_is_at_the_diagram_and_moves_nothing()
   {
      _editor.Window.MoveThePointerTo(_editor.BoundsOf("before")[0].Center);
      var (after, without) = (_editor.BoundsOf("after")[0].Top, _editor.Window.RenderFrame().Fingerprint);
      _editor.Window.MoveThePointerTo(BoundsOfTheDiagram.Center);
      new { isAnother = _editor.Window.RenderFrame().Fingerprint != without, after = _editor.BoundsOf("after")[0].Top }.Must().Be(new { isAnother = true, after });
      _editor.Window.RenderFrame().SaveForInspectionAs("The caption of a diagram in place of its code in an editor");
   }

   [XFOnUIThread] public void a_click_on_one_leaves_the_caret_where_it_is()
   {
      _editor.Window.Click(ShownLink.In(_editor, new Rect(0, BoundsOfTheDiagram.Top, 800, 30))[0].Bounds.Center);
      _editor.Editor.Selection.Caret.Must().Be(0);
   }

   [XFOnUIThread] public void where_the_editor_is_narrow_they_are_below_the_diagram()
   {
      _editor.Editor.Width = 200;
      _editor.Window.RenderFrame();
      var bottom = BoundsOfTheDiagram.Bottom;
      ShownLink.In(_editor, new Rect(300, bottom, 200, _editor.BoundsOf("after")[0].Top - bottom)).Select(it => it.Target).Order().Must().SequenceEqual(BothPages.Order());
   }
}
