using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.Diagrams;
using Mavalonia.Markdown.Controls.Specifications.Diagrams.Editing_one_in_a_window;
using Mavalonia.Markdown.Controls.Specifications.Diffs;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.Included_code;

namespace Mavalonia.Markdown.Controls.Specifications.Opening_code_in_a_window;

public abstract class From_an_editor
{
   static Button? FindOpenButton(EditorInAWindow editor, Point at)
   {
      editor.Window.MoveThePointerTo(at);
      return OpenedCodeWindow.FindOpenButton(editor.Window);
   }

   static OpenedCodeWindow Open(EditorInAWindow editor, Point at)
   {
      editor.Window.MoveThePointerTo(at);
      return OpenedCodeWindow.ClickOpen(editor.Window);
   }

   static Rect BoundsOf(EditorInAWindow editor, Button button) => new(editor.Window.PointOf(button, default), button.Bounds.Size);

   public class of_code_that_the_person_is_writing : From_an_editor
   {
      readonly EditorInAWindow _editor = new("before\n\n```csharp\nvar one = 1;‸\n```\n\nafter");

      Point AtTheCode => _editor.BoundsOf("one")[0].Center;

      [XFOnUIThread] public void there_is_a_button_only_while_the_pointer_is_at_the_code()
      {
         (FindOpenButton(_editor, _editor.BoundsOf("before")[0].Center)?.Content as string).Must().BeNull();
         FindOpenButton(_editor, AtTheCode)!.Content.Must().Be("Open");
         (FindOpenButton(_editor, _editor.BoundsOf("after")[0].Center)?.Content as string).Must().BeNull();
      }

      [XFOnUIThread] public void it_is_to_the_right_of_the_code_and_the_pointer_can_go_there()
      {
         var button = BoundsOf(_editor, FindOpenButton(_editor, AtTheCode)!);
         button.Left.Must().BeGreaterThan(_editor.BoundsOf("1;")[0].Right);
         FindOpenButton(_editor, new Point((AtTheCode.X + button.Center.X) / 2, button.Center.Y))!.Content.Must().Be("Open");
         _editor.Editor.Background = Brushes.White;
         _editor.Window.RenderFrame().SaveForInspectionAs("The button that opens code in an editor");
      }

      [XFOnUIThread] public void a_click_on_it_opens_the_code_and_leaves_the_caret_where_it_is()
      {
         var opened = Open(_editor, AtTheCode);
         (opened.Window.Title, opened.Text, _editor.Markdown).Must().Be(("Code block · csharp", "var one = 1;", "before\n\n```csharp\nvar one = 1;‸\n```\n\nafter"));
      }

      [XFOnUIThread] public void it_goes_as_the_person_types_and_is_there_again_once_the_pointer_moves()
      {
         FindOpenButton(_editor, AtTheCode)!.Content.Must().Be("Open");
         _editor.Type("x");
         (OpenedCodeWindow.FindOpenButton(_editor.Window)?.Content as string).Must().BeNull();
         FindOpenButton(_editor, AtTheCode + new Point(1, 0))!.Content.Must().Be("Open");
      }

      [XFOnUIThread] public void it_goes_with_a_key_that_changes_the_text_and_stays_with_one_that_does_not()
      {
         _editor.Window.MoveThePointerTo(AtTheCode);
         _editor.Press(PhysicalKey.ArrowLeft).Press(PhysicalKey.C, RawInputModifiers.Control);
         var afterOthers = LabelOfOpenButton();
         _editor.Press(PhysicalKey.Backspace);
         (afterOthers, LabelOfOpenButton()).Must().Be(("Open", (string?)null));

         string? LabelOfOpenButton() => OpenedCodeWindow.FindOpenButton(_editor.Window)?.Content as string;
      }

      [XFOnUIThread] public void a_click_on_a_link_in_the_window_is_one_in_the_editor()
      {
         _editor.Link("one");
         var opened = Open(_editor, AtTheCode);
         opened.Window.Click(opened.BoundsOf("one").Center, RawInputModifiers.Control);
         _editor.LinkClicks.Select(it => (it.Target, it.KeyModifiers)).Must().SequenceEqual([("to: one", KeyModifiers.Control)]);
      }

      [XFOnUIThread] public void the_pointer_shows_that_a_link_in_the_window_can_be_clicked_with_Ctrl_as_in_the_editor()
      {
         _editor.Link("one");
         var opened = Open(_editor, AtTheCode);
         (CursorWith(RawInputModifiers.None), CursorWith(RawInputModifiers.Control)).Must().Be(("Ibeam", "Hand"));

         string CursorWith(RawInputModifiers modifiers)
         {
            opened.Window.MoveThePointerTo(opened.BoundsOf("one").Center, modifiers);
            return opened.View.Cursor!.ToString();
         }
      }

