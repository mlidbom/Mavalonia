using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

public class Indenting
{
   static string Indent(string markdown) => Of(markdown, it => it.Indent());
   static string Outdent(string markdown) => Of(markdown, it => it.Outdent());

   static bool CanIndent(string markdown)
   {
      using var editor = EditorOf(markdown);
      return editor.CanIndent;
   }

   [XF] public void a_list_item_puts_it_in_a_list_inside_the_one_before_it() => Indent("- a\n- b‸").Must().Be("- a\n  - b‸");
   [XF] public void a_list_item_puts_it_in_the_list_inside_the_one_before_it() => Indent("- a\n  - b\n- c‸").Must().Be("- a\n  - b\n  - c‸");
   [XF] public void a_list_item_takes_the_list_inside_it_along() => Indent("- a\n- b‸\n  - c").Must().Be("- a\n  - b‸\n    - c");
   [XF] public void a_list_item_takes_its_other_lines_along() => Indent("- a\n- b‸\n  c\n\n  d").Must().Be("- a\n  - b‸\n    c\n\n    d");
   [XF] public void a_numbered_list_item_numbers_it_from_1() => Indent("1. a\n2. b‸").Must().Be("1. a\n   1. b‸");
   [XF] public void an_empty_list_item_puts_it_in_a_list_inside_the_one_before_it() => Indent("- a\n- ‸").Must().Be("- a\n\n  - ‸");
   [XF] public void a_list_item_in_a_quote_leaves_it_in_the_quote() => Indent("> - a\n> - b‸").Must().Be("> - a\n>   - b‸");
   [XF] public void the_first_item_of_a_list_is_not_possible() => CanIndent("- a‸").Must().BeFalse();
   [XF] public void a_paragraph_outside_lists_is_not_possible() => CanIndent("a‸").Must().BeFalse();
   [XF] public void less_puts_an_item_of_a_list_in_a_list_in_the_outer_list() => Outdent("- a\n  - b‸").Must().Be("- a\n- b‸");
   [XF] public void less_takes_an_item_out_of_its_list() => Outdent("- a\n- b‸").Must().Be("- a\n\nb‸");
   [XF] public void less_takes_the_list_inside_an_item_along_into_the_outer_list() => Outdent("- a\n  - b‸\n    - c").Must().Be("- a\n- b‸\n  - c");
   [XF] public void less_takes_the_list_inside_an_item_along_out_of_the_list() => Outdent("- a\n- b‸\n  - c\n    - d").Must().Be("- a\n\nb‸\n\n- c\n  - d");
   [XF] public void less_takes_a_list_that_is_indented_by_four_spaces_along_out_of_the_list_as_a_list() => Outdent("- a\n- b‸\n    - c").Must().Be("- a\n\nb‸\n\n- c");
   [XF] public void less_leaves_a_list_that_is_indented_by_four_spaces_so_in_the_outer_list() => Outdent("- a\n    - b‸\n        - c").Must().Be("- a\n- b‸\n    - c");
   [XF] public void less_leaves_the_empty_line_that_the_item_ends_with() => Outdent("- a‸\n    - b\n\n      c\n\n\n- d").Must().Be("a‸\n\n- b\n\n  c\n\n\n- d");
   [XF] public void less_twice_leaves_a_list_inside_the_item_a_list() => Of("- a\n  - b‸\n    - c", it => it.Outdent(), it => it.Outdent()).Must().Be("- a\n\nb‸\n\n- c");
   [XF] public void less_takes_the_other_paragraphs_and_code_of_an_item_along() => Outdent("- a\n  - b‸\n\n    c\n\n    ```\n      d\n    ```").Must().Be("- a\n- b‸\n\n  c\n\n  ```\n    d\n  ```");
   [XF] public void less_takes_the_list_inside_an_item_in_a_quote_along() => Outdent("> 1. a\n>    - b‸\n>      - c").Must().Be("> 1. a\n> 2. b‸\n>    - c");
   [XF] public void less_leaves_an_empty_item_after_it_in_a_list_inside_it() => Outdent("- a\n  - b‸\n  - ").Must().Be("- a\n- b‸\n\n  - ");
   [XF] public void less_leaves_an_empty_item_after_it_in_a_quote_in_a_list_inside_it() => Outdent("> - a\n>   - b‸\n>   - ").Must().Be("> - a\n> - b‸\n>\n>   - ");
   [XF] public void less_leaves_an_empty_item_after_it_in_the_list_when_it_leaves_all_lists() => Outdent("- a‸\n- ").Must().Be("a‸\n\n- ");
   [XF] public void an_empty_item_changes_nothing_where_it_would_become_text() => Of("- \n  - a\n  - ‸", it => it.Indent()).Must().Be("- \n  - a\n  - ‸");
   [XF] public void less_leaves_the_items_after_it_in_a_list_inside_it() => Outdent("- a\n  - b‸\n  - c").Must().Be("- a\n- b‸\n  - c");
}
