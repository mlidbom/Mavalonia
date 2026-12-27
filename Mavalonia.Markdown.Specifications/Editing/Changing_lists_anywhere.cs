using AvaloniaEdit.Document;
using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Specifications.Editing;

///<summary>Changes the lists of documents at every block, and at every range of blocks, and requires that each block keeps its text: also the empty ones, which markdown may take for a part of the text above them.</summary>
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
      "a\n\n- [ ] b\n\n  c\n\n  - [ ] \n\n\n\nd"
   ];

   ///<summary>With text that is markup in other containers than its own, and with lines that other blocks take in.</summary>
   //bug: Outdenting changes the text of blocks in these: it makes a numbered item of "- [ ] 1. a", and loses the empty paragraph of "- a\n\n  \n\n  b". See LeavingAContainer.
   static readonly IReadOnlyList<string> DocumentsWithTextThatIsReadOtherwiseElsewhere =
   [
      "a\n     - b\n\n\n\n1.\n\n\n\n    c",
      "- a\n\n  \n\n  b\n- \nc",
      "- [ ] 1. a\n- [x] # b\n  - [ ] - c"
   ];

   static IEnumerable<string> InEveryForm(IEnumerable<string> documents) => documents.SelectMany(it => new[] { it, it.Replace("\n", "\r\n", StringComparison.Ordinal), string.Join('\n', it.Split('\n').Select(line => "> " + line)) });

   static IReadOnlyList<string> TextsOf(RenderedMarkdown rendered) => [..rendered.Blocks.Select(it => it.Text.Value)];

   ///<summary>Where <paramref name="change"/> fails, or changes the text of a block, with each range of blocks selected.</summary>
   static IReadOnlyList<string> Exceptions(Action<RenderedEditor> change, params IEnumerable<string> alsoIn)
   {
      return [..from document in InEveryForm([..Documents, ..alsoIn])
                let blocks = RenderedMarkdown.Of(document).Blocks
                from first in Enumerable.Range(0, blocks.Count)
                from last in Enumerable.Range(first, blocks.Count - first)
                let selected = new TextSelection(RenderedPosition.AtTheStartOf(blocks[first]).Offset, RenderedPosition.AtTheEndOf(blocks[last]).Offset)
                let exception = ExceptionIn(document, selected)
                where exception is not null
                select $"{new MarkdownWithSelection(document, selected)} => {exception}"];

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

   [XF] public void by_outdenting_changes_no_text() => Exceptions(it =>
   {
      if(it.CanOutdent) it.Outdent();
   }).Must().BeEmpty();

   [XF] public void by_indenting_changes_no_text() => Exceptions(it =>
   {
      if(it.CanIndent) it.Indent();
   }).Must().BeEmpty();
}
