using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications;

///<summary>With Ctrl+Enter as the key that the application chooses for it, which many applications also send with.</summary>
public abstract class Ticking_a_task_with_a_key
{
   static EditorInAWindow Editor(string markdown, bool inTheSource)
   {
      var editor = new EditorInAWindow(markdown) { Editor = { ToggleTaskGesture = new KeyGesture(Key.Enter, KeyModifiers.Control) } };
      return inTheSource ? editor.ShowTheSourceOf(markdown) : editor;
   }

   static EditorInAWindow PressTheKey(EditorInAWindow editor) => editor.Press(PhysicalKey.Enter, RawInputModifiers.Control);

   ///<summary>The markdown after the key is pressed, and the keys that reach the application, as the editor's <see cref="InputElement.KeyDown"/>.</summary>
   static (string Markdown, IReadOnlyList<Key> Received) PressTheKeyIn(string markdown, bool inTheSource)
   {
      var editor = Editor(markdown, inTheSource);
      var received = new List<Key>();
      editor.Editor.KeyDown += (_, press) => received.Add(press.Key);
      return (PressTheKey(editor).Markdown, [..received.Where(it => it == Key.Enter)]);
   }

   public class In_the_rendered_view : Ticking_a_task_with_a_key
   {
      static string PressIn(string markdown) => PressTheKeyIn(markdown, inTheSource: false).Markdown;

      [XFOnUIThread] public void is_not_done_unless_the_application_chooses_the_key() => new MarkdownEditor().ToggleTaskGesture.Must().BeNull();

      [XFOnUIThread] public void ticks_the_task_that_the_caret_is_in() => PressIn("- [ ] a\n- [ ] b‸ c\n- [ ] d").Must().Be("- [ ] a\n- [x] b‸ c\n- [ ] d");
      [XFOnUIThread] public void takes_the_tick_away_from_one_that_is_ticked() => PressIn("- [x] a‸").Must().Be("- [ ] a‸");
      [XFOnUIThread] public void leaves_the_caret_before_the_text() => PressIn("- [ ] ‸a").Must().Be("- [x] ‸a");
      [XFOnUIThread] public void leaves_what_is_selected_selected() => PressIn("- [ ] a ⟦b⟧").Must().Be("- [x] a ⟦b⟧");
      [XFOnUIThread] public void ticks_an_empty_task() => PressIn("- [ ] ‸").Must().Be("- [x] ‸");
      [XFOnUIThread] public void ticks_the_task_that_the_caret_is_in_a_later_paragraph_of() => PressIn("- [ ] a\n\n  b‸").Must().Be("- [x] a\n\n  b‸");
      [XFOnUIThread] public void ticks_the_task_that_the_caret_is_in_a_quote_in() => PressIn("- [ ] a\n\n  > b‸").Must().Be("- [x] a\n\n  > b‸");
      [XFOnUIThread] public void ticks_the_innermost_of_tasks_in_tasks() => PressIn("- [ ] a\n  - [ ] b‸").Must().Be("- [ ] a\n  - [x] b‸");

      [XFOnUIThread] public void is_undone_as_one()
      {
         var editor = PressTheKey(Editor("- [ ] ‸a", inTheSource: false));
         editor.Press(PhysicalKey.Z, RawInputModifiers.Control).Markdown.Must().Be("- [ ] ‸a");
      }

      [XFOnUIThread] public void is_not_done_in_a_paragraph_where_the_key_goes_on_to_the_application() => PressTheKeyIn("- [ ] a\n\nb‸", inTheSource: false).Must().Satisfy(it => it.Markdown == "- [ ] a\n\nb‸" && it.Received.Count == 1);
      [XFOnUIThread] public void is_not_done_in_an_item_without_a_box_in_a_task() => PressTheKeyIn("- [ ] a\n  - b‸", inTheSource: false).Must().Satisfy(it => it.Markdown == "- [ ] a\n  - b‸" && it.Received.Count == 1);
      [XFOnUIThread] public void is_not_done_after_a_task_that_an_item_without_a_box_starts_with() => PressTheKeyIn("- - [ ] a\n\n  b‸", inTheSource: false).Must().Satisfy(it => it.Markdown == "- - [ ] a\n\n  b‸" && it.Received.Count == 1);
      [XFOnUIThread] public void keeps_the_key_from_the_application_in_a_task() => PressTheKeyIn("- [ ] a‸", inTheSource: false).Received.Must().BeEmpty();
   }

   public class In_the_source_view : Ticking_a_task_with_a_key
   {
      static string PressIn(string markdown) => PressTheKeyIn(markdown, inTheSource: true).Markdown;

      [XFOnUIThread] public void ticks_the_task_that_the_caret_is_in() => PressIn("- [ ] a\n- [ ] b‸ c").Must().Be("- [ ] a\n- [x] b‸ c");
      [XFOnUIThread] public void ticks_the_task_that_the_caret_is_in_the_box_of_and_leaves_the_caret_there() => PressIn("- [ ] a\n- [ ‸] b").Must().Be("- [ ] a\n- [x‸] b");
      [XFOnUIThread] public void ticks_the_task_that_the_caret_is_before_the_bullet_of_and_leaves_the_caret_there() => PressIn("- [ ] a\n‸- [ ] b").Must().Be("- [ ] a\n‸- [x] b");
      [XFOnUIThread] public void leaves_what_is_selected_selected() => PressIn("- [ ] a **⟦b⟧**").Must().Be("- [x] a **⟦b⟧**");
      [XFOnUIThread] public void is_not_done_in_a_paragraph_where_the_key_goes_on_to_the_application() => PressTheKeyIn("- [ ] a\n\nb‸", inTheSource: true).Must().Satisfy(it => it.Markdown == "- [ ] a\n\nb‸" && it.Received.Count == 1);
   }
}
