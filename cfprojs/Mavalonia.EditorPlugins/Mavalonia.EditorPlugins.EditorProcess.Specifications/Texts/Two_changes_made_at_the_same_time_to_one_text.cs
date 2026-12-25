using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.EditorPlugins.EditorProcess.Texts;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Texts;

public class Two_changes_made_at_the_same_time_to_one_text
{
   const string Text = "0123456789";

   ///<summary>The text with both changes: with the second rebased onto the first, which goes first where both insert at the same offset.</summary>
   static string WithBoth(Replacement first, Replacement second) => Text.With(TextChange.Of(first)).With(TextChange.Of(second).RebasedOnto(TextChange.Of(first), goesFirst: false));

   static string WithBothTheOtherWayAround(Replacement first, Replacement second) => Text.With(TextChange.Of(second)).With(TextChange.Of(first).RebasedOnto(TextChange.Of(second), goesFirst: true));

   [XF] public void both_apply_where_they_are_apart() => WithBoth(new Replacement(1, 1, "a"), new Replacement(5, 2, "bcd")).Must().Be("0a234bcd789");
   [XF] public void what_the_first_inserts_comes_first_where_both_insert() => WithBoth(new Replacement(5, 0, "ab"), new Replacement(5, 0, "cd")).Must().Be("01234abcd56789");
   [XF] public void what_is_inserted_in_a_stretch_that_the_other_removes_is_kept() => WithBoth(new Replacement(2, 6, ""), new Replacement(5, 0, "ab")).Must().Be("01ab89");
   [XF] public void what_both_put_in_place_of_the_same_stretch_is_kept() => WithBoth(new Replacement(2, 3, "ab"), new Replacement(2, 3, "cd")).Must().Be("01abcd56789");
   [XF] public void what_both_remove_is_removed_once() => WithBoth(new Replacement(2, 4, ""), new Replacement(4, 4, "")).Must().Be("0189");

   [XF] public void lead_to_the_same_text_whichever_is_made_first() =>
      Enumerable.Range(0, 20_000).Select(seed =>
                {
                   var random = new RandomText(seed);
                   var (first, second) = (random.ReplacementIn(Text), random.ReplacementIn(Text));
                   return (first, second, OneWay: WithBoth(first, second), TheOther: WithBothTheOtherWayAround(first, second));
                })
                .Where(it => it.OneWay != it.TheOther)
                .Must().BeEmpty();
}
