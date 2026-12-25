using AvaloniaEdit.Document;
using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Specifications.Editing;

///<summary>Does the same edit at every position of documents with all the markup that messages have, and requires that what is shown changes as the edit says, and nothing else.</summary>
public class Editing_anywhere
{
   static readonly IReadOnlyList<string> Documents =
   [
      "# Head *one*\n\nSome **bold**, *italic*, ***both***, ~~gone~~ and `code` text, [a *link*](https://example.org) and <https://example.org>.",
      "- one **two**\n- *three*\n  - four `five`\n    second line\n- six\n\n1. seven\n2. eight\n\n   nine",
      "- one\n  - two\n- \n  - three\n    - four *five*\n-\n  - six",
      "> quote **one** two\n> three\n>\n> - four\n> - *five*\n>\n> > six",
      "Before\n\n| Aa | **Bb** |\n|----|----|\n| `cc` dd | [ee](https://example.org) |\n| ff \\| gg | ~~hh~~ |\n\nAfter",
      "> | Aa | Bb |\n> |---|---|\n> | cc | *dd* |\n>\n> after",
      "one\n\n```cs\nvar x = 1;\n\n  y();\n```\n\n- two\n\n  ```\n  z\n  ```",
      "one **two three** four **five**\n**six**\\\nseven  \neight \nnine",
      "a \\* b &amp; c \\_d\\_ 👩‍👩‍👧 åäö 日本語 **é**",
      "\n\none\n\n\n\n**two**\n\n---\n\n",
      "In C:\\Dev\\_worktrees\\.a\\*.cs and (**D:\\_b\\**), \\\\c\\_d\\ e\\\\_f\n\n| ~\\_g h | .\\\\\\_i |\n|---|---|\n| `C:\\_j` %K%\\_l | *D:\\_m\\* |",
      "a b\n\n# c d\n\n- e f\n\n**g** h i\nj **k**\n\n| l m | `n` o |\n|---|---|\n| p **q** | r |"
   ];

   static IEnumerable<string> DocumentsInEveryForm => Documents.SelectMany(it => new[] { it, it.Replace("\n", "\r\n", StringComparison.Ordinal), string.Join('\n', it.Split('\n').Select(line => "> " + line)), string.Join('\n', it.Split('\n').Select((line, number) => number == 0 ? "- " + line : line.Length == 0 ? "" : "  " + line)) });

   static IReadOnlyList<string> TextsOf(RenderedMarkdown rendered) => [..rendered.Blocks.Select(it => it.Text.Value)];

   static IEnumerable<(string Document, int Block, int Index)> PositionsIn(string document) =>
      RenderedMarkdown.Of(document).Blocks.Index().SelectMany(block => Enumerable.Range(0, block.Item.Text.Length + 1).Select(index => (document, block.Index, index)));

   ///<summary>Where the edit does something else than what <paramref name="expected"/> says it should, or leaves the caret elsewhere than in the last of the blocks that it makes of the one that it edits.</summary>
   static IReadOnlyList<string> Exceptions(Action<RenderedEditor> edit, Func<RenderedBlock, int, IReadOnlyList<string>?> expected) =>
   [
      ..from position in DocumentsInEveryForm.SelectMany(PositionsIn)
        let before = RenderedMarkdown.Of(position.Document)
        let block = before.Blocks[position.Block]
        let expectedTexts = expected(block, position.Index)
        where expectedTexts is not null
        let actual = After(edit, position.Document, new RenderedPosition(block, position.Index).Offset)
        let allExpected = TextsOf(before).Take(position.Block).Concat(expectedTexts).Concat(TextsOf(before).Skip(position.Block + 1)).ToList()
        where !allExpected.SequenceEqual(actual.Texts) || actual.BlockOfTheCaret != position.Block + expectedTexts.Count - 1
        select $"{position.Document.Insert(new RenderedPosition(block, position.Index).Offset, "‸")} => {actual.Markdown}"
   ];

   static (string Markdown, IReadOnlyList<string> Texts, int BlockOfTheCaret) After(Action<RenderedEditor> edit, string document, int caret)
   {
      using var editor = new RenderedEditor(new TextDocument(document), TextSelection.CaretAt(caret));
      edit(editor);
      return (editor.Document.Text, TextsOf(editor.Rendered), editor.Rendered.Blocks.Index().Single(it => it.Item == editor.CaretPosition.Block).Index);
   }

   static bool IsTextThatCanBeSplit(RenderedBlock block, int index) => block is Paragraph or Heading && index > 0 && index < block.Text.Length && !block.Text.Chars[index - 1].IsWhiteSpace && !block.Text.Chars[index].IsWhiteSpace && IsBetweenCharacters(block, index);

