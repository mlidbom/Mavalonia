using Avalonia;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.Diagrams.Captions;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using static Compze.Must.MustActions;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Editing_one_in_a_window;

public class The_link_to_it
{
   static EditorWithADiagram Editor => new($"‸before\n\n{ADiagram.Markdown}\n\nafter", ADiagram.Description);

   [XFOnUIThread] public void opens_a_window_with_the_source_and_the_diagram()
   {
      var window = Editor.ClickEdit();
      new { window.Window.Title, window.Source, hasTheDiagram = window.SizeOfTheDiagram is { Width: > 100, Height: > 200 }, window.Error, window.Says, buttons = string.Join('|', window.Buttons) }
        .Must().Be(new { Title = (string?)"Edit diagram", Source = ADiagram.Description, hasTheDiagram = true, Error = (string?)null, Says = (string?)null, buttons = "OK|Cancel" });
   }

   [XFOnUIThread] public void leaves_the_caret_where_it_is()
   {
      var editor = Editor;
      editor.ClickEdit();
      editor.InAWindow.Editor.Selection.Caret.Must().Be(0);
   }

   [XFOnUIThread] public void is_no_link_that_the_application_is_told_of()
   {
      var editor = Editor;
      editor.ClickEdit();
      editor.InAWindow.LinkClicks.Must().BeEmpty();
   }

   [XFOnUIThread] public void is_beside_the_links_to_the_pages()
   {
      var editor = Editor;
      var link = editor.Link;
      ShownLink.In(editor.InAWindow, link.Inflate(new Thickness(0, 0, 300, 0))).All(it => it.Bounds.Left > link.Right).Must().BeTrue();
      editor.InAWindow.Editor.Background = Brushes.White;
      editor.InAWindow.Window.RenderFrame().SaveForInspectionAs("The link to edit a diagram");
   }

   [XFOnUIThread] public void is_there_for_code_with_an_error_too() =>
      new EditorWithADiagram($"‸before\n\n{ADiagram.InMarkdown(ADiagram.DescriptionWithAnError)}\n\nafter", "classDiagram").ClickEdit().Source.Must().Be(ADiagram.DescriptionWithAnError);

   [XFOnUIThread] public void has_the_application_show_the_window_where_that_says_how()
   {
      var editor = Editor;
      var shown = new List<string?>();
      editor.InAWindow.Editor.ShowDiagramWindow = window =>
      {
         shown.Add(window.Title);
         return Task.CompletedTask;
      };
      editor.InAWindow.Window.Click(editor.Link.Center);
      (string.Join('|', shown), editor.IsOpen).Must().Be(("Edit diagram", false));
   }

   [XFOnUIThread] public void opens_a_window_that_the_screen_has_room_for_also_when_its_scale_is_large()
   {
      var editor = Editor;
      editor.InAWindow.Window.Scale = 2;
      editor.ClickEdit().Window.Size.Must().Be(new Size(1920, 1280) / 2 * 0.9);
   }

   [XFOnUIThread] public void opens_the_window_again_after_the_application_has_failed_to_show_it()
   {
      var editor = Editor;
      editor.InAWindow.Editor.ShowDiagramWindow = _ => throw new NotSupportedException();
      Invoking(() => editor.InAWindow.Window.Click(editor.Link.Center)).Must().Throw<NotSupportedException>();
      editor.InAWindow.Editor.ShowDiagramWindow = null;
      editor.ClickEdit().Source.Must().Be(ADiagram.Description);
   }
}
