using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.Opening_code_in_a_window;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams;

///<summary>While a person writes its code, or when that is no diagram. Otherwise it's in place of its code: see <see cref="In_an_editor_that_hides_the_code"/>.</summary>
public class In_an_editor
{
   const string LastLine = "Order *-- OrderLine";

   ///<summary>An editor that shows no diagram, or none yet.</summary>
   static EditorInAWindow EditorOf(string markdown)
   {
      var editor = new EditorInAWindow(markdown);
      editor.Window.RenderFrame();
      return editor;
   }

   ///<summary>An editor in which a person writes <paramref name="code"/>, before the text <c>after</c>, once the diagram is drawn between them.</summary>
   static EditorInAWindow EditorWithTheDiagramOf(string code)
   {
      var editor = EditorInAWindow.WithCodeBeingWritten($"before\n\n{code}\n\nafter");
      editor.Window.RenderFramesUntil(() => RoomBelowTheCode(editor) > 250);
      return editor;
   }

   ///<summary>How far below the last line of the code the text <c>after</c> is.</summary>
   static double RoomBelowTheCode(EditorInAWindow editor) => editor.BoundsOf("after")[0].Top - editor.BoundsOf("Order")[0].Top;

   static double RoomBelowTheCode(string code) => RoomBelowTheCode(EditorOf($"‸{code}\n\nafter"));

   static string AsCode(string description) => ADiagram.InMarkdown(description, language: "x");

   public class below_the_code_that_describes_it : In_an_editor
   {
      readonly EditorInAWindow _editor = EditorWithTheDiagramOf($"{ADiagram.Markdown[..^4]}‸\n```");

      Point PointInTheDiagram => new(_editor.BoundsOf(LastLine)[0].Left + 60, _editor.BoundsOf(LastLine)[0].Bottom + 60);

      [XFOnUIThread] public void it_takes_the_room_that_a_diagram_does() => RoomBelowTheCode(_editor).Must().BeGreaterThan(RoomBelowTheCode(AsCode(ADiagram.Description)) + 150);
      [XFOnUIThread] public void it_changes_nothing_of_the_document() => _editor.Markdown.Must().Be($"before\n\n{ADiagram.Markdown[..^4]}‸\n```\n\nafter");
      [XFOnUIThread] public void it_is_none_of_the_blocks() => _editor.Blocks.Count.Must().Be(3);

      [XFOnUIThread] public void a_click_on_it_puts_the_caret_in_the_code()
      {
         _editor.Window.Click(PointInTheDiagram);
         _editor.Editor.Selection.Caret.Must().Satisfy(it => it >= _editor.RangeOf(ADiagram.Description).Start && it <= _editor.RangeOf(ADiagram.Description).End);
      }

      [XFOnUIThread] public void the_caret_goes_from_the_last_line_of_the_code_to_the_text_after_it_with_the_arrow_down()
      {
         _editor.Press(PhysicalKey.ArrowDown);
         _editor.Editor.Selection.Caret.Must().BeGreaterThanOrEqualTo(_editor.RangeOf("after").Start);
      }

      [XFOnUIThread] public void the_source_view_has_only_the_code()
      {
         _editor.Editor.ShowsSource = true;
         RoomBelowTheCode(_editor).Must().BeLessThan(200);
      }

      [XFOnUIThread] public void it_is_seen() => _editor.Window.RenderFrame().SaveForInspectionAs("A diagram in an editor");
   }

   public class while_the_code_is_edited : In_an_editor
   {
      readonly EditorInAWindow _editor = EditorWithTheDiagramOf($"{ADiagram.Markdown[..^4]}‸\n```");
      readonly double _room;
      readonly RenderedFrame _frame;

      public while_the_code_is_edited()
      {
         _room = RoomBelowTheCode(_editor);
         _frame = _editor.Window.RenderFrame();
      }

      public class into_something_that_is_no_diagram : while_the_code_is_edited
      {
         public into_something_that_is_no_diagram() => _editor.Type(" *--"); // A second arrow, with nothing between the two.

         [XFOnUIThread] public void the_diagram_that_there_was_stays_so_that_the_text_after_it_does_not_move() => RoomBelowTheCode(_editor).Must().Be(_room);
         [XFOnUIThread] public void it_is_drawn_otherwise_than_one_that_is_not_outdated() => _editor.Window.RenderFramesUntil(() => _editor.Window.RenderFrame().PixelsThatDifferFrom(_frame, TheLowerHalfOfTheDiagram).Sum() > 100);

         PixelRect TheLowerHalfOfTheDiagram
         {
            get
            {
               var (code, after) = (_editor.PixelsOf(LastLine), _editor.PixelsOf("after"));
               return new PixelRect(new PixelPoint(code.X, (code.Bottom + after.Y) / 2), new PixelPoint(code.X + 200, after.Y - 20));
            }
         }

         [XFOnUIThread] public void it_is_seen_that_it_is_outdated_and_why() => _editor.Window.RenderFrame().SaveForInspectionAs("An outdated diagram in an editor");

         [XFOnUIThread] public void once_it_is_undone_all_looks_as_it_did()
         {
            _editor.Press(PhysicalKey.Z, RawInputModifiers.Control);
            new { _editor.Markdown, frame = _editor.Window.RenderFrame().Fingerprint }.Must().Be(new { Markdown = $"before\n\n{ADiagram.Markdown[..^4]}‸\n```\n\nafter", frame = _frame.Fingerprint });
         }

         [XFOnUIThread] public void text_typed_in_another_block_before_it_leaves_the_diagram_there()
         {
            _editor.Click("before").Type("x");
            RoomBelowTheCode(_editor).Must().Be(_room);
         }
      }

