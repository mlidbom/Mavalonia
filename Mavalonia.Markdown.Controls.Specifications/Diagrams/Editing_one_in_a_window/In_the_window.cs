using Avalonia.Input;
using Avalonia.Styling;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Editing_one_in_a_window;

public class In_the_window
{
   static readonly string Markdown = $"before\n\n{ADiagram.Markdown}\n\nafter";

   readonly EditorWithADiagram _editor = new($"‸{Markdown}", ADiagram.Description);
   readonly DiagramWindowAsSeen _window;

   public In_the_window() => _window = _editor.ClickEdit();

   string Document => _editor.InAWindow.Editor.Document.Text;

   public class while_a_person_types : In_the_window
   {
      [XFOnUIThread] public void the_diagram_follows()
      {
         var before = _window.SizeOfTheDiagram!.Value;
         _window.TypeAtTheEnd("\nOrderLine --> Product");
         _window.Window.RenderFramesUntil(() => _window.SizeOfTheDiagram!.Value.Height > before.Height + 50);
         _window.Error.Must().BeNull();
         _window.Window.RenderFrame().SaveForInspectionAs("Editing a diagram in a window");
      }

      [XFOnUIThread] public void the_document_stays_as_it_is()
      {
         _window.TypeAtTheEnd("\nOrderLine --> Product");
         Document.Must().Be(Markdown);
      }

      [XFOnUIThread] public void what_is_no_diagram_leaves_the_one_before_faded_with_the_error()
      {
         var (size, frame) = (_window.SizeOfTheDiagram, _window.Window.RenderFrame());
         _window.TypeAtTheEnd(" *--");
         _window.Window.RenderFramesUntil(() => _window.Error is not null);
         (_window.SizeOfTheDiagram, _window.Error!.StartsWith("Line 5", StringComparison.Ordinal)).Must().Be((size, true));
         _window.Window.RenderFrame().PixelsThatDifferFrom(frame, _window.LowerHalfOfTheDiagram).Sum().Must().BeGreaterThan(1000);
         _window.Window.RenderFrame().SaveForInspectionAs("Editing a diagram in a window, with an error");
      }

      [XFOnUIThread] public void the_error_goes_once_it_is_corrected()
      {
         var frame = _window.Window.RenderFrame();
         _window.TypeAtTheEnd(" *--");
         _window.Window.RenderFramesUntil(() => _window.Error is not null);
         _window.Press(PhysicalKey.Backspace, times: 4);
         _window.Window.RenderFramesUntil(() => _window.Error is null);
         _window.Window.RenderFrame().PixelsThatDifferFrom(frame, _window.LowerHalfOfTheDiagram).Sum().Must().Be(0);
      }

      [XFOnUIThread] public void with_nothing_left_it_says_that_there_is_no_source() => _window.Write("").Error.Must().Be("There is no source.");
   }

   public class accepting_what_is_changed : In_the_window
   {
      const string Added = "\n    OrderLine --> Product";
      static readonly string Changed = Markdown.Replace("OrderLine", "OrderLine" + Added, StringComparison.Ordinal);

      public accepting_what_is_changed() => _window.TypeAtTheEnd("\nOrderLine --> Product"); // The new line starts as far in as the one before it.

      [XFOnUIThread] public void with_OK_puts_it_in_the_document()
      {
         _window.Click("OK");
         (Document, _editor.IsOpen).Must().Be((Changed, false));
      }

      [XFOnUIThread] public void with_Ctrl_and_Enter_puts_it_in_the_document_too()
      {
         _window.Press(PhysicalKey.Enter, RawInputModifiers.Control);
         (Document, _editor.IsOpen).Must().Be((Changed, false));
      }

      [XFOnUIThread] public void shows_the_new_diagram_in_place_of_its_code_at_once()
      {
         _window.Window.RenderFramesUntilDiagramsAreDrawn(); // As the window shows it, it needn't be drawn again for the document.
         _window.Click("OK");
         _editor.Blocks[1].Must().Be($"diagram \"{ADiagram.Description}{Added}\"");
      }

      [XFOnUIThread] public void leaves_the_caret_where_it_was_with_the_keyboard()
      {
         _window.Click("OK");
         _editor.InAWindow.Type("x");
         Document.Must().Be("x" + Changed);
      }