   static bool IsBetweenCharacters(RenderedBlock block, int index) => index == block.Text.Length || block.Text.Boundaries.StartOfCharacterBefore(index + 1) == index || block.Text.Boundaries.StartOfCharacterBefore(block.Text.Boundaries.EndOfCharacterAfter(index)) == index;

   ///<summary>What is shown of the text of <paramref name="block"/> without what is from <paramref name="start"/> to <paramref name="end"/>. Markdown shows no space at the start of a line, nor at the end of a cell.</summary>
   static string ShownWithout(RenderedBlock block, int start, int end)
   {
      var text = block.Text.Value.Remove(start, end - start);
      if(block is CodeBlock) return text;

      var lines = string.Join('\n', text.Split('\n').Select(it => it.TrimStart(' ')));
      return block is TableCell ? lines.TrimEnd(' ') : lines;
   }

   static bool HasAnEmptyLine(string text) => text.Split('\n').Any(string.IsNullOrWhiteSpace);

   [XF] public void by_typing_a_letter_shows_that_letter_there_and_nothing_else_changes() =>
      Exceptions(it => it.Type("x"), (block, index) => block is ThematicBreak || !IsBetweenCharacters(block, index) ? null : [block.Text.Value.Insert(index, "x")]).Must().BeEmpty();

   [XF] public void by_typing_a_space_between_two_letters_shows_that_space_there_and_nothing_else_changes() =>
      Exceptions(it => it.Type(" "), (block, index) => index == 0 || index == block.Text.Length || !char.IsLetter(block.Text.Value[index - 1]) || !char.IsLetter(block.Text.Value[index]) || !IsBetweenCharacters(block, index) ? null : [block.Text.Value.Insert(index, " ")]).Must().BeEmpty();

   [XF] public void by_deleting_the_character_before_the_caret_takes_that_character_away_and_nothing_else_changes() =>
      Exceptions(it => it.DeleteCharacterBefore(), (block, index) => index == 0 || !IsBetweenCharacters(block, index) ? null : [ShownWithout(block, block.Text.Boundaries.StartOfCharacterBefore(index), index)]).Must().BeEmpty();

   ///<summary>A line that is left empty ends the paragraph, so those words are left out.</summary>
   [XF] public void by_deleting_the_word_after_the_caret_without_the_space_after_it_takes_that_word_away_and_nothing_else_changes() =>
      Exceptions(it =>
      {
         it.Select(new TextSelection(it.Selection.Caret, (it.CaretPosition with { Index = EndOfTheWordAt(it.CaretPosition.Block, it.CaretPosition.Index) }).Offset));
         it.DeleteCharacterAfter();
      }, (block, index) => IsTheStartOfAWord(block, index) && ShownWithout(block, index, EndOfTheWordAt(block, index)) is var shown && !HasAnEmptyLine(shown) ? [shown] : null).Must().BeEmpty();

   static bool IsTheStartOfAWord(RenderedBlock block, int index) => index < block.Text.Length && block.Text.Boundaries.StartOfWordBefore(index + 1) == index && !block.Text.Chars[index].IsWhiteSpace;
   static int EndOfTheWordAt(RenderedBlock block, int index) => block.Text.Boundaries.EndOfWordWithoutSpacesAfter(index);

   ///<summary>Each word of each document, and each punctuation that stands where a word could.</summary>
   static IEnumerable<(string Document, int Block, int Start, int End)> WordsIn(string document) =>
      from block in RenderedMarkdown.Of(document).Blocks.Index()
      from start in Enumerable.Range(0, block.Item.Text.Length)
      where IsTheStartOfAWord(block.Item, start)
      select (document, block.Index, start, EndOfTheWordAt(block.Item, start));

   ///<summary>What is shown of each block, with <c>◌</c> in place of what is from <paramref name="start"/> to <paramref name="end"/> of the text of block number <paramref name="number"/>.</summary>
   static IReadOnlyList<string> ShownWithout(RenderedMarkdown rendered, int number, int start, int end) =>
   [
      ..rendered.Blocks.Index().Select(block => string.Concat(block.Item.Containers.OutermostFirst.Select(it => it.GetType().Name + " > ")) + block.Item.GetType().Name + ": " + string.Concat(
                                          block.Item.Text.Chars.Index().Where(it => block.Index != number || it.Index <= start || it.Index >= end)
                                               .Select(it => block.Index == number && it.Index == start ? "◌" : Shown(it.Item))))
   ];

   ///<summary>Bold and italic don't show on white space.</summary>
   static string Shown(RenderedChar it) => it.IsWhiteSpace ? it.Value.ToString() : $"{it.Value}{(it.Formatting.Formats == TextFormats.None ? "" : $"[{it.Formatting.Formats}]")}{it.Formatting.Link?.Target}";