      [XFOnUIThread] public void it_shows_the_code_as_it_was_when_it_was_opened()
      {
         var opened = Open(_editor, AtTheCode);
         _editor.Type("x");
         opened.Text.Must().Be("var one = 1;");
      }
   }

   public class of_code_that_is_wider_than_the_editor : From_an_editor
   {
      [XFOnUIThread] public void the_button_is_over_the_corner_of_it()
      {
         var editor = new EditorInAWindow($"before\n\n```\nstart {string.Concat(Enumerable.Repeat("long ", 60))}\n```\n\nafter‸");
         BoundsOf(editor, FindOpenButton(editor, editor.BoundsOf("start")[0].Center)!).Must().Satisfy(it => it.Right > 760 && it.Right < 790);
      }
   }

   public class of_a_diff : From_an_editor
   {
      readonly DiffInAnEditor _editor = new($"before\n\n{ADiff.Markdown}\n\n‸after");

      Point AtTheDiff => _editor.Window.PointOf(_editor.Sides.After, new(20, 20));

      [XFOnUIThread] public void it_is_opened_side_by_side()
      {
         var opened = Open(_editor, AtTheDiff);
         (opened.Text, opened.Sides.LinesAfter.Count > 10).Must().Be((ADiff.Code, true));
      }

      [XFOnUIThread] public void a_link_over_its_code_is_in_the_window_too()
      {
         _editor.Link("it.Quantity");
         var opened = Open(_editor, AtTheDiff);
         opened.Window.Click(opened.Sides.InTheWindow(opened.Sides.After, "it.Quantity").Center, RawInputModifiers.Control);
         _editor.ClickedLinks.Must().SequenceEqual(["to: it.Quantity"]);
      }

      [XFOnUIThread] public void one_that_is_shown_as_it_is_written_can_be_opened_too()
      {
         _editor.ShowDiffsAs(DiffLayout.Unified);
         Open(_editor, _editor.BoundsOf("decimal _total")[0].Center).Text.Must().Be(ADiff.Code);
      }

      [XFOnUIThread] public void its_buttons_are_seen()
      {
         _editor.Editor.Background = Brushes.White;
         FindOpenButton(_editor, AtTheDiff);
         _editor.Window.RenderFrame().SaveForInspectionAs("The buttons of a diff in an editor");
      }
   }

   public class of_a_diagram : From_an_editor
   {
      readonly EditorWithADiagram _editor = new($"‸before\n\n{ADiagram.Markdown}\n\nafter", ADiagram.Description);

      [XFOnUIThread] public void a_link_beside_the_one_to_edit_it_opens_it()
      {
         var link = _editor.LinkToOpen.Center;
         var opened = OpenedCodeWindow.OpenBy(() => _editor.InAWindow.Window.Click(link));
         (opened.Window.Title, opened.Text, _editor.IsOpen, _editor.InAWindow.LinkClicks.Count).Must().Be(("Code block · mermaid", ADiagram.Description, false, 0));
      }

      [XFOnUIThread] public void there_is_no_button_over_it()
      {
         var at = _editor.LinkToOpen.Center;
         (FindOpenButton(_editor.InAWindow, at)?.Content as string).Must().BeNull();
      }
   }

   public class of_a_diagram_in_a_window_of_another_program : From_an_editor
   {
      readonly EditorWithADiagram _editor = new(EditorInAWindow.OfAnotherProgram($"before\n\n{ADiagram.Markdown}\n\nafter"), ADiagram.Description);

      [XFOnUIThread] public void there_is_a_link_to_open_it_only_while_the_application_shows_windows()
      {
         _editor.LinksToWindows.Must().BeEmpty();
         _editor.InAWindow.Editor.ShowCodeWindow = _ => Task.CompletedTask;
         _editor.LinksToWindows.Must().HaveCount(1);
         _editor.InAWindow.Editor.ShowCodeWindow = null;
         _editor.LinksToWindows.Must().BeEmpty();
      }
   }

   public class of_included_code : From_an_editor
   {
      [XFOnUIThread] public void the_code_below_the_line_is_opened()
      {
         var editor = new EditorInAWindow($"before‸\n\n{ACodeFile.InclusionOfTheRegion}\n\nafter", codeFiles: ACodeFile.InMemory);
         editor.Window.RenderFrame();
         var line = editor.BoundsOf(ACodeFile.InclusionOfTheRegion)[0];
         var opened = Open(editor, new Point(line.Left + 20, line.Bottom + 40));
         (opened.Window.Title, opened.Text).Must().Be(("Code block · csharp", ACodeFile.Region));
      }
   }
}
