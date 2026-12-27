using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;
using Mavalonia.Markdown.Specifications;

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

   readonly ViewWithLoadedImages _view = new();

   static IReadOnlyList<string> TextsOf(RenderedMarkdown rendered) => [..rendered.Blocks.Select(it => EditorWithImages.WithImagesAsSaid(it.Text.Value))];

   ///<summary>Where the edit does something else than what <paramref name="expected"/> says of the text of the block and the index in it, or changes which images there are. Null where it isn't to be done.</summary>
   IReadOnlyList<string> Exceptions(Action<RenderedEditor> edit, Func<RenderedBlock, string, int, IReadOnlyList<string>?> expected)
   {
      return [..Documents.SelectMany(ExceptionsIn)];

      IEnumerable<string> ExceptionsIn(string document)
      {
         var before = _view.Open(new MarkdownWithSelection(document, TextSelection.CaretAt(0))).Rendered;
         foreach(var (number, block) in before.Blocks.Index().Where(it => it.Item is not SourceBlock))
            for(var index = 0; index <= block.Text.Length; index++)
            {
               if(expected(block, TextsOf(before)[number], index) is not {} texts) continue;

               var caret = new RenderedPosition(block, index).Offset;
               var editor = _view.Open(new MarkdownWithSelection(document, TextSelection.CaretAt(caret)));
               edit(editor);

               IReadOnlyList<string> all = [..TextsOf(before).Take(number), ..texts, ..TextsOf(before).Skip(number + 1)];
               if(!all.SequenceEqual(TextsOf(editor.Rendered))) yield return $"{document.Insert(caret, "‸")} => {ViewWithLoadedImages.Described(editor)}, which shows {string.Join(" ¶ ", TextsOf(editor.Rendered))}";
            }
      }
   }

   static bool CanBeSplit(RenderedBlock block, int index) => block is Paragraph or Heading && index > 0 && index < block.Text.Length && !block.Text.Chars[index - 1].IsWhiteSpace && !block.Text.Chars[index].IsWhiteSpace;

   ///<summary>In code, what is pasted is shown as it's written.</summary>
   static bool IsBesideCode(RenderedBlock block, int index) => block.Text.Chars.Skip(index - 1).Take(index == 0 ? 1 : 2).Any(it => it.Formatting.Has(TextFormats.Code));

   ///<summary>Markdown shows no space at the start of a line, nor at the end of a cell.</summary>
   static string AsShown(RenderedBlock block, string text)
   {
      var lines = string.Join('\n', text.Split('\n').Select(it => it.TrimStart(' ')));
      return block is TableCell ? lines.TrimEnd(' ') : lines;
   }

   [XFOnUIThread] public void by_typing_a_letter_shows_it_there() => Exceptions(it => it.Type("x"), (_, text, index) => [text.Insert(index, "x")]).Must().BeEmpty();
   [XFOnUIThread] public void by_typing_a_backslash_beside_an_image_shows_it_there() => Exceptions(it => it.Type("\\"), (_, text, index) => index < text.Length && text[index..].StartsWith(EditorWithImages.Image, StringComparison.Ordinal) ? [text.Insert(index, "\\")] : null).Must().BeEmpty();
   [XFOnUIThread] public void by_pasting_a_word_shows_it_there() => Exceptions(it => it.Paste("xy"), (_, text, index) => [text.Insert(index, "xy")]).Must().BeEmpty();
   [XFOnUIThread] public void by_pasting_an_image_shows_it_there() => Exceptions(it => it.Paste("![x|y](j.png)"), (block, text, index) => IsBesideCode(block, index) ? null : [text.Insert(index, EditorWithImages.Image)]).Must().BeEmpty();
   [XFOnUIThread] public void by_deleting_the_character_before_the_caret_takes_that_away() => Exceptions(it => it.DeleteCharacterBefore(), (block, text, index) => index == 0 ? null : [AsShown(block, text.Remove(index - 1, 1))]).Must().BeEmpty();
   [XFOnUIThread] public void by_deleting_the_character_after_the_caret_takes_that_away() => Exceptions(it => it.DeleteCharacterAfter(), (block, text, index) => index == text.Length ? null : [AsShown(block, text.Remove(index, 1))]).Must().BeEmpty();
   [XFOnUIThread] public void by_breaking_the_line_shows_a_line_break_there() => Exceptions(it => it.BreakLine(), (block, text, index) => block is Paragraph && CanBeSplit(block, index) ? [text.Insert(index, "\n")] : null).Must().BeEmpty();
   [XFOnUIThread] public void by_starting_a_new_block_makes_two_blocks_of_the_text() => Exceptions(it => it.StartNewBlock(), (block, text, index) => CanBeSplit(block, index) ? [text[..index], text[index..]] : null).Must().BeEmpty();

   [XFOnUIThread] public void by_starting_a_new_block_and_deleting_backwards_shows_what_was_shown_before() =>
      Exceptions(it =>
      {
         it.StartNewBlock();
         it.DeleteCharacterBefore();
      }, (block, text, index) => CanBeSplit(block, index) ? [text] : null).Must().BeEmpty();

   [XFOnUIThread] public void by_formatting_any_of_the_text_changes_nothing_but_how_it_is_formatted()
   {
      Documents.SelectMany(ExceptionsIn).Must().BeEmpty();

      IEnumerable<string> ExceptionsIn(string document) =>
         from block in _view.Open(new MarkdownWithSelection(document, TextSelection.CaretAt(0))).Rendered.Blocks
         from start in Enumerable.Range(0, block.Text.Length)
         from end in Enumerable.Range(start + 1, block.Text.Length - start)
         from format in new[] { TextFormats.Bold, TextFormats.Italic, TextFormats.Code, TextFormats.Strikethrough }
         let exception = ExceptionTo(document, new TextSelection(new RenderedPosition(block, start).Offset, new RenderedPosition(block, end).Offset), format)
         where exception is not null
         select exception;

      string? ExceptionTo(string document, TextSelection selected, TextFormats format)
      {
         var editor = _view.Open(new MarkdownWithSelection(document, selected));
         var before = TextsOf(editor.Rendered);
         editor.Toggle(format);
         return before.SequenceEqual(TextsOf(editor.Rendered)) ? null : $"{format} of {new MarkdownWithSelection(document, selected)} => {editor.Document.Text}";
      }
   }

   [XFOnUIThread] public void and_undoing_it_restores_the_markdown_exactly() =>
      Documents.SelectMany(document => Enumerable.Range(0, document.Length + 1).Select(caret =>
      {
         var editor = _view.Open(new MarkdownWithSelection(document, TextSelection.CaretAt(caret)));
         editor.Type("x");
         editor.StartNewBlock();
         editor.DeleteCharacterBefore();
         editor.DeleteWordBefore();
         while(editor.Document.UndoStack.CanUndo) editor.Undo();
         return editor.Document.Text == document ? null : $"{document.Insert(caret, "‸")} => {editor.Document.Text}";
      }).OfType<string>()).Must().BeEmpty();
}
