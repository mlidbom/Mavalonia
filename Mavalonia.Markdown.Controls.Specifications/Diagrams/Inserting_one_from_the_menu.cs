using Avalonia.Controls;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.Diagrams.Editing_one_in_a_window;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia.TestaloniaBX;
using Testalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams;

public abstract class Inserting_one_from_the_menu
{
   const string Example = "stateDiagram-v2\n    [*] --> Open\n    Open --> Paid : pay\n    Paid --> [*]";
   static readonly string InTheText = ADiagram.InMarkdown(Example);

   const string MoreTypes = "More types";

   ///<summary>Opens the menu, and in that the one of the types of diagrams.</summary>
   static IMenu OpenTypes(EditorInAWindow editor) => editor.Window.OpenMenuWithKeyboard().OpenSubmenu("Insert diagram");

   static IReadOnlyList<string> TypesIn(IMenu menu) => [..menu.Items.Select(it => it.Text)];

   static DiagramWindowAsSeen Insert(EditorInAWindow editor) => Insert(editor, ["State diagram"]);

   ///<param name="editor">The editor.</param>
   ///<param name="choices">What a person chooses in the menu of the types, and then in each that it opens.</param>
   static DiagramWindowAsSeen Insert(EditorInAWindow editor, string[] choices)
   {
      OpenTypes(editor).Choose(choices[0], choices[1..]);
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

      [XFOnUIThread] public void has_the_types_that_the_diagram_editor_has_buttons_for_first() => TypesIn(OpenTypes(_editor)).Must().SequenceEqual(["Class diagram", "Sequence diagram", "State diagram", "ER diagram", "Flowchart", MoreTypes]);

      [XFOnUIThread] public void has_the_others_by_their_names()
      {
         var others = TypesIn(OpenTypes(_editor).OpenSubmenu(MoreTypes));
         others.Must().SequenceEqual([..others.Order(StringComparer.OrdinalIgnoreCase)]);
         others.Must().HaveCount(31);
      }

      [XFOnUIThread] public void tells_the_two_syntaxes_of_C4_apart() => TypesIn(OpenTypes(_editor).OpenSubmenu(MoreTypes)).Where(it => it.StartsWith("C4", StringComparison.Ordinal)).Must().SequenceEqual(["C4 diagram", "C4 diagram, newer syntax"]);
   }

   public class each_type : Inserting_one_from_the_menu
   {
      ///<summary>What a person chooses for each type, in the menu of the types and then in the one of the others.</summary>
      static IReadOnlyList<string[]> AllIn(IMenu types) => [..TypesIn(types).Where(it => it != MoreTypes).Select(it => new[] { it }), ..TypesIn(types.OpenSubmenu(MoreTypes)).Select(it => new[] { MoreTypes, it })];

