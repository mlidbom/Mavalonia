using AvaloniaEdit.Document;
using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Specifications.Editing;

///<summary>
/// Changes the lists of documents at every block, and at every range of blocks, and requires that each block keeps its text: also the empty ones, which markdown may take for a part of the text above them.<br/>
/// A <see cref="TextSegment"/> over a word stays on it, also as the change is undone and redone.
///</summary>
public class Changing_lists_anywhere
{
   static readonly IReadOnlyList<string> Documents =
   [
      "- a\n  - b\n  - ",
      "- a\n  - b\n  - \n  - c",
      "- a\n  - \n  - b\n  - \n- c\n- ",
      "- \n  - a\n  - ",
      "1. a\n   1. b\n   2. \n   3. c\n2. ",
      "- a\n  - b\n    - c\n    - \n    - \n  - d\n  - ",
      "- a\n  1. b\n  2. \n- c\n  * d\n  * ",
      "a\n\n- b\n  - c\n  - \n\nd\n\n\n\ne",
      "- a\n\n  b\n\n  - c\n  - \n\n  d",
      "- [ ] a\n  - [x] b\n  - [ ] ",
      "- [ ] a\n- [ ] \n  1. [x] b\n  2. [ ] \n- c\n  - [ ] d\n  - ",
      "a\n\n- [ ] b\n\n  c\n\n  - [ ] \n\n\n\nd",
      "- `\n  a\n  `\n- b\n      - c\n  - [d](\n    e)\n\n`\nf\n` [g](\nh)",
      "- [a\n  ](b)\n  - [c\\\n    ](d)\n- e [f\n](g)\n\n[h\n](i)",
      "- a\n\t- b\n\t\t- c\n\n\t\t\td\n\t- e\n\t\t1. f\n\t\t\t- g\n- h\n\t- i",
      "1. a\n\t1. b\n\n\t\tc\n\t\t- d\n  - e\n\t- f\n\t  - g"
   ];

   ///<summary>With lists that are as far in as they are only for the item before them: without that, they would be too far in.</summary>
   static readonly IReadOnlyList<string> DocumentsWithListsThatAreFurtherInThanTheItemBefore =
   [
      "- a\n    1. b\n      - c\n- d",
      "1. a\n  1. b\n    1. c\n      - d\n1. e",
      "1. a\n  - b\n  1. c\n    - d\n      - e",
      "- a\n   - b\n      1. c\n        - d\n   1. e\n     - f",
      "- a\n\t1. b\n\t  - c\n\t\t- d",
      "   - a\n- b\n\t- c\n   1. d\n1. e\n\t- f"
   ];

   ///<summary>With text that is markup in other containers than its own, and with lines that other blocks take in.</summary>
   //bug: Outdenting changes the text of blocks in these: it makes a numbered item of "- [ ] 1. a", and loses the empty paragraph of "- a\n\n  \n\n  b". See LeavingAContainer.
   static readonly IReadOnlyList<string> DocumentsWithTextThatIsReadOtherwiseElsewhere =
   [
      "a\n     - b\n\n\n\n1.\n\n\n\n    c",
      "- a\n\n  \n\n  b\n- \nc",
      "- [ ] 1. a\n- [x] # b\n  - [ ] - c"
   ];

   ///<summary>With paragraphs of several lines, each of which gets another prefix, and with formatted text.</summary>
   static readonly IReadOnlyList<string> DocumentsWithParagraphsOfSeveralLines =
   [
      "one\\\ntwo\nthree three\n\nfour\n   five",
      "- one\n  two\n\n  three\nfour\n- # five\n  1. six\n     seven",
      "- [ ] **one\n  two** three\n- [x] `four\n  five`\n\n  six\\\n  seven\n",
      "1. one\n   > two\n   > three\n2. four\n   ```\n   five\n\n     six\n   ```\n3. seven",
      "one\n     - two\n\n- [ ] 1. three\n        four"
   ];

   ///<summary>With a table that starts on the last line of the text before it.</summary>
   const string DocumentWithATableOnTheLastLineOfAnItem = "- a\n    1. b\n            |  |\n             |---|\n             | 1 |\t\\";

