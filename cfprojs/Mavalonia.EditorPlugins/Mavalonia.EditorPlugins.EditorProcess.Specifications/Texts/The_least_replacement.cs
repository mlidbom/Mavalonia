using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.EditorPlugins.EditorProcess.Texts;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Texts;

public class The_least_replacement
{
   static Replacement LeastOf(string removed, string inserted) => new Replacement(10, removed.Length, inserted).Least(removed);

   [XF] public void is_only_of_what_differs() => LeastOf("one two three", "one 2 three").Must().Be(new Replacement(14, 3, "2"));
   [XF] public void changes_nothing_when_nothing_differs() => LeastOf("one", "one").ChangesNothing.Must().BeTrue();
   [XF] public void inserts_only_what_is_added_to_what_repeats() => LeastOf("aa", "aaa").Must().Be(new Replacement(12, 0, "a"));
   [XF] public void removes_only_what_is_taken_from_what_repeats() => LeastOf("aaa", "aa").Must().Be(new Replacement(12, 1, ""));
   [XF] public void does_not_split_a_surrogate_pair_whose_second_half_differs() => LeastOf("x\U0001F600", "x\U0001F601").Must().Be(new Replacement(11, 2, "\U0001F601"));
   [XF] public void does_not_split_a_surrogate_pair_whose_first_half_differs() => LeastOf("\U0001F600x", "\U0001FA00x").Must().Be(new Replacement(10, 2, "\U0001FA00"));
}
