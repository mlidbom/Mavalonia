using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.Objects_in_the_editor;
using Mavalonia.Markdown.Rendering.Blocks;
using static Mavalonia.Markdown.Controls.Specifications.Objects_in_the_editor.EditsAnywhere;

namespace Mavalonia.Markdown.Controls.Specifications.Images_in_the_editor;

///<summary>Does the same edit at every position of documents with images, and requires that what is shown changes as the edit says, and nothing else: so each image stays the image that it is.</summary>
public class Editing_anywhere_beside_images
{
   static readonly IReadOnlyList<string> Documents =
   [
      "a ![b c](i.png) d",
      "![b](i.png)",
      "![b](i.png)![c](j.png)",
      "a![b](i.png)c **d ![e](i.png) f** *![g](j.png)* h **![k](i.png)** ~~l![m](j.png)~~",
      "- a ![b](i.png)\n- ![c](j.png)\n  d\n\n1. ![e](i.png) f",
      "> ![b](i.png)\n> c ![d\n> e](j.png) f",
      "| A ![b](i.png) | ![c](j.png) |\n|---|---|\n| ![d \\| e](i.png) | f ![g](j.png) h |",
      "# ![b](i.png) c\n\n[d![e](i.png) f](g) `h` ![k](j.png) \\* ![-](i.png) l ![1.](j.png)",
      "![b][c] d\\\n![e][c]f\n\ng\n\n[c]: i.png",
      "a ![C:\\\\_b\\\\](i.png)d ![`e` *f* &amp; g](j.png \"h i\")\n![k](<i.png>)"
   ];

   ///<summary>In which an edit is worked out in a part of it. The definition that some of its links refer to is far from them.</summary>
   static string ALongDocument => string.Join("\n\nbetween\n\n", Documents);

   readonly EditsAnywhere _edits = new(new ViewWithLoadedImages(), [..Documents, ALongDocument]);

   [XFOnUIThread] public void by_typing_a_letter_shows_it_there() => _edits.Exceptions(it => it.Type("x"), (_, text, index) => [text.Insert(index, "x")]).Must().BeEmpty();
   [XFOnUIThread] public void by_typing_a_backslash_beside_an_image_shows_it_there() => _edits.Exceptions(it => it.Type("\\"), (_, text, index) => index < text.Length && text[index..].StartsWith(ObjectAsSaid.Object, StringComparison.Ordinal) ? [text.Insert(index, "\\")] : null).Must().BeEmpty();
   [XFOnUIThread] public void by_pasting_a_word_shows_it_there() => _edits.Exceptions(it => it.Paste("xy"), (_, text, index) => [text.Insert(index, "xy")]).Must().BeEmpty();
   [XFOnUIThread] public void by_pasting_an_image_shows_it_there() => _edits.Exceptions(it => it.Paste("![x|y](j.png)"), (block, text, index) => IsBesideCode(block, index) ? null : [text.Insert(index, ObjectAsSaid.Object)]).Must().BeEmpty();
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
