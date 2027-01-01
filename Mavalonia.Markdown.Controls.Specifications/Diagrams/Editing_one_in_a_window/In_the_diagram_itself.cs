using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Styling;
using Compze.Must;
using Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Editing_one_in_a_window;

///<summary>What Mavalonia does with the messages of the diagram editor. What a person can do in that is specified in our fork of Visimer, and that the two fit together in Mavalonia.EditorPlugins.EditorProcess.Specifications.UsingRealWindows.</summary>
public class In_the_diagram_itself
{
   static readonly string Markdown = $"before\n\n{ADiagram.Markdown}\n\nafter";

   readonly DiagramEditorPageTestDouble _page = new();
   readonly EditorWithADiagram _editor = new($"‸{Markdown}", ADiagram.Description);
   DiagramWindowAsSeen? _opened;

   DiagramWindowAsSeen Window => _opened ??= Open(DiagramEditor.DefaultResponseTimeout);

   DiagramWindowAsSeen Open(TimeSpan responseTimeout)
   {
      _editor.InAWindow.Editor.CreateDiagramEditor = _ => new DiagramEditor(_page) { ResponseTimeout = responseTimeout };
      return _opened = _editor.OpenWindow();
   }

   string Document => _editor.InAWindow.Editor.Document.Text;

   static string Rename(string source) => source.Replace("Order", "Purchase", StringComparison.Ordinal);
   static readonly string Renamed = Rename(ADiagram.Description);

   [XFOnUIThread] public void the_diagram_of_the_source_is_shown()
   {
      _ = Window;
      (_page.Source, _page.Theme).Must().Be((ADiagram.Description, "default"));
   }

   [XFOnUIThread] public void the_diagram_follows_the_source()
   {
      Window.TypeAtTheEnd("\nOrder --> Product");
      _page.Source.Must().Be(Window.Source);
   }

   public class an_error : In_the_diagram_itself
   {
      const string Error = "Line 5, column 25: Expected a line break or the end of the text, got `*`.";

      public an_error()
      {
         Window.TypeAtTheEnd(" *--"); // A second arrow, with nothing between the two.
         Window.Window.RenderFramesUntil(() => _page.Error is not null);
      }

      [XFOnUIThread] public void in_the_source_is_said_as_it_is_in_the_document() => _page.Error.Must().Be(Error);

      [XFOnUIThread] public void goes_once_it_is_corrected()
      {
         Window.Press(PhysicalKey.Backspace, times: 4);
         Window.Window.RenderFramesUntil(() => _page.Error is null);
      }

      [XFOnUIThread] public void is_said_when_the_page_is_loaded_again()
      {
         _page.FinishLoading();
         _page.Error.Must().Be(Error);
      }

      [XFOnUIThread] public void is_that_there_is_no_source_when_there_is_none() => (Window.Write("").Source, _page.Error).Must().Be(("", "There is no source."));
   }

   [XFOnUIThread] public void it_follows_the_theme()
   {
      _ = Window;
      _editor.InAWindow.Window.Theme = ThemeVariant.Dark;
      _page.Theme.Must().Be("dark");
   }

   [XFOnUIThread] public void an_application_can_have_a_picture_there_instead()
   {
      _editor.InAWindow.Editor.HasDiagramEditor = false;
      Window.Window.RenderFramesUntil(() => Window.SizeOfTheDiagram is not null);
      _page.Source.Must().BeNull();
   }

   [XFOnUIThread] public void it_is_still_there_after_the_application_has_hidden_the_window_and_shown_it_again()
   {
      Window? shown = null;
      _editor.InAWindow.Editor.ShowDiagramWindow = window => _editor.InAWindow.Window.ShowOwned(shown = window);
      _ = Window;
      var owner = (Window)shown!.Owner!;
      shown.Hide();
      shown.Show(owner);
      _page.Change(Rename);
      Window.Source.Must().Be(Renamed);
   }

   public class a_change : In_the_diagram_itself
   {
      public a_change() => _ = Window;

      [XFOnUIThread] public void is_in_the_source_beside_it()
      {
         _page.Change(Rename);
         Window.Source.Must().Be(Renamed);
      }

      [XFOnUIThread] public void leaves_the_caret_where_it_is_in_the_rest_of_the_source()
      {
         Window.Press(PhysicalKey.End, RawInputModifiers.Control);
         _page.Change(it => it.Replace("classDiagram", "classDiagram\n    direction LR", StringComparison.Ordinal));
         Window.Type("x").Source.Must().Be($"{ADiagram.Description.Replace("classDiagram", "classDiagram\n    direction LR", StringComparison.Ordinal)}x");
      }