   static IEnumerable<string> InEveryForm(IEnumerable<string> documents) => documents.SelectMany(it => new[] { it, it.Replace("\n", "\r\n", StringComparison.Ordinal), string.Join('\n', it.Split('\n').Select(line => "> " + line)) });

   static IReadOnlyList<string> TextsOf(RenderedMarkdown rendered) => [..rendered.Blocks.Select(it => it.Text.Value)];

   ///<summary>Where <paramref name="change"/> fails, or changes the text of a block, with each range of blocks selected.</summary>
   static IReadOnlyList<string> Exceptions(Action<RenderedEditor> change, params IEnumerable<string> alsoIn)
   {
      return ExceptionsInEachRangeOfBlocks([..Documents, ..alsoIn], ExceptionIn);

      string? ExceptionIn(string document, TextSelection selected)
      {
         using var editor = new RenderedEditor(new TextDocument(document), selected);
         var before = TextsOf(editor.Rendered);
         try
         {
            change(editor);
         }
         catch(ArgumentOutOfRangeException exception) // The specification tells of each selection that fails.
         {
            return exception.GetType().Name;
         }

         return before.SequenceEqual(TextsOf(editor.Rendered)) ? null : editor.Document.Text;
      }
   }

   ///<summary>Where the Backspace key before the text of a list item does anything else than to take the item's marker away: changes any text, or how many containers any other block is in.<br/>
   /// What is in the item can go one list further out with it.</summary>
   ///<remarks>Right under text, the marker of an empty item is a part of that text, and no item. Without what comes after it, it becomes one, so that is left out.</remarks>
   static IReadOnlyList<string> ExceptionsRemovingEachItem(IEnumerable<string> documents)
   {
      return [..InEveryForm(documents).SelectMany(ExceptionsIn)];

      static IEnumerable<string> ExceptionsIn(string document)
      {
         var before = RenderedMarkdown.Of(document);
         foreach(var (number, block) in before.Blocks.Index().Skip(1).Where(it => StartsAnItem(it.Item, previous: before.Blocks[it.Index - 1])))
         {
            var start = RenderedPosition.AtTheStartOf(block).Offset;
            using var editor = new RenderedEditor(new TextDocument(document), TextSelection.CaretAt(start));
            editor.DeleteCharacterBefore();

            var others = before.Blocks.Where(it => it != block).ToList();
            var othersAfterwards = editor.Rendered.Blocks.Count == before.Blocks.Count ? [..editor.Rendered.Blocks.Where((_, index) => index != number)] : editor.Rendered.Blocks;
            var isRight = string.Concat(TextsOf(editor.Rendered)) == string.Concat(TextsOf(before))
                       && others.Count == othersAfterwards.Count
                       && others.Zip(othersAfterwards).All(it => CountOfContainersLeft(it.First, it.Second) is var count && (count == 0 || (count == 1 && it.First.IsInside(block.Containers.Innermost!))));
            if(!isRight) yield return $"{document.Insert(start, "‸")} => {editor.Document.Text}";
         }
      }

      static bool StartsAnItem(RenderedBlock block, RenderedBlock previous) => block.Containers.Innermost is ListItem item && !previous.IsInside(item) && !previous.Text.Value.EndsWith("\n- ", StringComparison.Ordinal);
      static int CountOfContainersLeft(RenderedBlock before, RenderedBlock afterwards) => before.Containers.OutermostFirst.Count - afterwards.Containers.OutermostFirst.Count;
   }

   [XF] public void by_deleting_the_marker_of_an_item_changes_no_text_and_leaves_all_other_blocks_as_deep_as_they_were() => ExceptionsRemovingEachItem([..Documents, ..DocumentsWithListsThatAreFurtherInThanTheItemBefore]).Must().BeEmpty();

   ///<summary>Where <paramref name="exceptionIn"/> tells of any, in <paramref name="documents"/> with each range of blocks selected.</summary>
   static IReadOnlyList<string> ExceptionsInEachRangeOfBlocks(IEnumerable<string> documents, Func<string, TextSelection, string?> exceptionIn) =>
   [
      ..from document in InEveryForm(documents)
        let blocks = RenderedMarkdown.Of(document).Blocks
        from first in Enumerable.Range(0, blocks.Count)
        from last in Enumerable.Range(first, blocks.Count - first)
        let selected = new TextSelection(RenderedPosition.AtTheStartOf(blocks[first]).Offset, RenderedPosition.AtTheEndOf(blocks[last]).Offset)
        let exception = exceptionIn(document, selected)
        where exception is not null
        select $"{new MarkdownWithSelection(document, selected)} => {exception}"
   ];

