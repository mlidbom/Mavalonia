using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.Diagrams.Editing_one_in_a_window;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams;

public abstract class Inserting_one_from_the_menu
{
   const string Example = "stateDiagram-v2\n    [*] --> Open\n    Open --> Paid : pay\n    Paid --> [*]";
   static readonly string InTheText = ADiagram.InMarkdown(Example);

   static readonly string[] Types = ["Insert diagram"];
   static readonly string[] OtherTypes = ["Insert diagram", "More types"];

   static MenuOfAControl OpenMenuOf(EditorInAWindow editor)
   {
      editor.Press(PhysicalKey.ContextMenu);
      return new MenuOfAControl(editor.Editor);
   }

   static DiagramWindowAsSeen Insert(EditorInAWindow editor, string type = "State diagram")
   {
      OpenMenuOf(editor).ChooseIn(Types, type);
      return new DiagramWindowAsSeen(editor.Window.OwnedWindows.Single());
   }

   ///<summary>What is in the editor once a state diagram is inserted and accepted as it is.</summary>
   static string After(string markdown, bool inTheSource = false)
   {
      var editor = new EditorInAWindow(markdown) { Editor = { ShowsSource = inTheSource } };
      editor.Editor.FocusTheView();
      Insert(editor).Click("OK");
      return editor.Markdown;
   }

   public class the_menu : Inserting_one_from_the_menu
   {
      readonly EditorInAWindow _editor = new("one‸");

      [XFOnUIThread] public void has_the_types_that_the_diagram_editor_has_buttons_for_first() => OpenMenuOf(_editor).ShownIn(Types).Must().SequenceEqual(["Class diagram", "Sequence diagram", "State diagram", "ER diagram", "Flowchart", "More types"]);

      [XFOnUIThread] public void has_the_others_by_their_names()
      {
         var others = OpenMenuOf(_editor).ShownIn(OtherTypes);
         others.Must().SequenceEqual([..others.Order(StringComparer.OrdinalIgnoreCase)]);
         others.Must().HaveCount(19);
      }
   }

   public class each_type : Inserting_one_from_the_menu
   {
      static IEnumerable<(string[] Path, string Type)> All(MenuOfAControl menu) => [..menu.ShownIn(Types).SkipLast(1).Select(it => (Types, it)), ..menu.ShownIn(OtherTypes).Select(it => (OtherTypes, it))];

      ///<summary>A picture is all that there is in a window that exists only in memory. It's drawn as the text draws it.</summary>
      [XFOnUIThread] public void starts_with_an_example_of_it_that_can_be_drawn()
      {
         var editor = new EditorInAWindow("‸");
         var types = All(OpenMenuOf(editor)).ToList();
         new MenuOfAControl(editor.Editor).Close();

         var failed = new List<string>();
         foreach(var (path, type) in types)
         {
            OpenMenuOf(editor).ChooseIn(path, type);
            var window = new DiagramWindowAsSeen(editor.Window.OwnedWindows.Single());
            window.Window.RenderFramesUntil(() => window.SizeOfTheDiagram is not null || window.Error is not null);
            if(window.Error is {} error) failed.Add($"{type}: {error}");
            window.Window.RenderFrame().SaveForInspectionAs($"Inserting a diagram, {type}");
            window.Click("Cancel");
         }

         (types.Count, string.Join('\n', failed)).Must().Be((24, ""));
      }
   }

   public class the_window : Inserting_one_from_the_menu
   {
      readonly EditorInAWindow _editor = new("one‸\n\ntwo");
      readonly DiagramWindowAsSeen _window;

      public the_window() => _window = Insert(_editor);

      string Document => _editor.Editor.Document.Text;
      bool IsOpen => _editor.Window.OwnedWindows.Any();

      [XFOnUIThread] public void has_the_example_while_the_text_is_as_it_was() => (_window.Window.Title, _window.Source, Document).Must().Be(("New diagram", Example, "one\n\ntwo"));

      [XFOnUIThread] public void leaves_the_text_as_it_was_when_it_is_cancelled()
      {
         _window.Click("Cancel");
         (Document, IsOpen).Must().Be(("one\n\ntwo", false));
      }

      [XFOnUIThread] public void asks_before_changes_are_discarded() => _window.TypeAtTheEnd("x").Click("Cancel").Says.Must().Be("Discard your changes?");

      [XFOnUIThread] public void puts_what_it_is_changed_into_in_the_text()
      {
         _window.TypeAtTheEnd("x").Click("OK");
         (Document, IsOpen).Must().Be(($"one\n\n{ADiagram.InMarkdown($"{Example}x")}\n\ntwo", false));
      }

      [XFOnUIThread] public void puts_it_where_the_caret_was_also_when_the_text_is_changed_meanwhile()
      {
         _editor.Editor.Document.Insert(0, "zero\n\n");
         _window.Click("OK");
         Document.Must().Be($"zero\n\none\n\n{InTheText}\n\ntwo");
      }

