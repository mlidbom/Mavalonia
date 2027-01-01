using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.Objects_in_the_editor;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Blocks;
using static Mavalonia.Markdown.Controls.Specifications.Objects_in_the_editor.EditsAnywhere;

namespace Mavalonia.Markdown.Controls.Specifications.Drawn_links;

///<summary>Does the same edit at every position of documents with drawn links, and requires that what is shown changes as the edit says, and nothing else: so each link stays the link that it is.</summary>
public class Editing_anywhere_beside_drawn_links
{
   static readonly IReadOnlyList<string> Documents =
   [
      "a [b c](chip:i) d",
      "[b](chip:i)",
      "[b](chip:i)[c](chip:j)",
      "a[b](chip:i)c **d [e](chip:i) f** *[g](chip:j)* h **[k](chip:i)** ~~l[m](chip:j)~~",
      "- a [b](chip:i)\n- [c](chip:j)\n  d\n\n1. [e](chip:i) f",
      "> [b](chip:i)\n> c [d\n> e](chip:j) f",
      "| A [b](chip:i) | [c](chip:j) |\n|---|---|\n| [d \\| e](chip:i) | f [g](chip:j) h |",
      "# [b](chip:i) c\n\n[d](g)[e](chip:i) `h` [k](chip:j) \\* [-](chip:i) l [1.](chip:j)",
      "[b][c] d\\\n[e][c]f\n\ng\n\n[c]: chip:i",
      "a [C:\\\\_b\\\\](chip:i)d [`e` *f* &amp; g](chip:j \"h i\")\n[k](<chip:i>) <chip:l> m",
      "- [ ] [b](chip:i) c\n- [x] [x](chip:j)",
      "a! [b](chip:i) c\\! [d](chip:j)"
   ];

   ///<summary>In which an edit is worked out in a part of it. The definition that some of its links refer to is far from them.</summary>
   static string ALongDocument => string.Join("\n\nbetween\n\n", Documents);

   readonly EditsAnywhere _edits = new(new ViewWithDrawnLinks(), [..Documents, ALongDocument]);

   IReadOnlyList<string> ExceptionsBeforeADrawnLink(Action<RenderedEditor> edit, string shown) => _edits.Exceptions(edit, (_, text, index) => index < text.Length && text[index..].StartsWith(ObjectAsSaid.Object, StringComparison.Ordinal) ? [text.Insert(index, shown)] : null);

   [XFOnUIThread] public void by_typing_a_letter_shows_it_there() => _edits.Exceptions(it => it.Type("x"), (_, text, index) => [text.Insert(index, "x")]).Must().BeEmpty();
   [XFOnUIThread] public void by_typing_a_backslash_before_a_link_shows_it_there() => ExceptionsBeforeADrawnLink(it => it.Type("\\"), "\\").Must().BeEmpty();
   [XFOnUIThread] public void by_typing_an_exclamation_mark_before_a_link_shows_it_there() => ExceptionsBeforeADrawnLink(it => it.Type("!"), "!").Must().BeEmpty();
   [XFOnUIThread] public void by_pasting_a_word_shows_it_there() => _edits.Exceptions(it => it.Paste("xy"), (_, text, index) => [text.Insert(index, "xy")]).Must().BeEmpty();
   [XFOnUIThread] public void by_pasting_an_exclamation_mark_before_a_link_shows_it_there() => ExceptionsBeforeADrawnLink(it => it.Paste("x!"), "x!").Must().BeEmpty();
   [XFOnUIThread] public void by_pasting_a_link_draws_it_there() => _edits.Exceptions(it => it.Paste("[x|y](chip:j)"), (block, text, index) => IsBesideCode(block, index) ? null : [text.Insert(index, ObjectAsSaid.Object)]).Must().BeEmpty();
   [XFOnUIThread] public void by_deleting_the_character_before_the_caret_takes_that_away() => _edits.Exceptions(it => it.DeleteCharacterBefore(), (block, text, index) => index == 0 ? null : [AsShown(block, text.Remove(index - 1, 1))]).Must().BeEmpty();
   [XFOnUIThread] public void by_deleting_the_character_after_the_caret_takes_that_away() => _edits.Exceptions(it => it.DeleteCharacterAfter(), (block, text, index) => index == text.Length ? null : [AsShown(block, text.Remove(index, 1))]).Must().BeEmpty();
   [XFOnUIThread] public void by_breaking_the_line_shows_a_line_break_there() => _edits.Exceptions(it => it.BreakLine(), (block, text, index) => block is Paragraph && CanBeSplit(block, index) ? [text.Insert(index, "\n")] : null).Must().BeEmpty();
   [XFOnUIThread] public void by_starting_a_new_block_makes_two_blocks_of_the_text() => _edits.Exceptions(it => it.StartNewBlock(), (block, text, index) => CanBeSplit(block, index) ? [text[..index], text[index..]] : null).Must().BeEmpty();

   [XFOnUIThread] public void by_starting_a_new_block_and_deleting_backwards_shows_what_was_shown_before() =>
      _edits.Exceptions(it =>
      {
         it.StartNewBlock();
         it.DeleteCharacterBefore();
      }, (block, text, index) => CanBeSplit(block, index) ? [text] : null).Must().BeEmpty();

   [XFOnUIThread] public void by_formatting_any_of_the_text_changes_nothing_but_how_it_is_formatted() => _edits.ExceptionsToFormatting().Must().BeEmpty();
   [XFOnUIThread] public void and_undoing_it_restores_the_markdown_exactly() => _edits.ExceptionsToUndoing().Must().BeEmpty();
}
