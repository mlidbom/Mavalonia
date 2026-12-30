using Avalonia.Controls;
using Avalonia.VisualTree;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Differences;

///<summary>As <see cref="SidesOfADifference.LinesBefore"/> describes it.</summary>
public class When_two_versions_of_a_markdown_text_are_compared
{
   static void Shows(string before, string after, IReadOnlyList<string> linesBefore, IReadOnlyList<string> linesAfter)
   {
      var view = new SideBySideDifferenceView(before, after, "Before", "After");
      var sides = new SidesOfADifference(view, new HeadlessWindow(view));
      sides.LinesBefore.Must().SequenceEqual(linesBefore);
      sides.LinesAfter.Must().SequenceEqual(linesAfter);
   }

   [XFOnUIThread] public void two_that_look_the_same_have_no_changes() => Shows("* One\n* **Two**", "- One\n- __Two__", ["= One", "= Two"], ["= One", "= Two"]);

   [XFOnUIThread] public void a_changed_paragraph_has_its_changed_words_marked() =>
      Shows("# Locking\n\nLock what the names tell you to.", "# Locking\n\nLock only what the names tell you to.",
            ["= Locking", "- Lock what the names tell you to."],
            ["= Locking", "+ Lock [only ]what the names tell you to."]);

   [XFOnUIThread] public void a_removed_item_of_a_list_is_one_change() => Shows("- One\n- Two\n- Three", "- One\n- Three", ["= One", "- Two", "= Three"], ["= One", "= Three"]);

   [XFOnUIThread] public void an_item_added_to_a_numbered_list_changes_none_after_it() => Shows("1. One\n2. Three", "1. One\n2. Two\n3. Three", ["= One", "= Three"], ["= One", "+ Two", "= Three"]);

   [XFOnUIThread] public void only_the_changed_lines_of_a_block_of_code_are_changes() =>
      Shows("```x\nvar a = 1;\n\nvar b = 2;\n```", "```x\nvar a = 1;\n\nvar b = 3;\n```", ["= var a = 1;", "= ", "- var b = [2];"], ["= var a = 1;", "= ", "+ var b = [3];"]);

   [XFOnUIThread] public void a_line_that_replaces_another_one_has_no_marked_words() =>
      Shows("- Lock what the names tell you to.", "- Never feed quokkas.", ["- Lock what the names tell you to."], ["+ Never feed quokkas."]);

   [XFOnUIThread] public void a_line_that_replaces_a_similar_one_is_apart_from_those_added_beside_it() =>
      Shows("- Lock what the names tell you to.", "- Never feed quokkas.\n- Lock only what the names tell you to.\n- Otherwise, ask.",
            ["- Lock what the names tell you to."],
            ["+ Never feed quokkas.", "+ Lock [only ]what the names tell you to.", "+ Otherwise, ask."]);

   [XFOnUIThread] public void a_link_that_leads_elsewhere_is_a_change_without_marked_words() => Shows("See [names](one.md).", "See [names](two.md).", ["- See names."], ["+ See names."]);

   [XFOnUIThread] public void text_that_becomes_bold_is_a_change_without_marked_words() => Shows("Never lock.", "**Never** lock.", ["- Never lock."], ["+ Never lock."]);

   [XFOnUIThread] public void text_that_becomes_a_heading_is_a_change() => Shows("Locking", "# Locking", ["- Locking"], ["+ Locking"]);

   [XFOnUIThread] public void a_new_text_has_one_side() => Shows("", "# Feeding\n\nFeed them at noon.", [], ["+ Feeding", "+ Feed them at noon."]);

   [XFOnUIThread] public void a_deleted_text_has_one_side() => Shows("Feed them at noon.", "", ["- Feed them at noon."], []);

   public class with_a_diff_in_both_where_diffs_are_to_be_shown_side_by_side : When_two_versions_of_a_markdown_text_are_compared
   {
      readonly SideBySideDifferenceView _view = new("```diff\n-a\n+b\n```", "```diff\n-a\n+c\n```", "Before", "After");
      readonly HeadlessWindow _window;
      readonly SidesOfADifference _sides;

      public with_a_diff_in_both_where_diffs_are_to_be_shown_side_by_side()
      {
         _window = new HeadlessWindow(_view);
         _sides = new SidesOfADifference(_view, _window);
         foreach(var layout in new[] { DiffLayout.Unified, DiffLayout.SideBySide }) (_sides.Before.DiffLayout, _sides.After.DiffLayout) = (layout, layout);
         _window.RenderFrame();
      }

      [XFOnUIThread] public void each_has_it_as_it_is_written() => (string.Join(", ", _sides.LinesBefore), string.Join(", ", _sides.LinesAfter)).Must().Be(("= -a, - +b", "= -a, + +c"));

      [XFOnUIThread] public void neither_has_it_side_by_side() => _view.GetVisualDescendants().OfType<SideBySideDifferenceView>().Must().BeEmpty();

      [XFOnUIThread] public void it_can_be_copied_but_not_switched()
      {
         _window.MoveThePointerTo(_sides.InTheWindow(_sides.After, "-a").Center);
         _window.RenderFrame();
         _window.Seen<Button>().Select(it => it.Content as string).ToList().Must().Satisfy(it => it.Contains("diff · Copy") && !it.Contains("Unified"));
      }
   }
}