   ///<summary>Where a <see cref="TextSegment"/> over a word isn't on it after <paramref name="change"/>, or after that is undone, or redone, with each range of blocks selected.</summary>
   static IReadOnlyList<string> FindLostWords(Action<RenderedEditor> change)
   {
      return ExceptionsInEachRangeOfBlocks([..Documents, ..DocumentsWithTextThatIsReadOtherwiseElsewhere, ..DocumentsWithParagraphsOfSeveralLines], ExceptionIn);

      string? ExceptionIn(string document, TextSelection selected)
      {
         using var editor = new RenderedEditor(new TextDocument(document), selected);
         editor.Document.UndoStack.ClearAll();
         var segments = new SegmentsOverWords(editor.Document);

         return ExceptionAfter("the change", change) ?? ExceptionAfter("undo", it => it.Undo()) ?? ExceptionAfter("redo", it => it.Redo());

         string? ExceptionAfter(string description, Action<RenderedEditor> edit)
         {
            edit(editor);
            return segments.LostWords is { Count: > 0 } lost ? $"{editor.Document.Text}, after {description} without a segment over {string.Join(", ", lost)}" : null;
         }
      }
   }

   [XF] public void by_toggling_a_bulleted_list_leaves_segments_on_their_words() => FindLostWords(it => it.ToggleList(ListKind.Bulleted)).Must().BeEmpty();
   [XF] public void by_toggling_a_numbered_list_leaves_segments_on_their_words() => FindLostWords(it => it.ToggleList(ListKind.Numbered)).Must().BeEmpty();
   [XF] public void by_toggling_a_task_list_leaves_segments_on_their_words() => FindLostWords(it => it.ToggleTaskList()).Must().BeEmpty();
   [XF] public void by_outdenting_leaves_segments_on_their_words() => FindLostWords(OutdentIfPossible).Must().BeEmpty();
   [XF] public void by_indenting_leaves_segments_on_their_words() => FindLostWords(IndentIfPossible).Must().BeEmpty();

   static void OutdentIfPossible(RenderedEditor editor)
   {
      if(editor.CanOutdent) editor.Outdent();
   }

   static void IndentIfPossible(RenderedEditor editor)
   {
      if(editor.CanIndent) editor.Indent();
   }

   [XF] public void by_toggling_a_bulleted_list_changes_no_text() => Exceptions(it => it.ToggleList(ListKind.Bulleted), alsoIn: DocumentsWithTextThatIsReadOtherwiseElsewhere).Must().BeEmpty();
   [XF] public void by_toggling_a_numbered_list_changes_no_text() => Exceptions(it => it.ToggleList(ListKind.Numbered), alsoIn: DocumentsWithTextThatIsReadOtherwiseElsewhere).Must().BeEmpty();
   [XF] public void by_toggling_a_bulleted_list_twice_changes_no_text() => Exceptions(it =>
   {
      it.ToggleList(ListKind.Bulleted);
      it.ToggleList(ListKind.Bulleted);
   }, alsoIn: DocumentsWithTextThatIsReadOtherwiseElsewhere).Must().BeEmpty();

   [XF] public void by_toggling_a_task_list_changes_no_text() => Exceptions(it => it.ToggleTaskList(), alsoIn: DocumentsWithTextThatIsReadOtherwiseElsewhere).Must().BeEmpty();
   [XF] public void by_toggling_a_task_list_twice_changes_no_text() => Exceptions(it =>
   {
      it.ToggleTaskList();
      it.ToggleTaskList();
   }, alsoIn: DocumentsWithTextThatIsReadOtherwiseElsewhere).Must().BeEmpty();

   [XF] public void by_outdenting_changes_no_text() => Exceptions(OutdentIfPossible, alsoIn: [..DocumentsWithListsThatAreFurtherInThanTheItemBefore, DocumentWithATableOnTheLastLineOfAnItem]).Must().BeEmpty();
   [XF] public void by_indenting_changes_no_text() => Exceptions(IndentIfPossible).Must().BeEmpty();
}