      [XFOnUIThread] public void that_is_made_in_the_source_as_it_has_become_beside_it_is_in_that()
      {
         Window.TypeAtTheEnd("x");
         _page.Change(Rename);
         Window.Source.Must().Be($"{Renamed}x");
      }

      [XFOnUIThread] public void that_was_made_in_an_older_source_is_ignored_and_the_diagram_is_that_of_the_source_again()
      {
         Window.TypeAtTheEnd("x");
         _page.ChangeOutdated(ADiagram.Description, Rename);
         (Window.Source, _page.Source).Must().Be(($"{ADiagram.Description}x", $"{ADiagram.Description}x"));
      }

      [XFOnUIThread] public void is_in_the_document_once_it_is_accepted_there()
      {
         _page.Change(Rename);
         var before = Document;
         _page.Request("accept");
         (before, Document, _editor.IsOpen).Must().Be((Markdown, Markdown.Replace(ADiagram.Description, Renamed, StringComparison.Ordinal), false));
      }

      [XFOnUIThread] public void is_asked_about_when_the_window_is_left_from_there()
      {
         _page.Change(Rename);
         _page.Request("cancel");
         (Window.Says, _editor.IsOpen).Must().Be(("Discard your changes?", true));
      }

      [XFOnUIThread] public void before_the_page_is_loaded_again_and_one_after_that_are_undone_one_by_one()
      {
         _page.Change(Rename);
         _page.FinishLoading();
         _page.Change(it => $"{it}\nPurchase --> Product");
         _page.Request("undo");
         (Window.Source, _page.Source).Must().Be((Renamed, Renamed));
      }

      public class of_several_steps_and_another_one : a_change
      {
         static string Extend(string source) => $"{source}\nPurchase --> Product";

         public of_several_steps_and_another_one()
         {
            _page.Change(it => it.Replace("Order", "Pur", StringComparison.Ordinal), it => it.Replace("Pur", "Purchase", StringComparison.Ordinal));
            _page.Change(Extend);
         }

         [XFOnUIThread] public void are_undone_one_by_one_from_there()
         {
            _page.Request("undo");
            var once = (Window.Source, _page.Source, _page.CanUndo, _page.CanRedo);
            _page.Request("undo");
            (once, (Window.Source, _page.Source, _page.CanUndo, _page.CanRedo)).Must().Be(((Renamed, Renamed, true, true), (ADiagram.Description, ADiagram.Description, false, true)));
         }

         [XFOnUIThread] public void are_undone_one_by_one_in_the_source_too() => Window.Press(PhysicalKey.Z, RawInputModifiers.Control, times: 2).Source.Must().Be(ADiagram.Description);

         [XFOnUIThread] public void can_be_redone_from_there()
         {
            _page.Request("undo");
            _page.Request("redo");
            (Window.Source, _page.CanUndo, _page.CanRedo).Must().Be((Extend(Renamed), true, false));
         }
      }
   }

   public class accepting_while_a_label_is_being_typed : In_the_diagram_itself
   {
      [XFOnUIThread] public void puts_the_label_in_the_document()
      {
         var window = Window;
         _page.TypeLabel(Rename);
         window.Click("OK");
         (Document, _editor.IsOpen).Must().Be((Markdown.Replace(ADiagram.Description, Renamed, StringComparison.Ordinal), false));
      }

      public class that_can_be_no_label : accepting_while_a_label_is_being_typed
      {
         public that_can_be_no_label()
         {
            var window = Window;
            _page.TypeLabel(Rename);
            _page.IsLabelValid = false;
            window.Click("OK");
         }

         [XFOnUIThread] public void changes_nothing() => (Document, _editor.IsOpen).Must().Be((Markdown, true));
         [XFOnUIThread] public void gives_the_diagram_the_keyboard_focus_for_the_person_to_go_on_with_the_label() => _page.Control.IsFocused.Must().BeTrue();
      }
   }

   ///<summary>In the diagram, it's the page that deals with it.</summary>
   public class the_Escape_key_in_the_source : In_the_diagram_itself
   {
      const string Question = "Discard your changes?";

      public the_Escape_key_in_the_source() => _ = Window;

