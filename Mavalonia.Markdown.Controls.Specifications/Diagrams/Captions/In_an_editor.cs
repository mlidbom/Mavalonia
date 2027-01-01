using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Captions;

///<summary>While a person writes the code, so that the diagram is below that. Once they don't, it's in place of the code: see <see cref="In_an_editor_that_hides_the_code"/>.</summary>
public partial class In_an_editor
{
   const string LastLine = "Order *-- OrderLine";
   static readonly string[] BothPages = [ShownLink.OnReadingClassDiagrams, ShownLink.OnWritingClassDiagrams];

   readonly EditorInAWindow _editor;

   In_an_editor(string code, Func<EditorInAWindow, bool> isShown)
   {
      _editor = EditorInAWindow.WithCodeBeingWritten($"before\n\n{code}\n\nafter");
      _editor.Window.RenderFramesUntil(() => isShown(_editor));
   }

   double TopOf(string text) => _editor.BoundsOf(text)[0].Top;

   ///<summary>All of the width of the window, from <paramref name="top"/> to <paramref name="bottom"/>.</summary>
   static Rect Across(double top, double bottom) => new(0, top, 800, bottom - top);

   static bool IsADiagramBelow(EditorInAWindow editor, string lastLine) => editor.BoundsOf("after")[0].Top - editor.BoundsOf(lastLine)[0].Top > 250;

   public class of_a_diagram : In_an_editor
   {
      public of_a_diagram() : base($"{ADiagram.Markdown[..^4]}‸\n```", it => IsADiagramBelow(it, LastLine)) {}

      double TopOfTheDiagram => _editor.BoundsOf(LastLine)[0].Bottom + 12;

      ///<summary>The first lines of the diagram, where the links are.</summary>
      Rect TopPart => Across(TopOfTheDiagram, TopOfTheDiagram + 30);

      Point MiddleOfTheDiagram => new(120, (TopOfTheDiagram + TopOf("after")) / 2);

      [XFOnUIThread] public void a_click_with_Ctrl_on_each_of_its_links_tells_the_application_where_it_leads() => ShownLink.In(_editor, TopPart).Select(it => it.Target).Must().SequenceEqual(BothPages);

      [XFOnUIThread] public void a_click_alone_on_one_tells_that_no_key_was_pressed_as_on_any_link()
      {
         var link = ShownLink.In(_editor, TopPart)[0].Bounds.Center;
         _editor.LinkClicks.Clear();
         _editor.Window.Click(link);
         _editor.LinkClicks.Select(it => (it.Target, it.KeyModifiers)).Must().SequenceEqual([(ShownLink.OnReadingClassDiagrams, KeyModifiers.None)]);
      }

      [XFOnUIThread] public void the_pointer_shows_that_one_can_be_clicked_only_with_Ctrl()
      {
         var link = ShownLink.In(_editor, TopPart)[0].Bounds.Center;
         _editor.Window.MoveThePointerTo(link);
         _editor.RenderedView.Cursor!.ToString().Must().Be(nameof(StandardCursorType.Ibeam));
      }

      [XFOnUIThread] public void it_is_shown_only_while_the_pointer_is_at_the_diagram_and_moves_nothing()
      {
         _editor.Window.MoveThePointerTo(_editor.BoundsOf("before")[0].Center);
         var (after, without) = (TopOf("after"), _editor.Window.RenderFrame());
         _editor.Window.MoveThePointerTo(_editor.BoundsOf("Total")[0].Center);
         var atTheCode = _editor.Window.RenderFrame();
         _editor.Window.MoveThePointerTo(MiddleOfTheDiagram);
         var atTheDiagram = _editor.Window.RenderFrame();
         new { isShownAtTheCode = HasChanged(atTheCode), isShownAtTheDiagram = HasChanged(atTheDiagram), after = TopOf("after") }.Must().Be(new { isShownAtTheCode = false, isShownAtTheDiagram = true, after });

         bool HasChanged(RenderedFrame frame) => frame.PixelsThatDifferFrom(without, PixelRect.FromRect(TopPart, scale: 1)).Sum() > 0;
      }

      [XFOnUIThread] public void it_goes_once_the_diagram_does()
      {
         _editor.Window.MoveThePointerTo(MiddleOfTheDiagram);
         _editor.Press(PhysicalKey.A, RawInputModifiers.Control).Type("x");
         var withThePointerThere = _editor.Window.RenderFrame().Fingerprint;
         _editor.Window.MoveThePointerTo(new Point(400, 500));
         _editor.Window.RenderFrame().Fingerprint.Must().Be(withThePointerThere);
      }

      [XFOnUIThread] public void it_is_seen()
      {
         _editor.Editor.Background = Brushes.White;
         _editor.Window.MoveThePointerTo(MiddleOfTheDiagram);
         _editor.Window.RenderFrame().SaveForInspectionAs("The caption of a diagram in an editor");
      }
   }

   public class of_code_with_an_error : In_an_editor
   {
      const string FirstLine = "classDiagram";

      public of_code_with_an_error() : base(ADiagram.InMarkdown($"{ADiagram.DescriptionWithAnError}‸"), it => it.BoundsOf("after")[0].Top - it.BoundsOf("Total")[0].Top > 50) {}

      Rect BesideTheFirstLine => Across(TopOf(FirstLine) - 8, _editor.BoundsOf(FirstLine)[0].Bottom);

      [XFOnUIThread] public void the_links_are_to_the_right_of_the_first_line_which_says_the_type()
      {
         var links = ShownLink.In(_editor, BesideTheFirstLine);
         links.Select(it => it.Target).Must().SequenceEqual(BothPages);
         links[0].Bounds.Left.Must().BeGreaterThan(_editor.BoundsOf(FirstLine)[0].Right);
      }

      [XFOnUIThread] public void they_hide_none_of_that_line()
      {
         var firstLine = _editor.PixelsOf(FirstLine);
         var without = _editor.Window.RenderFrame();
         _editor.Window.MoveThePointerTo(_editor.BoundsOf("Total")[0].Center);
         _editor.Window.RenderFrame().PixelsThatDifferFrom(without, firstLine).Sum().Must().Be(0);
      }

      [XFOnUIThread] public void they_are_shown_while_the_pointer_is_at_the_error_too()
      {
         _editor.Window.MoveThePointerTo(_editor.BoundsOf("before")[0].Center);
         var without = _editor.Window.RenderFrame();
         _editor.Window.MoveThePointerTo(new Point(60, TopOf("after") - 30));
         var frame = _editor.Window.RenderFrame();
         frame.SaveForInspectionAs("The caption of code with an error in an editor");
         frame.PixelsThatDifferFrom(without, PixelRect.FromRect(BesideTheFirstLine, scale: 1)).Sum().Must().BeGreaterThan(0); // Only there, as the error and a diagram below it can be another meanwhile.
      }
   }

   public class of_an_outdated_diagram : In_an_editor
   {
      public of_an_outdated_diagram() : base($"{ADiagram.Markdown[..^4]}‸\n```", it => IsADiagramBelow(it, LastLine)) => _editor.Type(" *--"); // A second arrow, with nothing between the two.

      [XFOnUIThread] public void they_are_beside_the_first_line_so_that_the_error_over_the_diagram_is_read()
      {
         ShownLink.In(_editor, Across(TopOf("classDiagram") - 8, _editor.BoundsOf("classDiagram")[0].Bottom)).Select(it => it.Target).Must().SequenceEqual(BothPages);
         _editor.Window.RenderFrame().SaveForInspectionAs("The caption of an outdated diagram in an editor");
      }
   }
}