      ///<summary>A picture is all that there is in a window that exists only in memory. It's drawn as the text draws it.</summary>
      [XFOnUIThread] public void starts_with_an_example_of_it_that_can_be_drawn()
      {
         var editor = new EditorInAWindow("‸");
         var types = AllIn(OpenTypes(editor));
         editor.Press(PhysicalKey.Escape, times: 3); // Once for each menu: that of the other types, that of the types, and that of the editor.
         IDesktop.Current.IsMenuOpen.Must().BeFalse();

         var failed = new List<string>();
         foreach(var choices in types)
         {
            var type = choices[^1];
            var window = Insert(editor, choices);
            window.Window.RenderFramesUntil(() => window.SizeOfTheDiagram is not null || window.Error is not null);
            if(window.Error is {} error) failed.Add($"{type}: {error}");
            window.Window.RenderFrame().SaveForInspectionAs($"Inserting a diagram, {type}");
            window.Click("Cancel");
         }

         (types.Count, string.Join('\n', failed)).Must().Be((36, ""));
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
      [XFOnUIThread] public void with_something_selected_that_ends_in_a_table_puts_it_after_that() => After("⟦one\n\n| a⟧ | b |\n| --- | --- |\n| c | d |").Must().Be($"one\n\n| a | b |\n| --- | --- |\n| c | d |\n\n{WithTheCaretBesideIt}");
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
         var window = Insert(editor);
         window.Window.RenderFramesUntil(() => window.SizeOfTheDiagram is not null); // Until it's drawn, what is typed goes in its code.
         window.Click("OK");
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

      IReadOnlyList<DiagramDraft> Drafts => _editor.Editor.DiagramDrafts;

      static DiagramDraft NewOne(string source, Guid id) => new(id, Position: 3, OriginalSource: null, source);

      DiagramWindowAsSeen Opened => new(_editor.Window.OwnedWindows.Single());

      bool GoOnWith(DiagramDraft draft)
      {
         var isOpened = _editor.Editor.EditDiagram(draft);
         HeadlessWindow.DoWhatIsPending();
         return isOpened;
      }

      [XFOnUIThread] public void is_none_before_the_person_has_changed_the_example()
      {
         Insert(_editor);
         Drafts.Must().HaveCount(0);
      }

      [XFOnUIThread] public void says_where_it_is_to_be_put_and_that_it_is_new()
      {
         Insert(_editor).TypeAtTheEnd("x");
         Drafts.Must().SequenceEqual([NewOne($"{Example}x", Drafts.Single().Id)]);
      }

      [XFOnUIThread] public void can_be_gone_on_with_later()
      {
         var stored = NewOne($"{Example}x", Guid.NewGuid());
         var opened = (GoOnWith(stored), Opened.Window.Title, Opened.Source, Drafts.Single());
         Opened.Click("OK");
         (opened, _editor.Editor.Document.Text, Drafts.Count).Must().Be(((true, "New diagram", $"{Example}x", stored), $"one\n\n{ADiagram.InMarkdown($"{Example}x")}\n\ntwo", 0));
      }

      ///<summary>As when an IDE destroys the window that it's in front of, while the tab of the editor stays.</summary>
      public class of_a_window_that_somebody_else_has_closed : the_draft_of_it
      {
         readonly DiagramDraft _stored;

         public of_a_window_that_somebody_else_has_closed()
         {
            InsertAndHaveSomebodyElseCloseTheWindow();
            _stored = Drafts.Single();
         }

         void InsertAndHaveSomebodyElseCloseTheWindow()
         {
            HeadlessWindow? other = null;
            _editor.Editor.ShowDiagramWindow = window => (other = new HeadlessWindow(new Panel())).ShowOwned(window);
            OpenTypes(_editor).Choose("State diagram");
            new DiagramWindowAsSeen(other!.OwnedWindows.Single()).TypeAtTheEnd("x");
            other.Close();
            _editor.Editor.FocusTheView(); // As the person does who goes on there. Avalonia leaves the focus with nothing once a window without a control that had it is closed.
            _editor.Editor.ShowDiagramWindow = null;
         }

         [XFOnUIThread] public void is_still_the_only_one_while_the_person_goes_on_with_it()
         {
            GoOnWith(_stored);
            Drafts.Must().SequenceEqual([_stored]);
         }

         [XFOnUIThread] public void is_gone_once_they_go_on_with_it_and_accept_it()
         {
            GoOnWith(_stored);
            Opened.Click("OK");
            Drafts.Must().HaveCount(0);
         }

         [XFOnUIThread] public void is_gone_once_they_go_on_with_it_and_discard_it()
         {
            GoOnWith(_stored);
            Opened.Click("Cancel").Click("Discard");
            Drafts.Must().HaveCount(0);
         }

         [XFOnUIThread] public void is_gone_also_when_the_application_has_stored_an_older_one_of_an_older_text()
         {
            _editor.Editor.Document.Insert(0, "zero\n\n");
            GoOnWith(_stored with { Source = Example[..^1] });
            var source = Opened.Source;
            Opened.Click("OK");
            (source, _editor.Editor.Document.Text, Drafts.Count).Must().Be((Example[..^1], $"zero\n\none\n\n{ADiagram.InMarkdown(Example[..^1])}\n\ntwo", 0));
         }

         [XFOnUIThread] public void is_told_from_another_that_is_alike()
         {
            InsertAndHaveSomebodyElseCloseTheWindow();
            var other = Drafts.Single(it => it.Id != _stored.Id);
            GoOnWith(_stored);
            Opened.Click("OK");
            Drafts.Select(it => it.Id).Must().SequenceEqual([other.Id]);
         }
      }

      ///<summary>As where the application shows the window as one that is no dialog, such as a plugin for an IDE does.</summary>
      public class while_its_window_is_open_and_the_editor_can_be_used : the_draft_of_it
      {
         [XFOnUIThread] public void brings_that_window_to_the_front_as_it_is_rather_than_opening_another()
         {
            var shown = new List<Window>();
            _editor.Editor.ShowDiagramWindow = window =>
            {
               shown.Add(window);
               return _editor.Window.ShowOwned(window);
            };
            var opened = Insert(_editor).TypeAtTheEnd("x");
            var stored = Drafts.Single();
            opened.Type("y");
            shown[0].WindowState = WindowState.Minimized;

            (GoOnWith(stored), shown.Count, shown[0].WindowState, opened.Source).Must().Be((true, 1, WindowState.Normal, $"{Example}xy"));
         }
      }
   }
}