      [XFOnUIThread] public void still_puts_it_there_once_all_of_the_text_is_replaced()
      {
         _editor.Editor.Document.Text = "three";
         _window.Click("OK");
         Document.Must().Contain(InTheText);
      }

      [XFOnUIThread] public void says_so_when_another_text_is_edited_by_then()
      {
         _editor.Editor.Document = new("three");
         _window.Click("OK");
         (Document, _window.Says).Must().Be(("three", "The text that the diagram is for is gone, so it can’t be put there. Copy the source if you want to keep it."));
      }
   }

   public class accepting_it : Inserting_one_from_the_menu
   {
      static readonly string WithTheCaretBesideIt = $"{InTheText}‸";

      [XFOnUIThread] public void in_an_empty_text_puts_it_there_with_the_caret_beside_it() => After("‸").Must().Be(WithTheCaretBesideIt);
      [XFOnUIThread] public void after_a_paragraph_puts_it_after_that() => After("one‸").Must().Be($"one\n\n{WithTheCaretBesideIt}");
      [XFOnUIThread] public void inside_a_paragraph_splits_that() => After("one‸ two").Must().Be($"one\n\n{WithTheCaretBesideIt}\n\ntwo");
      [XFOnUIThread] public void with_something_selected_puts_it_after_that() => After("⟦one⟧ two").Must().Be($"one\n\n{WithTheCaretBesideIt}\n\ntwo");
      [XFOnUIThread] public void in_a_list_item_puts_it_in_that() => After("- one‸\n- two").Must().Be($"- one\n\n  {WithTheCaretBesideIt.Replace("\n", "\n  ", StringComparison.Ordinal)}\n\n- two");
      [XFOnUIThread] public void in_code_puts_it_after_that() => After("```cs\none‸\n```\n\ntwo").Must().Be($"```cs\none\n```\n\n{WithTheCaretBesideIt}\n\ntwo");
      [XFOnUIThread] public void in_a_table_puts_it_after_that() => After("| a‸ | b |\n| --- | --- |\n| c | d |").Must().Be($"| a | b |\n| --- | --- |\n| c | d |\n\n{WithTheCaretBesideIt}");
      [XFOnUIThread] public void beside_a_diagram_puts_it_after_that() => After($"{ADiagram.InMarkdown($"{ADiagram.Description}‸")}\n\ntwo").Must().Be($"{ADiagram.Markdown}\n\n{WithTheCaretBesideIt}\n\ntwo");
      [XFOnUIThread] public void in_the_source_view_does_the_same() => After("one‸ two", inTheSource: true).Must().Be($"one\n\n{WithTheCaretBesideIt}\n\ntwo");

      [XFOnUIThread] public void shows_the_diagram_at_once()
      {
         var editor = new EditorInAWindow("one‸");
         Insert(editor).Click("OK");
         editor.Window.RenderFramesUntil(() => editor.Blocks.Contains($"diagram \"{Example}\""));
      }

      [XFOnUIThread] public void has_what_is_typed_next_in_a_paragraph_after_it()
      {
         var editor = new EditorInAWindow("one‸ two");
         Insert(editor).Click("OK");
         editor.Type("x");
         editor.Editor.Document.Text.Must().Be($"one\n\n{InTheText}\n\nx\n\ntwo");
      }

      [XFOnUIThread] public void is_undone_as_one_step()
      {
         var editor = new EditorInAWindow("one‸ two");
         Insert(editor).Click("OK");
         editor.Press(PhysicalKey.Z, RawInputModifiers.Control);
         editor.Editor.Document.Text.Must().Be("one two");
      }
   }

   public class the_draft_of_it : Inserting_one_from_the_menu
   {
      readonly EditorInAWindow _editor = new("one‸\n\ntwo");

      string Drafts => string.Join('\n', _editor.Editor.DiagramDrafts);

      [XFOnUIThread] public void is_none_before_the_person_has_changed_the_example()
      {
         Insert(_editor);
         Drafts.Must().Be("");
      }

      [XFOnUIThread] public void says_where_it_is_to_be_put_and_that_it_is_new()
      {
         Insert(_editor).TypeAtTheEnd("x");
         Drafts.Must().Be(new DiagramDraft(3, null, $"{Example}x").ToString());
      }

      [XFOnUIThread] public void can_be_gone_on_with_later()
      {
         var isOpened = _editor.Editor.EditDiagram(new DiagramDraft(3, null, $"{Example}x"));
         HeadlessWindow.DoWhatIsPending();
         var window = new DiagramWindowAsSeen(_editor.Window.OwnedWindows.Single());
         var opened = (isOpened, window.Window.Title, window.Source, Drafts);
         window.Click("OK");
         (opened, _editor.Editor.Document.Text, Drafts).Must().Be(((true, "New diagram", $"{Example}x", new DiagramDraft(3, null, $"{Example}x").ToString()), $"one\n\n{ADiagram.InMarkdown($"{Example}x")}\n\ntwo", ""));
      }
   }
}
