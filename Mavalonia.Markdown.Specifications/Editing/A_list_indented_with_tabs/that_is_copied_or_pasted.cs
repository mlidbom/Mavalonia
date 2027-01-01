using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.A_list_indented_with_tabs;

public class that_is_copied_or_pasted
{
   static string Copied(string markdown)
   {
      using var editor = EditorOf(markdown);
      return editor.SelectedMarkdown;
   }

   static string Paste(string markdown, string into) => Of(into, it => it.Paste(markdown));

   [XF] public void as_a_whole_has_its_tabs() => Copied("- ⟦a\n\t- b\n\t\t- c\n- d⟧").Must().Be("- a\n\t- b\n\t\t- c\n- d");
   [XF] public void from_inside_an_item_has_the_same_lists_in_it() => Copied("- a\n\t- ⟦b\n\t\t- c\n\n\t\t\td\n\t- e⟧").Must().Be("  - b\n      - c\n\n          d\n  - e");
   [XF] public void from_a_quote_has_the_same_lists_in_it() => Copied(">\t- ⟦a\n>\t\t- b⟧").Must().Be("a\n  - b");
   [XF] public void into_an_empty_text_has_its_tabs() => Paste("- x\n\t- y", into: "‸").Must().Be("- x\n\t- y‸");
   [XF] public void into_a_list_with_tabs_has_tabs() => Paste("- x\n\t- y", into: "- a\n\t- b\n\n\t\t‸").Must().Be("- a\n\t- b\n\n\t\t- x\n\t\t\t- y‸");
   [XF] public void into_a_list_with_spaces_has_spaces() => Paste("- x\n\t- y", into: "- a\n  - b\n\n    ‸").Must().Be("- a\n  - b\n\n    - x\n        - y‸");
   [XF] public void as_a_quote_has_the_same_lists_in_it() => Of("‸", it => it.Quote("1. x\n\t- y")).Must().Be("> 1. x\n>     - y\n\n‸");
}
