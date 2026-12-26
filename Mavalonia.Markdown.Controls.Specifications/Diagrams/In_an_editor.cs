using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams;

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

   ///<summary>An editor of <paramref name="code"/> and the text <c>after</c>, once the diagram is drawn between them.</summary>
   static EditorInAWindow EditorWithTheDiagramOf(string code)
   {
      var editor = EditorOf($"before\n\n{code}\n\nafter");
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

   public class that_is_wider_than_the_editor : In_an_editor
   {
      ///<summary>Of another window, which takes the focus, so it's before that of <see cref="_editor"/>.</summary>
      readonly double _roomWithoutTheDiagram = RoomBelowTheHeader(EditorOf($"‸before\n\n{AsCode(ADiagram.DescriptionOfAWideOne)}\n\nafter"));

      readonly EditorInAWindow _editor = EditorOf($"‸before\n\n{ADiagram.MarkdownOfAWideOne}\n\nafter");
      readonly List<string> _opened = [];
      bool _isAskedByTheEditor;

      public that_is_wider_than_the_editor() => WaitForTheDiagram();

      static double RoomBelowTheHeader(EditorInAWindow editor) => editor.BoundsOf("after")[0].Top - editor.BoundsOf("flowchart LR")[0].Top;

      void WaitForTheDiagram() => _editor.Window.RenderFramesUntil(() => RoomBelowTheHeader(_editor) > _roomWithoutTheDiagram + 10);

      void Open(object? sender, OpenCodeBlockRequestedEventArgs request)
      {
         _isAskedByTheEditor = ReferenceEquals(sender, _editor.Editor);
         _opened.Add(request.CodeBlock.Text.Value);
      }

      ///<summary>Just above the space between the diagram and the text after it.</summary>
      void ClickTheDiagram() => _editor.Window.Click(new Point(_editor.BoundsOf("after")[0].Left + 100, _editor.BoundsOf("after")[0].Top - 24));

      bool IsTheCaretInTheCode => _editor.RangeOf(ADiagram.DescriptionOfAWideOne) is var code && _editor.Editor.Selection.Caret >= code.Start && _editor.Editor.Selection.Caret <= code.End;

      [XFOnUIThread] public void a_click_on_it_has_the_application_open_its_block()
      {
         _editor.Editor.OpenCodeBlockRequested += Open;
         ClickTheDiagram();
         new { asked = _isAskedByTheEditor, opened = string.Join('|', _opened) }.Must().Be(new { asked = true, opened = ADiagram.DescriptionOfAWideOne });
      }

      [XFOnUIThread] public void a_click_on_it_puts_the_caret_in_the_code_whether_or_not_the_application_opens_it()
      {
         ClickTheDiagram();
         var without = IsTheCaretInTheCode;
         _editor.Click("before");
         _editor.Editor.OpenCodeBlockRequested += Open;
         ClickTheDiagram();
         new { without, with = IsTheCaretInTheCode }.Must().Be(new { without = true, with = true });
      }

      [XFOnUIThread] public void a_click_on_the_code_opens_nothing()
      {
         _editor.Editor.OpenCodeBlockRequested += Open;
         _editor.Click("flowchart LR");
         _opened.Must().BeEmpty();
      }

      [XFOnUIThread] public void a_click_opens_nothing_once_the_application_no_longer_listens()
      {
         _editor.Editor.OpenCodeBlockRequested += Open;
         _editor.Editor.OpenCodeBlockRequested -= Open;
         ClickTheDiagram();
         _opened.Must().BeEmpty();
      }

      [XFOnUIThread] public void a_click_opens_nothing_while_the_code_is_no_diagram_and_the_one_before_is_shown()
      {
         _editor.Editor.OpenCodeBlockRequested += Open;
         var end = _editor.RangeOf(ADiagram.DescriptionOfAWideOne).End;
         _editor.Editor.Selection = new(end, end);
         _editor.Type(" }{");
         WaitForTheDiagram();
         ClickTheDiagram();
         _opened.Must().BeEmpty();
      }

      [XFOnUIThread] public void the_pointer_shows_that_it_can_be_clicked_only_while_the_application_opens_it()
      {
         var over = new Point(_editor.BoundsOf("after")[0].Left + 100, _editor.BoundsOf("after")[0].Top - 24);
         _editor.Window.MoveThePointerTo(over);
         var without = _editor.RenderedView.Cursor?.ToString();
         _editor.Editor.OpenCodeBlockRequested += Open;
         _editor.Window.MoveThePointerTo(over + new Point(1, 0));
         new { without, with = _editor.RenderedView.Cursor?.ToString() }.Must().Be(new { without = (string?)nameof(StandardCursorType.Ibeam), with = (string?)nameof(StandardCursorType.Hand) });
      }
   }

   [XFOnUIThread] public void a_click_on_one_that_there_is_room_for_opens_nothing_as_it_would_be_no_larger()
   {
      var editor = EditorWithTheDiagramOf($"{ADiagram.Markdown[..^4]}‸\n```");
      var opened = 0;
      editor.Editor.OpenCodeBlockRequested += (_, _) => opened++;
      editor.Window.Click(new Point(editor.BoundsOf(LastLine)[0].Left + 60, editor.BoundsOf(LastLine)[0].Bottom + 60));
      opened.Must().Be(0);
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

   [XFOnUIThread] public void each_of_two_keeps_the_diagram_that_it_was()
   {
      var editor = EditorOf($"{ADiagram.InMarkdown("graph TD\n    one")}\n\nbetween\n\n{ADiagram.InMarkdown("graph TD\n    two --> three --> four‸")}\n\nafter");
      editor.Window.RenderFramesUntil(() => editor.BoundsOf("after")[0].Top > 350 && editor.BoundsOf("between")[0].Top > 100);
      var (between, after) = (editor.BoundsOf("between")[0].Top, editor.BoundsOf("after")[0].Top);
      editor.Type(" }{");
      editor.Click("one").Press(PhysicalKey.End).Type(" }{");
      (editor.BoundsOf("between")[0].Top, editor.BoundsOf("after")[0].Top).Must().Be((between, after));
   }

   [XFOnUIThread] public void it_is_seen_in_a_list()
   {
      var editor = EditorOf($"The text before it.‸\n\n- An item\n\n  {ADiagram.Markdown.ReplaceLineEndings("\n  ")}\n\nThe text after it.");
      editor.Editor.Background = Brushes.White;
      editor.Window.RenderFramesUntil(() => editor.BoundsOf("The text after it.")[0].Top > 350).SaveForInspectionAs("A diagram in a list in an editor");
   }
}
