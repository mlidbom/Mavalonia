using Avalonia.Input;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Specifications;

namespace Mavalonia.Markdown.Controls.Specifications.Links_in_the_editor;

///<summary>
/// <see cref="MarkdownEditor.Links"/> move with the edits, and one whose text is changed goes away until the application finds links anew: its target was found for the text that it was,<br/>
/// so a click on it could open the wrong file. Agreed with Magnus, 2026-12-21, on the topic "Mavalonia: what happens to an application's link when you edit its text".
///</summary>
public class A_link_over_text_that_is_edited
{
   readonly EditorInAWindow _editor;

   public A_link_over_text_that_is_edited() : this("one t‸wo three") {}
   A_link_over_text_that_is_edited(string markdown) => _editor = new EditorInAWindow(markdown).Link("two");

   [XFOnUIThread] public void stays_as_text_is_typed_before_it() => Typed("x", at: "‸one two three").Linked.Must().SequenceEqual(["two"]);
   [XFOnUIThread] public void stays_as_text_is_typed_after_it() => Typed("x", at: "one two three‸").Linked.Must().SequenceEqual(["two"]);
   [XFOnUIThread] public void stays_without_text_typed_at_its_start() => Typed("x", at: "one ‸two three").Linked.Must().SequenceEqual(["two"]);
   [XFOnUIThread] public void stays_without_text_typed_at_its_end() => Typed("x", at: "one two‸ three").Linked.Must().SequenceEqual(["two"]);
   [XFOnUIThread] public void stays_as_the_text_that_touches_it_is_deleted() => Selecting("⟦one ⟧two three").Press(PhysicalKey.Delete).Linked.Must().SequenceEqual(["two"]);
   [XFOnUIThread] public void stays_as_a_paragraph_is_ended_before_it() => Selecting("one ‸two three").Press(PhysicalKey.Enter).Linked.Must().SequenceEqual(["two"]);
   [XFOnUIThread] public void stays_as_text_beside_it_is_made_bold() => Selecting("⟦one⟧ two three").Press(PhysicalKey.B, RawInputModifiers.Control).Linked.Must().SequenceEqual(["two"]);

   [XFOnUIThread] public void stays_as_its_paragraph_is_made_an_item_of_a_bulleted_list() => Toggling(it => it.ToggleList(ListKind.Bulleted), "one two‸ three").Linked.Must().SequenceEqual(["two"]);
   [XFOnUIThread] public void stays_as_its_paragraph_is_made_an_item_of_a_numbered_list() => Toggling(it => it.ToggleList(ListKind.Numbered), "one two‸ three").Linked.Must().SequenceEqual(["two"]);
   [XFOnUIThread] public void stays_as_its_paragraph_is_made_a_task() => Toggling(it => it.ToggleTaskList(), "one two‸ three").Linked.Must().SequenceEqual(["two"]);
   [XFOnUIThread] public void stays_as_its_paragraph_is_taken_out_of_a_list() => Toggling(it => it.ToggleList(ListKind.Bulleted), "- one\n- two‸ three").Linked.Must().SequenceEqual(["two"]);
   [XFOnUIThread] public void stays_on_a_later_line_of_a_paragraph_that_is_made_an_item_of_a_list() => Toggling(it => it.ToggleList(ListKind.Bulleted), "one‸\ntwo\nthree").Linked.Must().SequenceEqual(["two"]);
   [XFOnUIThread] public void stays_as_making_a_list_of_its_paragraph_is_undone_and_redone() => Toggling(it => it.ToggleList(ListKind.Bulleted), "one‸\ntwo").Press(PhysicalKey.Z, RawInputModifiers.Control).Press(PhysicalKey.Y, RawInputModifiers.Control).Linked.Must().SequenceEqual(["two"]);
   [XFOnUIThread] public void stays_as_its_item_is_indented() => new A_link_over_text_that_is_edited("- one\n- two‸")._editor.Press(PhysicalKey.Tab).Linked.Must().SequenceEqual(["two"]);

   [XFOnUIThread] public void goes_away_as_text_is_typed_inside_it() => Typed("x", at: "one t‸wo three").Linked.Must().BeEmpty();
   [XFOnUIThread] public void goes_away_as_some_of_it_is_deleted() => _editor.Press(PhysicalKey.Backspace).Linked.Must().BeEmpty();
   [XFOnUIThread] public void goes_away_as_its_last_char_is_deleted() => Selecting("one two‸ three").Press(PhysicalKey.Backspace).Linked.Must().BeEmpty();
   [XFOnUIThread] public void goes_away_as_all_of_it_is_deleted() => Selecting("one ⟦two⟧ three").Press(PhysicalKey.Delete).Linked.Must().BeEmpty();
   [XFOnUIThread] public void goes_away_as_more_than_it_is_typed_over() => Selecting("one⟦ two ⟧three").Type("x").Linked.Must().BeEmpty();
   ///<summary>Making text bold, in either view, writes it anew inside its markup: what was there is removed, and the link with it.</summary>
   [XFOnUIThread] public void goes_away_as_it_is_made_bold() => Selecting("one ⟦two⟧ three").Press(PhysicalKey.B, RawInputModifiers.Control).Linked.Must().BeEmpty();

