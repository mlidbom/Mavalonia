using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diffs;

public class What_is_shown_as_code
{
   static void IsCode(string markdown) => new DiffInAView(markdown).AllSides.Count.Must().Be(0);

   [XFOnUIThread] public void a_diff_that_says_nothing_of_what_was_removed_or_added() => IsCode(ADiff.InMarkdown("--- a/x\n+++ b/x\n@@ -1 +1 @@\n a"));
   [XFOnUIThread] public void an_empty_one() => IsCode(ADiff.InMarkdown(""));
   [XFOnUIThread] public void one_that_is_still_being_written() => IsCode("```diff\n-a\n+b");
   [XFOnUIThread] public void code_in_another_language() => IsCode("```text\n-a\n+b\n```");
   [XFOnUIThread] public void but_not_a_diff_in_any_case_or_a_patch() => new DiffInAView("```DIFF\n-a\n+b\n```\n\n```patch\n-a\n+b\n```").AllSides.Count.Must().Be(2);
}