      [XFOnUIThread] public void is_undone_as_one_step()
      {
         _window.Click("OK");
         _editor.InAWindow.Press(PhysicalKey.Z, RawInputModifiers.Control);
         (Document, _editor.Blocks[1]).Must().Be((Markdown, $"diagram \"{ADiagram.Description}\""));
      }
   }

   public class leaving_it : In_the_window
   {
      [XFOnUIThread] public void with_OK_without_any_change_changes_nothing()
      {
         _window.Click("OK");
         (Document, _editor.IsOpen, _editor.InAWindow.Editor.Document.UndoStack.CanUndo).Must().Be((Markdown, false, false));
      }

      [XFOnUIThread] public void with_Cancel_without_any_change_closes_it() => (_window.Click("Cancel"), _editor.IsOpen).Must().Satisfy(it => !it.IsOpen);
      [XFOnUIThread] public void with_Escape_without_any_change_closes_it() => (_window.Press(PhysicalKey.Escape), _editor.IsOpen).Must().Satisfy(it => !it.IsOpen);
      [XFOnUIThread] public void with_Escape_while_it_is_searched_in_closes_only_the_search() => (_window.Press(PhysicalKey.F, RawInputModifiers.Control).Press(PhysicalKey.Escape), _editor.IsOpen).Must().Satisfy(it => it.IsOpen);
      [XFOnUIThread] public void after_what_was_typed_is_deleted_again_closes_it() => (_window.TypeAtTheEnd("x").Press(PhysicalKey.Backspace).Press(PhysicalKey.Escape), _editor.IsOpen).Must().Satisfy(it => !it.IsOpen);

      public class once_something_is_changed : leaving_it
      {
         public once_something_is_changed() => _window.TypeAtTheEnd("x");

         void MustBeAskedAbout()
         {
            new { _window.Says, buttons = string.Join('|', _window.Buttons), isOpen = _editor.IsOpen }.Must().Be(new { Says = (string?)"Discard your changes?", buttons = "Discard|Keep editing|OK|Cancel", isOpen = true });
            _window.Window.RenderFrame().SaveForInspectionAs("Leaving a diagram that was changed in a window");
         }

         [XFOnUIThread] public void with_Cancel_is_asked_about()
         {
            _window.Click("Cancel");
            MustBeAskedAbout();
         }

         [XFOnUIThread] public void with_Escape_is_asked_about()
         {
            _window.Press(PhysicalKey.Escape);
            MustBeAskedAbout();
         }

         [XFOnUIThread] public void with_the_button_in_its_corner_is_asked_about()
         {
            _window.Window.Close();
            MustBeAskedAbout();
         }

         [XFOnUIThread] public void and_discarding_that_leaves_the_document_as_it_was()
         {
            _window.Click("Cancel").Click("Discard");
            (Document, _editor.IsOpen).Must().Be((Markdown, false));
         }

         [XFOnUIThread] public void with_Escape_and_Enter_discards_it()
         {
            _window.Press(PhysicalKey.Escape).Press(PhysicalKey.Enter);
            (Document, _editor.IsOpen).Must().Be((Markdown, false));
         }

         [XFOnUIThread] public void with_Escape_while_it_is_searched_in_and_asked_about_goes_on()
         {
            _window.Press(PhysicalKey.F, RawInputModifiers.Control).Click("Cancel").Press(PhysicalKey.Escape);
            (_window.Says, _editor.IsOpen).Must().Be(((string?)null, true));
         }

         [XFOnUIThread] public void and_going_on_leaves_what_was_typed_and_the_keyboard_there()
         {
            _window.Click("Cancel").Click("Keep editing").Type("y");
            (_window.Source, _window.Says).Must().Be(($"{ADiagram.Description}xy", (string?)null));
         }

         [XFOnUIThread] public void with_Escape_twice_goes_on()
         {
            _window.Press(PhysicalKey.Escape, times: 2).Type("y");
            (_window.Source, _window.Says).Must().Be(($"{ADiagram.Description}xy", (string?)null));
         }
      }
   }

   public class looking_at_it : In_the_window
   {
      [XFOnUIThread] public void it_has_the_theme_of_the_editor_also_when_that_changes()
      {
         var before = _window.Window.ActualTheme;
         _editor.InAWindow.Window.Theme = ThemeVariant.Dark;
         (before, _window.Window.ActualTheme).Must().Be((ThemeVariant.Light, ThemeVariant.Dark));
         _window.Window.RenderFrame().SaveForInspectionAs("Editing a diagram in a window in the dark theme");
      }
   }
}
