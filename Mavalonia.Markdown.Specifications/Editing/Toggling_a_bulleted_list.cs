using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Rendering.Containers;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

public class Toggling_a_bulleted_list
{
   static string Bulleted(string markdown) => Of(markdown, it => it.ToggleList(ListKind.Bulleted));

   [XF] public void makes_the_paragraph_at_the_caret_an_item_of_a_list() => Bulleted("a‸").Must().Be("- a‸");
   [XF] public void makes_the_heading_at_the_caret_an_item_of_a_list() => Bulleted("# a‸").Must().Be("- # a‸");
   [XF] public void makes_a_paragraph_in_a_quote_an_item_of_a_list_in_the_quote() => Bulleted("> a‸").Must().Be("> - a‸");
   [XF] public void makes_each_selected_paragraph_an_item_of_one_list() => Bulleted("⟦a\n\nb⟧").Must().Be("- ⟦a\n- b⟧");
   [XF] public void makes_the_paragraph_after_a_list_its_next_item() => Bulleted("- a\n\nb‸").Must().Be("- a\n- b‸");
   [XF] public void makes_the_paragraph_before_a_list_its_first_item() => Bulleted("a‸\n\n- b").Must().Be("- a‸\n- b");
   [XF] public void makes_the_selected_paragraphs_items_when_some_of_them_are() => Bulleted("⟦a\n\n- b⟧").Must().Be("- ⟦a\n- b⟧");
   [XF] public void makes_a_paragraph_after_the_first_of_a_list_item_the_first_item_of_a_list_inside_the_item() => Bulleted("- a\n\n  b‸").Must().Be("- a\n  - b‸");
   [XF] public void makes_an_empty_paragraph_after_the_first_of_a_list_item_the_first_item_of_a_list_inside_the_item() => Bulleted("- a\n\n  ‸\n\nb").Must().Be("- a\n\n  - ‸\n\nb");
   [XF] public void makes_a_paragraph_an_item_with_all_its_text_when_a_line_of_it_would_start_a_list_there() => Bulleted("a‸\n     - b").Must().Be("- a‸\n  \\- b");
   [XF] public void leaves_what_follows_an_empty_paragraph_as_it_is_when_it_would_be_a_part_of_the_item() => Bulleted("⟦a\n\n⟧\n\n    b").Must().Be("- ⟦a\n\n⟧\n\n    b");
   [XF] public void makes_a_paragraph_that_ends_with_a_link_whose_text_ends_with_a_line_break_an_item() => Bulleted("> ‸[a\n> ](b)").Must().Be("> - ‸[a\n>   ](b)");
   [XF] public void takes_the_item_at_the_caret_out_of_its_list() => Bulleted("- a‸").Must().Be("a‸");
   [XF] public void takes_an_item_out_of_its_list_with_a_line_far_in_as_it_is_when_it_would_start_a_list_otherwise() => Bulleted("- a‸\n      - b").Must().Be("a‸\n    - b");
   [XF] public void takes_an_item_in_the_middle_of_a_list_out_of_it() => Bulleted("- a\n- b‸\n- c").Must().Be("- a\n\nb‸\n\n- c");
   [XF] public void takes_an_item_of_a_list_inside_another_item_into_the_list_of_that_item() => Bulleted("- a\n  - b‸").Must().Be("- a\n- b‸");
   [XF] public void takes_each_selected_item_out_of_its_list() => Bulleted("- ⟦a\n- b⟧").Must().Be("⟦a\n\nb⟧");
   [XF] public void takes_an_empty_item_out_of_a_list_inside_another_item_after_one_with_text() => Bulleted("- a\n  - ⟦b\n  - ⟧").Must().Be("- a\n- ⟦b\n- ⟧");
   [XF] public void takes_an_empty_item_out_of_a_list_inside_another_item_and_leaves_the_item_after_it() => Bulleted("- a\n  - ⟦b\n  - ⟧\n  - c").Must().Be("- a\n- ⟦b\n- ⟧\n  - c");
   [XF] public void turns_a_numbered_list_into_a_bulleted_one() => Bulleted("1. a‸\n2. b").Must().Be("- a‸\n- b");
   [XF] public void leaves_a_paragraph_that_starts_before_the_end_of_the_table_before_it_as_it_is() => Bulleted("⟦a |\n-|\nc\\\n|⟧").Must().Be("⟦a |\n-|\nc\\\n⟧|");
   [XF] public void leaves_code_blocks_alone() => Bulleted("```\na‸\n```").Must().Be("```\na‸\n```");
   [XF] public void is_undone_as_one() => Of("⟦a\n\nb⟧", it => it.ToggleList(ListKind.Bulleted), it => it.Undo()).Must().Satisfy(it => it.Replace("‸", "", StringComparison.Ordinal) == "a\n\nb");
}