      void PressEscape(int times = 1) => Window.Press(PhysicalKey.Escape, times: times);

      [XFOnUIThread] public void closes_the_window_when_nothing_is_open_in_the_diagram()
      {
         PressEscape();
         _editor.IsOpen.Must().BeFalse();
      }

      [XFOnUIThread] public void asks_about_a_change_when_nothing_is_open_in_the_diagram()
      {
         _page.Change(Rename);
         PressEscape();
         (Window.Says, _editor.IsOpen).Must().Be((Question, true));
      }

      [XFOnUIThread] public void asks_about_a_change_in_the_diagram_that_is_still_on_its_way()
      {
         _page.ChangeLater(Rename);
         PressEscape();
         (Window.Source, Window.Says, _editor.IsOpen).Must().Be((Renamed, Question, true));
      }

      public class while_a_dialog_is_open_in_the_diagram : the_Escape_key_in_the_source
      {
         public while_a_dialog_is_open_in_the_diagram() => _page.HasDialog = true;

         [XFOnUIThread] public void closes_that_and_not_the_window()
         {
            PressEscape();
            (_page.HasDialog, _editor.IsOpen).Must().Be((false, true));
         }

         [XFOnUIThread] public void asks_nothing_about_a_change()
         {
            _page.Change(Rename);
            PressEscape();
            (Window.Says, _editor.IsOpen).Must().Be(((string?)null, true));
         }

         [XFOnUIThread] public void leaves_the_keyboard_focus_in_the_source()
         {
            PressEscape();
            Window.Type("x").Source.Must().Be($"x{ADiagram.Description}");
         }

         [XFOnUIThread] public void closes_the_window_when_it_is_pressed_again()
         {
            PressEscape(times: 2);
            _editor.IsOpen.Must().BeFalse();
         }

         [XFOnUIThread] public void closes_the_window_when_it_is_pressed_again_before_the_dialog_is_closed()
         {
            _page.Responds = false;
            PressEscape(times: 2);
            var before = _editor.IsOpen;
            _page.RespondAfterAll();
            (before, _editor.IsOpen).Must().Be((true, false));
         }

         [XFOnUIThread] public void goes_back_from_a_question_first()
         {
            _page.Change(Rename);
            Window.Click("Cancel");
            var asked = Window.Says;
            PressEscape();
            (asked, Window.Says, _page.HasDialog, _editor.IsOpen).Must().Be((Question, (string?)null, true, true));
         }
      }
   }

   public class when_it_does_not_work : In_the_diagram_itself
   {
      const string SourceCanBeEdited = "You can still edit the source to the left.";
      static readonly TimeSpan Short = TimeSpan.FromMilliseconds(50);

      [XFOnUIThread] public void since_its_engine_is_not_installed_that_is_said_with_a_link_to_it()
      {
         _page.Responds = false;
         var window = Window;
         _page.Fail(DiagramEditorFailureKind.EngineNotInstalled, "not found");
         window.DiagramEditorFailureText.Must().Be($"The diagram editor can’t be shown\nMicrosoft Edge WebView2 Runtime isn’t installed on this computer, and the diagram editor needs it.\nGet it from Microsoft\n{SourceCanBeEdited}");
         window.Window.RenderFrame().SaveForInspectionAs("The engine of the diagram editor isn't installed");
      }

      [XFOnUIThread] public void since_its_engine_fails_what_that_reports_is_said()
      {
         _page.Responds = false;
         var window = Window;
         _page.Fail(DiagramEditorFailureKind.NotShown, "The group is in the wrong state.");
         window.DiagramEditorFailureText.Must().Be($"The diagram editor can’t be shown\nSomething went wrong as it was opened.\nDetails\nThe group is in the wrong state.\n{SourceCanBeEdited}");
      }

      public class since_it_is_not_loaded_in_time : when_it_does_not_work
      {
         readonly string _said;

         public since_it_is_not_loaded_in_time()
         {
            _page.Responds = false;
            var window = Open(Short);
            window.Window.RenderFramesUntil(() => window.DiagramEditorFailureText is not null);
            _said = window.DiagramEditorFailureText!;
         }

         [XFOnUIThread] public void that_is_said() => _said.Must().Be($"The diagram editor can’t be shown\nIt hasn’t appeared within 5 seconds.\n{SourceCanBeEdited}");

