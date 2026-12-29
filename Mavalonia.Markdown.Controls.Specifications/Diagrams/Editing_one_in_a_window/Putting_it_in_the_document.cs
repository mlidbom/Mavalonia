using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Editing_one_in_a_window;

public class Putting_it_in_the_document
{
   const string First = "graph TD\nab";
   const string Second = "graph TD\ncd";
   static readonly string Diagram = ADiagram.InMarkdown(First);

   ///<summary>The document after the diagram of <paramref name="code"/> in it is edited into <paramref name="source"/>.</summary>
   static string After(string document, string code, string source)
   {
      var editor = new EditorWithADiagram($"‸{document}", code);
      editor.ClickEdit().Write(source).Click("OK");
      return editor.InAWindow.Editor.Document.Text;
   }

   [XFOnUIThread] public void in_an_item_of_a_list_indents_each_line() => After("- a\n\n  ```mermaid\n  graph TD\n  ab\n  ```\n- b", "graph TD\n  ab", "graph TD\nab --> cd\n\ncd --> ef").Must().Be("- a\n\n  ```mermaid\n  graph TD\n  ab --> cd\n\n  cd --> ef\n  ```\n- b");
   [XFOnUIThread] public void in_a_quote_writes_its_mark_before_each_line() => After("> ```mermaid\n> graph TD\n> ab\n> ```", "graph TD\n> ab", "graph TD\nab\ncd").Must().Be("> ```mermaid\n> graph TD\n> ab\n> cd\n> ```");
   [XFOnUIThread] public void whose_lines_end_as_those_of_Windows_ends_its_lines_so() => After("a\r\n\r\n```mermaid\r\ngraph TD\r\nab\r\n```\r\n", "graph TD\r\nab", "graph TD\nab\ncd").Must().Be("a\r\n\r\n```mermaid\r\ngraph TD\r\nab\r\ncd\r\n```\r\n");
   [XFOnUIThread] public void with_a_line_that_is_a_fence_has_longer_fences_around_it() => After(Diagram, First, "graph TD\n%% a\n```\nab").Must().Be("````mermaid\ngraph TD\n%% a\n```\nab\n````");
   [XFOnUIThread] public void with_a_line_that_is_a_fence_keeps_what_the_fence_says() => After($"```mermaid title=\"x\"\n{First}\n```", First, "graph TD\n%% a\n```\nab").Must().Be("````mermaid title=\"x\"\ngraph TD\n%% a\n```\nab\n````");
   [XFOnUIThread] public void whose_fences_are_indented_keeps_the_spaces_that_its_lines_start_with() => After("  ```mermaid\n  graph TD\n  ab\n  ```", "graph TD\n  ab", "graph TD\n ab\n\n  cd").Must().Be("  ```mermaid\n  graph TD\n   ab\n\n    cd\n  ```");
   [XFOnUIThread] public void changes_that_one_alone_of_several() => After($"{Diagram}\n\n{ADiagram.InMarkdown(Second)}\n\n{Diagram}", Second, "graph TD\nef").Must().Be($"{Diagram}\n\n{ADiagram.InMarkdown("graph TD\nef")}\n\n{Diagram}");

   [XFOnUIThread] public void of_code_with_an_error_shows_the_diagram_once_it_is_corrected()
   {
      var editor = new EditorWithADiagram($"‸{ADiagram.InMarkdown(ADiagram.DescriptionWithAnError)}", "classDiagram");
      editor.ClickEdit().Write(ADiagram.Description).Click("OK");
      editor.InAWindow.Window.RenderFramesUntilDiagramsAreDrawn();
      editor.Blocks.Must().SequenceEqual([$"diagram \"{ADiagram.Description}\""]);
   }

   [XFOnUIThread] public void with_a_line_that_is_a_fence_leaves_the_caret_after_it()
   {
      var editor = new EditorWithADiagram($"a\n\n{ADiagram.InMarkdown($"{First}‸")}", First);
      editor.ClickEdit().Write("graph TD\n%% a\n```\nab").Click("OK");
      editor.InAWindow.Markdown.Must().Be("a\n\n````mermaid\ngraph TD\n%% a\n```\nab‸\n````");
   }

   public class at_the_start_of_the_document : Putting_it_in_the_document
   {
      readonly EditorWithADiagram _editor = new($"{Diagram}\n\n{ADiagram.InMarkdown(Second)}‸", First);
      readonly DiagramWindowAsSeen _window;