   ///<summary>Where writing <paramref name="text"/> over a word changes anything but that word that is shown.</summary>
   static IReadOnlyList<string> ExceptionsWritingOverEachWord(string text, Action<RenderedEditor> write) => ExceptionsWritingOver(DocumentsInEveryForm.SelectMany(WordsIn), text, write);

   static IReadOnlyList<string> ExceptionsWritingOver(IEnumerable<(string Document, int Block, int Start, int End)> words, string text, Action<RenderedEditor> write)
   {
      return [..words.Select(ExceptionAt).OfType<string>()];

      string? ExceptionAt((string Document, int Block, int Start, int End) word)
      {
         var before = RenderedMarkdown.Of(word.Document);
         var selected = new TextSelection(new RenderedPosition(before.Blocks[word.Block], word.Start).Offset, new RenderedPosition(before.Blocks[word.Block], word.End).Offset);
         using var editor = new RenderedEditor(new TextDocument(word.Document), selected);
         write(editor);

         var isOnlyTheWordChanged = editor.Rendered.Blocks.Count == before.Blocks.Count
                                 && editor.Rendered.Blocks[word.Block].Text.Value[word.Start..].StartsWith(text, StringComparison.Ordinal)
                                 && editor.CaretPosition == new RenderedPosition(editor.Rendered.Blocks[word.Block], word.Start + text.Length)
                                 && ShownWithout(before, word.Block, word.Start, word.End).SequenceEqual(ShownWithout(editor.Rendered, word.Block, word.Start, word.Start + text.Length));
         return isOnlyTheWordChanged ? null : $"{word.Document.Insert(selected.End, "⟧").Insert(selected.Start, "⟦")} => {editor.Document.Text}";
      }
   }

   [XF] public void by_typing_over_a_word_changes_that_word_and_nothing_else() => ExceptionsWritingOverEachWord("Xy", Editing.Type("Xy")).Must().BeEmpty();
   [XF] public void by_typing_several_words_over_a_word_that_is_not_before_a_space_that_ends_a_line_changes_that_word_and_nothing_else() =>
      ExceptionsWritingOver(DocumentsInEveryForm.SelectMany(WordsIn).Where(it => !IsBeforeASpaceThatEndsALine(it)), "Xy z", Editing.Type("Xy z")).Must().BeEmpty();

   static bool IsBeforeASpaceThatEndsALine((string Document, int Block, int Start, int End) word) => RenderedMarkdown.Of(word.Document).Blocks[word.Block].Text.Value[word.End..].StartsWith(" \n", StringComparison.Ordinal);
   [XF] public void by_pasting_over_a_word_changes_that_word_and_nothing_else() => ExceptionsWritingOverEachWord("Xy", it => it.Paste("Xy")).Must().BeEmpty();

   [XF] public void by_breaking_the_line_inside_the_text_of_a_paragraph_shows_a_line_break_there_and_nothing_else_changes() =>
      Exceptions(it => it.BreakLine(), (block, index) => block is Paragraph && IsTextThatCanBeSplit(block, index) ? [block.Text.Value.Insert(index, "\n")] : null).Must().BeEmpty();

   [XF] public void by_breaking_the_line_inside_the_text_of_a_paragraph_and_deleting_backwards_shows_what_was_shown_before() =>
      Exceptions(it =>
      {
         it.BreakLine();
         it.DeleteCharacterBefore();
      }, (block, index) => block is Paragraph && IsTextThatCanBeSplit(block, index) ? [block.Text.Value] : null).Must().BeEmpty();

   [XF] public void by_starting_a_new_block_inside_text_makes_two_blocks_of_it_and_nothing_else_changes() =>
      Exceptions(it => it.StartNewBlock(), (block, index) => IsTextThatCanBeSplit(block, index) ? [block.Text.Value[..index], block.Text.Value[index..]] : null).Must().BeEmpty();

   [XF] public void by_starting_a_new_block_inside_text_outside_lists_and_deleting_backwards_shows_what_was_shown_before() =>
      Exceptions(it =>
      {
         it.StartNewBlock();
         it.DeleteCharacterBefore();
      }, (block, index) => IsTextThatCanBeSplit(block, index) && block.Containers.Innermost is not ListItem ? [block.Text.Value] : null).Must().BeEmpty();

   [XF] public void and_undoing_it_restores_the_markdown_exactly() =>
      DocumentsInEveryForm.SelectMany(PositionsIn).Where(it => After(editor =>
      {
         editor.Type("x");
         editor.StartNewBlock();
         editor.DeleteCharacterBefore();
         while(editor.Document.UndoStack.CanUndo) editor.Undo();
      }, it.Document, new RenderedPosition(RenderedMarkdown.Of(it.Document).Blocks[it.Block], it.Index).Offset).Markdown != it.Document).Must().BeEmpty();
}