         [XFOnUIThread] public void it_is_shown_once_it_is_loaded_after_all()
         {
            _page.FinishLoading();
            (Window.DiagramEditorFailureText, _page.Source, _page.Control.IsEffectivelyVisible).Must().Be(((string?)null, ADiagram.Description, true));
         }
      }

      public class since_it_has_stopped : when_it_does_not_work
      {
         public since_it_has_stopped()
         {
            _ = Window;
            _page.Change(Rename);
            _page.Fail(DiagramEditorFailureKind.Stopped, "BrowserProcessExited");
         }

         [XFOnUIThread] public void that_is_said() => Window.DiagramEditorFailureText.Must().Be(
            $"The diagram editor has stopped\nWhat you have changed in the diagram is in the source to the left. To edit the diagram here again, click OK, and open this window again.\nDetails\nBrowserProcessExited\n{SourceCanBeEdited}");

         [XFOnUIThread] public void that_is_still_said_when_a_message_that_it_has_sent_before_arrives()
         {
            _page.Request("undo");
            Window.DiagramEditorFailureText.Must().NotBeNull();
         }

         [XFOnUIThread] public void what_was_changed_can_still_be_accepted()
         {
            Window.TypeAtTheEnd("x").Click("OK");
            (Document, _editor.IsOpen).Must().Be((Markdown.Replace(ADiagram.Description, $"{Renamed}x", StringComparison.Ordinal), false));
         }
      }

      public class since_it_does_not_respond_as_a_label_is_to_be_accepted : when_it_does_not_work
      {
         public since_it_does_not_respond_as_a_label_is_to_be_accepted()
         {
            var window = Open(Short);
            _page.Responds = false;
            window.TypeAtTheEnd("x").Click("OK");
            window.Window.RenderFramesUntil(() => window.DiagramEditorFailureText is not null);
         }

         [XFOnUIThread] public void that_is_said_and_the_document_is_as_it_was()
         {
            (Window.DiagramEditorFailureText, Document).Must().Be(($"The diagram editor doesn’t respond\nWhat you typed last in the diagram may be missing in the source to the left.\n{SourceCanBeEdited}", Markdown));
         }

         [XFOnUIThread] public void the_source_is_accepted_by_another_click()
         {
            Window.Click("OK");
            (Document, _editor.IsOpen).Must().Be((Markdown.Replace(ADiagram.Description, $"{ADiagram.Description}x", StringComparison.Ordinal), false));
         }
      }

      public class the_Escape_key_in_the_source_closes_the_window : when_it_does_not_work
      {
         [XFOnUIThread] public void at_once_before_it_is_loaded()
         {
            _page.Responds = false;
            Window.Press(PhysicalKey.Escape);
            _editor.IsOpen.Must().BeFalse();
         }

         [XFOnUIThread] public void at_once_when_it_has_stopped()
         {
            _ = Window;
            _page.Fail(DiagramEditorFailureKind.Stopped, "BrowserProcessExited");
            Window.Press(PhysicalKey.Escape);
            _editor.IsOpen.Must().BeFalse();
         }

         [XFOnUIThread] public void when_it_stops_before_it_has_responded()
         {
            _page.HasDialog = true;
            _ = Window;
            _page.Responds = false;
            Window.Press(PhysicalKey.Escape);
            _page.Fail(DiagramEditorFailureKind.Stopped, "BrowserProcessExited");
            _editor.IsOpen.Must().BeFalse();
         }

         [XFOnUIThread] public void when_it_is_loaded_again_before_it_has_responded()
         {
            _ = Window;
            _page.Responds = false;
            Window.Press(PhysicalKey.Escape);
            _page.FinishLoading();
            _editor.IsOpen.Must().BeFalse();
         }

         [XFOnUIThread] public void when_it_does_not_respond_in_time()
         {
            var window = Open(Short);
            _page.Responds = false;
            window.Press(PhysicalKey.Escape);
            _editor.InAWindow.Window.RenderFramesUntil(() => !_editor.IsOpen);
         }

         [XFOnUIThread] public void and_asks_about_a_change_once_for_all_presses_that_it_does_not_respond_to()
         {
            var window = Open(Short);
            _page.Change(Rename);
            _page.Responds = false;
            window.Press(PhysicalKey.Escape, times: 2);
            window.Window.RenderFramesUntil(() => window.DiagramEditorFailureText is not null);
            (window.Says, _editor.IsOpen).Must().Be(("Discard your changes?", true));
         }
      }
   }
}
