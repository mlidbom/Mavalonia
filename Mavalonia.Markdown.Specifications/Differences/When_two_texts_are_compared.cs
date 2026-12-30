using Mavalonia.Markdown.Differences;
using Compze.Must;
using Compze.xUnitBDD;

namespace Mavalonia.Markdown.Specifications.Differences;

public class When_two_texts_are_compared
{
   ///<summary>A line as in "+ One [more] word", with the changed words in brackets.</summary>
   static IReadOnlyList<string> Compare(string before, string after) =>
      [..TextDifference.From(before, after).WithChangedWords().Lines.Select(it => $"{GetSign(it.Kind)} {string.Concat(it.Parts.Select(part => part.IsChangedWord ? $"[{part.Text}]" : part.Text))}")];

   static char GetSign(DifferenceKind kind) => kind switch { DifferenceKind.Added => '+', DifferenceKind.Removed => '-', _ => '=' };

   [XF] public void the_lines_that_both_have_are_unchanged() => Compare("One\nTwo", "One\nTwo\nThree").Must().SequenceEqual(["= One", "= Two", "+ Three"]);

   [XF] public void the_changed_words_of_a_line_are_marked() =>
      Compare("Lock what the names tell you to.", "Lock only what the names tell you to do.").Must().SequenceEqual(["- Lock what the names tell you to.", "+ Lock [only ]what the names tell you to[ do]."]);

   [XF] public void no_word_is_marked_when_the_lines_were_only_wrapped_anew() =>
      Compare("Lock what the\nnames tell you to.", "Lock what the names\ntell you to.").Must().SequenceEqual(["- Lock what the", "- names tell you to.", "+ Lock what the names", "+ tell you to."]);

   [XF] public void lines_that_have_little_in_common_have_no_words_marked() => Compare("Lock what the names tell you to.", "Never feed quokkas at night.").Must().SequenceEqual(["- Lock what the names tell you to.", "+ Never feed quokkas at night."]);

   [XF] public void all_lines_of_a_new_text_are_added() => Compare("", "One\nTwo").Must().SequenceEqual(["+ One", "+ Two"]);
}
