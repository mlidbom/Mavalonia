using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.Deleting_text;

///<summary>The marker of a list item is on the line of the first block in it. With more in the item, it stays when that block is deleted.</summary>
public class that_a_list_item_starts_with
{
   static string BeforeTheCaret(string markdown) => Of(markdown, it => it.DeleteCharacterBefore());
   static string AfterTheCaret(string markdown) => Of(markdown, it => it.DeleteCharacterAfter());

   [XF] public void before_the_caret_leaves_the_text_after_it_in_the_item() => BeforeTheCaret("* ---\n\n  ‸b").Must().Be("* ‸b");
   [XF] public void after_the_caret_leaves_the_text_after_it_in_the_item() => AfterTheCaret("* ---‸\n\n  b").Must().Be("* ‸b");
   [XF] public void on_the_line_before_the_text_leaves_the_text_in_the_item() => BeforeTheCaret("* ---\n  ‸b").Must().Be("* ‸b");
   [XF] public void in_a_second_item_does_not_make_the_text_after_it_a_part_of_the_first() => BeforeTheCaret("* a\n* ---\n\n  ‸b").Must().Be("* a\n* ‸b");
   [XF] public void in_a_numbered_item_leaves_the_text_after_it_in_the_item() => BeforeTheCaret("1. a\n2. ---\n\n   ‸b\n3. c").Must().Be("1. a\n2. ‸b\n3. c");
   [XF] public void in_an_item_in_a_quote_leaves_the_text_after_it_in_the_item() => BeforeTheCaret("> * ---\n>\n>   ‸b").Must().Be("> * ‸b");
   [XF] public void in_an_item_of_a_list_in_a_list_leaves_the_text_after_it_in_the_item() => BeforeTheCaret("- a\n  * ---\n\n    ‸b").Must().Be("- a\n  * ‸b");
   [XF] public void in_a_quote_in_the_item_leaves_the_text_after_the_quote_in_the_item() => BeforeTheCaret("* > ---\n\n  ‸b").Must().Be("* ‸b");
   [XF] public void before_a_list_in_the_item_leaves_that_list_in_it() => AfterTheCaret("* ---‸\n  - b\n  - c").Must().Be("* - ‸b\n  - c");
   [XF] public void with_windows_line_breaks_leaves_the_text_after_it_in_the_item() => BeforeTheCaret("* ---\r\n\r\n  ‸b\r\n* c").Must().Be("* ‸b\r\n* c");
   [XF] public void that_is_a_selected_table_leaves_the_text_after_it_in_the_item() => BeforeTheCaret("x\n\n* | ⟦a | b⟧ |\n  |---|---|\n\n  c").Must().Be("x\n\n* ‸c");
   [XF] public void with_nothing_else_in_the_item_leaves_no_item() => BeforeTheCaret("* ---\n\n‸b").Must().Be("‸b");

   ///<summary>The dash of the item and those of the line would be a single line across the page.</summary>
   [XF] public void before_dashes_that_the_marker_would_become_a_part_of_leaves_no_marker() => AfterTheCaret("- ***‸\n  ---").Must().Be("  ---‸");
}