   [XFOnUIThread] public void stays_in_bold_text_that_is_typed_in() => new A_link_over_text_that_is_edited("**one two‸ three**").Typed("x", at: "**one two thr‸ee**").Linked.Must().SequenceEqual(["two"]);
   [XFOnUIThread] public void stays_in_an_item_of_a_list_that_is_typed_in() => new A_link_over_text_that_is_edited("- one two‸ three").Typed("x", at: "- o‸ne two three").Linked.Must().SequenceEqual(["two"]);
   [XFOnUIThread] public void stays_in_a_cell_of_a_table_that_is_typed_in() => new A_link_over_text_that_is_edited("| a | one two‸ |\n|---|---|").Typed("x", at: "| a | o‸ne two |\n|---|---|").Linked.Must().SequenceEqual(["two"]);
   [XFOnUIThread] public void stays_in_code_that_is_typed_in() => new A_link_over_text_that_is_edited("```\none two‸\n```").Typed("x", at: "```\no‸ne two\n```").Linked.Must().SequenceEqual(["two"]);

   [XFOnUIThread] public void stays_as_text_is_typed_before_it_in_the_source_view() => InTheSourceView().Typed("x", at: "‸one two three").Linked.Must().SequenceEqual(["two"]);
   [XFOnUIThread] public void stays_as_its_paragraph_is_made_a_task_in_the_source_view() =>
      Toggling(it =>
      {
         it.ShowsSource = true;
         it.ToggleTaskList();
      }, "one two‸ three").Linked.Must().SequenceEqual(["two"]);
   [XFOnUIThread] public void goes_away_as_text_is_typed_inside_it_in_the_source_view() => InTheSourceView().Typed("x", at: "one t‸wo three").Linked.Must().BeEmpty();

   [XFOnUIThread] public void goes_away_as_text_is_typed_inside_it_in_another_editor_of_the_document()
   {
      var other = new EditorInAWindow(_editor.Editor.Document) { Editor = { Selection = new(5, 5) } };
      other.Type("x");
      _editor.Linked.Must().BeEmpty();
   }

   [XFOnUIThread] public void leaves_the_others_where_they_are_as_it_goes_away()
   {
      _editor.Link("one", "two", "three");
      Typed("x", at: "one t‸wo three").Linked.Must().SequenceEqual(["one", "three"]);
   }

   [XFOnUIThread] public void goes_away_as_the_editor_edits_another_document()
   {
      _editor.Editor.Document = new TextDocument("one two three");
      _editor.Linked.Must().BeEmpty();
   }

   [XFOnUIThread] public void is_clicked_where_it_is_after_text_is_typed_before_it() => Typed("some more ", at: "‸one two three").Click("two").ClickedLinks.Must().SequenceEqual(["to: two"]);

   [XFOnUIThread] public void is_drawn_where_it_is_after_text_is_typed_before_it() => DrawnAsOneSetAnewAfterTyping("xx", at: "‸one two three", "two").Must().BeTrue();
   [XFOnUIThread] public void is_drawn_where_it_is_after_text_is_typed_before_it_in_the_source_view() => InTheSourceView().DrawnAsOneSetAnewAfterTyping("xx", at: "‸one two three", "two").Must().BeTrue();
   [XFOnUIThread] public void is_drawn_no_more_after_text_is_typed_inside_it() => DrawnAsOneSetAnewAfterTyping("xx", at: "one t‸wo three").Must().BeTrue();
   [XFOnUIThread] public void is_drawn_no_more_after_text_is_typed_inside_it_in_the_source_view() => InTheSourceView().DrawnAsOneSetAnewAfterTyping("xx", at: "one t‸wo three").Must().BeTrue();

   ///<summary>The document can be told where offsets go in text that is another then. The target was found for the text that it was all the same.</summary>
   [XFOnUIThread] public void goes_away_as_each_of_its_chars_is_replaced_by_another()
   {
      _editor.Editor.Document.Replace(4, 3, "six", OffsetChangeMappingType.CharacterReplace);
      _editor.Linked.Must().BeEmpty();
   }

   ///<summary>Its text on the other line isn't touched by the edit, but it's no longer a link either.</summary>
   [XFOnUIThread] public void across_two_lines_is_drawn_on_neither_after_text_is_typed_on_one_in_the_source_view()
   {
      var across = new A_link_over_text_that_is_edited("one two\nthree‸ four").InTheSourceView();
      across._editor.Link("two\nthree");
      _ = across.Frame;
      across.DrawnAsOneSetAnewAfterTyping("xx", at: "one two\nth‸ree four").Must().BeTrue();
   }

   ///<summary>As an application does it that finds the links anew each time the text changes.</summary>
   [XFOnUIThread] public void is_over_the_new_text_once_the_application_has_found_it()
   {
      _editor.Editor.Document.TextChanged += (_, _) => _editor.Link(_editor.Editor.Document.Text.Split(' ')[1]);
      Typed("x", at: "one t‸wo three").Click("txwo").ClickedLinks.Must().SequenceEqual(["to: txwo"]);
   }

   string Frame => _editor.Window.RenderFrame().Fingerprint;

   ///<summary>Whether typing <paramref name="text"/> leaves the editor looking as it does once <paramref name="linked"/> is set as links anew.</summary>
   bool DrawnAsOneSetAnewAfterTyping(string text, string at, params string[] linked)
   {
      _ = Frame;
      Typed(text, at);
      var moved = Frame;
      _editor.Link();
      _ = Frame;
      _editor.Link(linked);
      return moved == Frame;
   }

   static EditorInAWindow Toggling(Action<MarkdownEditor> toggle, string markdown)
   {
      var editor = new A_link_over_text_that_is_edited(markdown)._editor;
      toggle(editor.Editor);
      return editor;
   }

   EditorInAWindow Typed(string text, string at) => Selecting(at).Type(text);

   EditorInAWindow Selecting(string markdown)
   {
      _editor.Editor.Selection = MarkdownWithSelection.Parse(markdown).Selection;
      return _editor;
   }

   A_link_over_text_that_is_edited InTheSourceView()
   {
      _editor.Editor.ShowsSource = true;
      return this;
   }
}