      [XFOnUIThread] public void it_grows_as_more_of_it_is_described()
      {
         _editor.Press(PhysicalKey.Enter).Type("OrderLine --> Product");
         _editor.Window.RenderFramesUntil(() => RoomBelowTheCode(_editor) > _room + 50);
      }
   }

   ///<summary>As a flowchart of a single row is, where the editor is so narrow that why it's outdated takes two lines.</summary>
   public class that_is_a_few_pixels_higher_than_why_it_is_outdated : In_an_editor
   {
      const string LastLineOfTheCode = "a --> b";

      readonly EditorInAWindow _editor = EditorInAWindow.WithCodeBeingWritten($"before\n\n```mermaid\nflowchart LR\n    {LastLineOfTheCode}‸\n```\n\nafter");
      readonly double _after;

      double Top(string text) => _editor.BoundsOf(text)[0].Top;

      public that_is_a_few_pixels_higher_than_why_it_is_outdated()
      {
         _editor.Editor.Width = 420;
         _editor.Editor.Background = Brushes.White;
         _editor.Window.RenderFramesUntil(() => Top("after") - Top(LastLineOfTheCode) > 80);
         _after = Top("after");
         _editor.Type(" -->");
      }

      ///<summary>The box of the error is as wide as the editor, and the diagram behind it isn't: each row of pixels is the same at the left and at the right edge of that box, where there's no text, but for how its lower edge is smoothed.</summary>
      [XFOnUIThread] public void nothing_of_it_sticks_out_below_that()
      {
         var frame = _editor.Window.RenderFramesUntil(() => ColoursAtTheEdges(_editor.Window.RenderFrame()).Any(it => it.Left == it.Right && it.Left != Colors.White));
         frame.SaveForInspectionAs("An outdated diagram that is hardly higher than its error");
         ColoursAtTheEdges(frame).Must().Satisfy(rows => rows.All(it => Math.Abs(it.Left.R - it.Right.R) < 8));
      }

      [XFOnUIThread] public void the_text_after_it_stays_where_it_was() => Top("after").Must().Be(_after);

      ///<summary>In each row of pixels from below the code to the text after it.</summary>
      IReadOnlyList<(Color Left, Color Right)> ColoursAtTheEdges(RenderedFrame frame)
      {
         const int intoTheBox = 6;
         var left = (int)_editor.BoundsOf("before")[0].Left + intoTheBox;
         var right = left + 400 - 2 * intoTheBox;
         var top = (int)_editor.BoundsOf(LastLineOfTheCode)[0].Bottom + 14;
         return [..Enumerable.Range(top, (int)Top("after") - top).Select(y => (frame.ColorAt(new PixelPoint(left, y)), frame.ColorAt(new PixelPoint(right, y))))];
      }
   }

   [XFOnUIThread] public void a_click_on_one_that_there_is_room_for_opens_nothing_as_it_would_be_no_larger()
   {
      var editor = EditorWithTheDiagramOf($"{ADiagram.Markdown[..^4]}‸\n```");
      var opened = new UnshownCodeWindows();
      editor.Editor.ShowCodeWindow = opened.Add;
      editor.Window.Click(new Point(editor.BoundsOf(LastLine)[0].Left + 60, editor.BoundsOf(LastLine)[0].Bottom + 60));
      opened.All.Must().BeEmpty();
   }

   public class typed_from_the_start : In_an_editor
   {
      readonly EditorInAWindow _editor = EditorOf("```mermaid\n‸\n```\n\nafter");

      double HeightOfTheBlock => _editor.BoundsOf("after")[0].Top;

      [XFOnUIThread] public void nothing_is_shown_below_the_empty_block() => HeightOfTheBlock.Must().Be(EditorOf("```x\n‸\n```\n\nafter").BoundsOf("after")[0].Top);

      [XFOnUIThread] public void an_error_is_shown_until_it_is_a_diagram_and_then_the_diagram_is()
      {
         var empty = HeightOfTheBlock;
         _editor.Type("graph T");
         _editor.Window.RenderFramesUntil(() => HeightOfTheBlock > empty + 20);
         HeightOfTheBlock.Must().BeLessThan(empty + 80);
         _editor.Type("D").Press(PhysicalKey.Enter).Type("a --> b");
         _editor.Window.RenderFramesUntil(() => HeightOfTheBlock > empty + 150);
      }
   }

   [XFOnUIThread] public void code_that_is_no_diagram_any_more_stays_as_it_is_shown_once_the_caret_leaves_it()
   {
      var editor = EditorWithTheDiagramOf($"{ADiagram.Markdown[..^4]}‸\n```");
      editor.Type(" *--");
      var (code, after) = (editor.BoundsOf(LastLine)[0].Top, editor.BoundsOf("after")[0].Top);
      editor.Click("before");
      (editor.BoundsOf(LastLine)[0].Top, editor.BoundsOf("after")[0].Top).Must().Be((code, after));
   }

   [XFOnUIThread] public void it_is_seen_in_a_list()
   {
      var editor = EditorInAWindow.WithCodeBeingWritten($"The text before it.\n\n- An item\n\n  {ADiagram.Markdown[..^4].ReplaceLineEndings("\n  ")}‸\n  ```\n\nThe text after it.");
      editor.Editor.Background = Brushes.White;
      editor.Window.RenderFramesUntil(() => editor.BoundsOf("The text after it.")[0].Top > 350).SaveForInspectionAs("A diagram in a list in an editor");
   }
}
