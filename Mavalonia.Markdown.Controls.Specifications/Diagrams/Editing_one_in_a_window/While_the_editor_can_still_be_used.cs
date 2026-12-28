using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Styling;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Editing_one_in_a_window;

///<summary>As where the application shows the window as one that is no dialog, such as a plugin for an IDE does.</summary>
public class While_the_editor_can_still_be_used
{
   readonly EditorWithADiagram _editor = new($"‸{ADiagram.Markdown}\n\nafter", ADiagram.Description);
   readonly DiagramWindowAsSeen _window;
   readonly List<Window> _shown = [];

   public While_the_editor_can_still_be_used()
   {
      _editor.InAWindow.Editor.ShowDiagramWindow = window =>
      {
         _shown.Add(window);
         return _editor.InAWindow.Window.ShowOwned(window);
      };
      _window = _editor.ClickEdit();
   }

   void ClickTheLink() => _editor.InAWindow.Window.Click(_editor.Link.Center);

   public class a_click_on_the_link_again : While_the_editor_can_still_be_used
   {
      [XFOnUIThread] public void opens_no_other_window()
      {
         ClickTheLink();
         _shown.Must().HaveCount(1);
      }

      [XFOnUIThread] public void opens_no_other_window_once_all_of_the_document_is_replaced()
      {
         _editor.InAWindow.Editor.Document.Text = $"before\n\n{ADiagram.Markdown}";
         ClickTheLink();
         _shown.Must().HaveCount(1);
      }

      [XFOnUIThread] public void restores_the_window_when_it_is_minimized()
      {
         _shown[0].WindowState = WindowState.Minimized;
         ClickTheLink();
         _shown[0].WindowState.Must().Be(WindowState.Normal);
      }

      [XFOnUIThread] public void opens_another_for_a_diagram_at_the_same_place_in_another_document()
      {
         _editor.InAWindow.Editor.Document = new TextDocument(ADiagram.Markdown);
         ClickTheLink();
         _shown.Must().HaveCount(2);
      }
   }

   [XFOnUIThread] public void closing_it_gives_the_source_view_the_keyboard_when_that_is_shown_by_then()
   {
      _editor.InAWindow.Editor.ShowsSource = true;
      _window.Press(PhysicalKey.Escape);
      _editor.InAWindow.Type("x");
      _editor.InAWindow.Editor.Document.Text.Must().Be($"{ADiagram.InMarkdown($"x{ADiagram.Description}")}\n\nafter");
   }

   ///<summary>As the tab of an IDE is that isn't the one in front.</summary>
   public class once_the_editor_is_in_no_window : While_the_editor_can_still_be_used
   {
      readonly HeadlessWindow _windowOfTheEditor;

      public once_the_editor_is_in_no_window()
      {
         _windowOfTheEditor = _editor.InAWindow.Window;
         _windowOfTheEditor.Theme = ThemeVariant.Dark;
         _windowOfTheEditor.Content = new Panel();
      }

      [XFOnUIThread] public void it_keeps_its_theme() => _window.Window.ActualTheme.Must().Be(ThemeVariant.Dark);

      [XFOnUIThread] public void it_gets_the_theme_that_the_editor_is_in_as_that_is_shown_again()
      {
         _windowOfTheEditor.Theme = ThemeVariant.Light;
         var before = _window.Window.ActualTheme;
         _windowOfTheEditor.Content = _editor.InAWindow.Editor;
         (before, _window.Window.ActualTheme).Must().Be((ThemeVariant.Dark, ThemeVariant.Light));
      }
   }
}