      public at_the_start_of_the_document() => _window = _editor.ClickEdit().Write("graph TD\nef");

      TextDocument Document => _editor.InAWindow.Editor.Document;

      [XFOnUIThread] public void once_all_of_that_is_replaced_still_changes_the_diagram_that_has_the_same_source()
      {
         Document.Text = $"a\n\n{Diagram}";
         _window.Click("OK");
         Document.Text.Must().Be($"a\n\n{ADiagram.InMarkdown("graph TD\nef")}");
      }

      [XFOnUIThread] public void once_it_is_deleted_there_does_not_take_the_one_after_it_for_it()
      {
         Document.Remove(0, $"{Diagram}\n\n".Length);
         _window.Click("OK");
         (Document.Text, _window.Says!.StartsWith("The diagram is no longer in the text", StringComparison.Ordinal)).Must().Be((ADiagram.InMarkdown(Second), true));
      }
   }

   public class that_somebody_else_has_changed_meanwhile : Putting_it_in_the_document
   {
      const string Edited = "graph TD\nef";

      readonly EditorWithADiagram _editor = new($"‸a\n\n{Diagram}\n\nb", First);
      readonly DiagramWindowAsSeen _window;

      public that_somebody_else_has_changed_meanwhile() => _window = _editor.ClickEdit().Write(Edited);

      string Document { get => _editor.InAWindow.Editor.Document.Text; set => _editor.InAWindow.Editor.Document.Text = value; }

      void Insert(string text, string before) => _editor.InAWindow.Editor.Document.Insert(Document.IndexOf(before, StringComparison.Ordinal), text);

      [XFOnUIThread] public void before_the_diagram_still_changes_that()
      {
         Insert($"{ADiagram.InMarkdown(Second)}\n\n", before: "```mermaid");
         _window.Click("OK");
         Document.Must().Be($"a\n\n{ADiagram.InMarkdown(Second)}\n\n{ADiagram.InMarkdown(Edited)}\n\nb");
      }

      [XFOnUIThread] public void all_of_still_changes_the_diagram_that_has_the_same_source()
      {
         Document = $"c\n\n{ADiagram.InMarkdown(Second)}\n\n{Diagram}";
         _window.Click("OK");
         Document.Must().Be($"c\n\n{ADiagram.InMarkdown(Second)}\n\n{ADiagram.InMarkdown(Edited)}");
      }

      public class in_the_source_of_the_diagram : that_somebody_else_has_changed_meanwhile
      {
         public in_the_source_of_the_diagram()
         {
            Insert("x", before: "ab");
            _window.Click("OK");
         }

         [XFOnUIThread] public void changes_nothing_before_the_person_has_said_so()
         {
            new { Document, isOpen = _editor.IsOpen, _window.Says, buttons = string.Join('|', _window.Buttons) }.Must().Be(
               new { Document = $"a\n\n{ADiagram.InMarkdown("graph TD\nxab")}\n\nb", isOpen = true, Says = (string?)"The source has been changed in the text since you opened this window. Replace that with yours?", buttons = "Replace|Keep editing|OK|Cancel" });
            _window.Window.RenderFrame().SaveForInspectionAs("Accepting a diagram that somebody else has changed");
         }

         [XFOnUIThread] public void replaces_that_once_the_person_has_said_so()
         {
            _window.Click("Replace");
            (Document, _editor.IsOpen).Must().Be(($"a\n\n{ADiagram.InMarkdown(Edited)}\n\nb", false));
         }
      }

      public class into_a_document_without_the_diagram : that_somebody_else_has_changed_meanwhile
      {
         public into_a_document_without_the_diagram()
         {
            Document = "a\n\nb";
            _window.Click("OK");
         }

         [XFOnUIThread] public void changes_nothing_and_leaves_the_source_to_be_copied()
         {
            new { Document, _window.Source, _window.Says, buttons = string.Join('|', _window.Buttons) }.Must().Be(
               new { Document = "a\n\nb", Source = Edited, Says = (string?)"The diagram is no longer in the text, so your changes can’t be put there. Copy the source if you want to keep it.", buttons = "Keep editing|OK|Cancel" });
            _window.Window.RenderFrame().SaveForInspectionAs("Accepting a diagram that is gone");
         }
      }
   }
}
