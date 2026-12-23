using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.A_task;

public class that_is_pasted
{
   static string Paste(string markdown, string into) => Of(into, it => it.Paste(markdown));

   [XF] public void with_another_into_an_empty_paragraph_adds_the_list() => Paste("- [ ] a\n- [x] b", into: "‸").Must().Be("- [ ] a\n- [x] b‸");
   [XF] public void after_the_text_of_another_is_put_in_that() => Paste("- [ ] b", into: "- [ ] a‸").Must().Be("- [ ] a\n\n  - [ ] b‸");

   public class into_another
   {
      [XF] public void that_is_empty_takes_the_place_of_its_box() => Paste("- [x] a", into: "- [ ] ‸").Must().Be("- - [x] a‸");
      [XF] public void with_a_paragraph_before_it_goes_after_the_box() => Paste("a\n\n- [x] b", into: "- [ ] ‸").Must().Be("- [ ] a\n\n  - [x] b‸");
      [XF] public void before_its_text_leaves_that_its_box() => Paste("- [x] a", into: "- [ ] ‸b").Must().Be("- [ ] \n\n  - [x] a‸\n\n  b");
   }
}
