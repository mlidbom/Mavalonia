using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.EditorPlugins.EditorProcess.Texts;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Texts;

public class The_line_differences
{
   static IReadOnlyList<Replacement> InParts(string removed, string inserted) => LineDifferences.InParts(new Replacement(100, removed.Length, inserted), removed);

   [XF] public void leave_the_lines_between_two_that_differ_as_they_are() =>
      InParts("one\ntwo\nthree\n", "1\ntwo\nthree!\n").Must().SequenceEqual([new Replacement(100, 3, "1"), new Replacement(113, 0, "!")]);

   [XF] public void are_the_lines_that_are_added() => InParts("one\nthree", "one\ntwo\nthree").Must().SequenceEqual([new Replacement(104, 0, "two\n")]);
   [XF] public void are_the_lines_that_are_removed() => InParts("one\ntwo\nthree", "one\nthree").Must().SequenceEqual([new Replacement(104, 4, "")]);
   [XF] public void are_none_between_two_texts_that_are_the_same() => InParts("one\ntwo", "one\ntwo").Must().BeEmpty();

   [XF] public void make_the_same_text_as_the_whole()
   {
      Enumerable.Range(0, 5_000).Select(seed =>
                {
                   var random = new Random(seed);
                   var (before, after) = (ARandomText(random), ARandomText(random));
                   return (seed, before, after, made: before.With(LineDifferences.InParts(new Replacement(0, before.Length, after), before).Reverse()));
                })
                .Where(it => it.made != it.after)
                .Must().BeEmpty();

      static string ARandomText(Random random) => string.Concat(Enumerable.Range(0, random.Next(12)).Select(_ => "ab\n"[random.Next(3)]));
   }

   [XF] public void of_two_very_long_texts_are_found_soon_as_one()
   {
      var (before, after) = (Lines(10_000, "a"), Lines(10_000, "b"));
      InParts(before, after).Must().HaveCount(1);

      static string Lines(int count, string end) => string.Concat(Enumerable.Range(0, count).Select(it => $"{it}{end}\n"));
   }
}
