using AvaloniaEdit.Document;
using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

///<summary>In a long document, an edit is worked out in the blocks around it, which is quicker. But what is elsewhere in the document can change how those are read.</summary>
public class Editing_a_long_document
{
   ///<summary>What is edited, with too little around it for the edit to be worked out in a part of it.</summary>
   static readonly string[] Documents =
   [
      "- a\n  - b\n    - c\n  - d\n- e", "- a\n\t- b\n\t\t- c\n\n\t\t\td\n\t- e", "1. a\n2. b\n\t1. c\n\t2. \n\n\t```\n\td\n\t```\n3. e", "1. a\n2. b\n   1. c\n3. d", "- a\n    1. b\n      - c\n- d", "* a\n* ---\n\n  \n\n  b\n* c", "- a\n\n---\n\n  b\n\n  c", "- [ ] a\n- [x] b\n  - [ ] c",
      "> a\n>\n> - b\n>   - c\n>\n> d", "a **b (c)** d\\\n*C:\\d\\_e* `f` g", "# a *b*\n\n\n\nc\n\n", "| a | **b** |\n|---|---|\n| c |  |", "```\na\n\nb\n```\n<div>\nc\n</div>", "a\n\n\n\n- b\n\n\n\n  c"
   ];

   static readonly (string Before, string After)[] LongDocuments =
   [
      ("# One\n\nTwo *three*\n\n- four\n  - five\n\n", "\n\nsix\n\n| seven |\n|---|\n| eight |\n\nnine\n"),
      ("[one]: two\n\nthree\n\n---\n\n```\nfour\n```\n\n", "\n\nfive [one]\n\n> six\n\nseven\n\n[eight]: nine\n"),
      ("one\r\n\r\ntwo\r\n\r\nthree\r\n\r\n", "\r\n\r\nfour\r\n\r\nfive\r\n\r\nsix")
   ];

   static readonly (string Name, Action<RenderedEditor> Make)[] Edits =
   [
      ("Backspace", it => it.DeleteCharacterBefore()), ("Delete", it => it.DeleteCharacterAfter()), ("Enter", it => it.StartNewBlock()), ("Shift+Enter", it => it.BreakLine()), ("x", it => it.Type("x")), ("-", it => it.Type("-")), ("Paste", it => it.Paste("- x\n- y")),
      ("Outdent", it => { if(it.CanOutdent) it.Outdent(); }), ("Indent", it => { if(it.CanIndent) it.Indent(); }), ("Bullets", it => it.ToggleList(ListKind.Bulleted)), ("Tasks", it => it.ToggleTaskList())
   ];

   static readonly (string Name, Action<RenderedEditor> Make)[] EditsOfSelections = [("Backspace", it => it.DeleteCharacterBefore()), ("x", it => it.Type("x")), ("Paste", it => it.Paste("x")), ("Bold", it => it.Toggle(TextFormats.Bold)), ("Numbers", it => it.ToggleList(ListKind.Numbered))];

   ///<summary>Where the text, the selection, or a place in the text that an application knows, is another after an edit in a long document than after the same in a short one, or after undoing it.</summary>
   static IReadOnlyList<string> Exceptions(Func<RenderedMarkdown, IEnumerable<TextSelection>> selections, IEnumerable<(string Name, Action<RenderedEditor> Make)> edits) =>
   [
      ..from longDocument in LongDocuments
        let lineBreak = longDocument.Before.Contains('\r', StringComparison.Ordinal) ? "\r\n" : "\n"
        from edited in Documents.Select(it => it.Replace("\n", lineBreak, StringComparison.Ordinal))
        let before = $"before{lineBreak}{lineBreak}"
        let after = $"{lineBreak}{lineBreak}after"
        let document = before + edited + after
        from selection in selections(RenderedMarkdown.Of(document))
        where selection.Start >= before.Length && selection.End <= before.Length + edited.Length
        from edit in edits
        let expected = After(edit.Make, document, selection, ("", ""))
        let actual = After(edit.Make, document, selection, longDocument)
        where actual != expected
        select $"{edit.Name} in {new MarkdownWithSelection(document, selection)}: {actual} rather than {expected}"
   ];

   ///<summary>What comes of <paramref name="document"/> by <paramref name="edit"/>, and by undoing that, with the text of <paramref name="around"/> before and after it, which must stay as it is.</summary>
   static string After(Action<RenderedEditor> edit, string document, TextSelection selection, (string Before, string After) around)
   {
      var start = around.Before.Length;
      using var editor = new RenderedEditor(new TextDocument(around.Before + document + around.After), new TextSelection(start + selection.Anchor, start + selection.Caret));
      editor.Document.UndoStack.ClearAll();
      var places = Enumerable.Range(start, document.Length + 1).Select(editor.Document.CreateAnchor).ToList();

      edit(editor);
      var afterTheEdit = State();
      editor.Undo();
      return $"{afterTheEdit}, and after undoing it {State()}";

      string State()
      {
         editor.Document.Text.Must(it => it.StartsWith(around.Before, StringComparison.Ordinal) && it.EndsWith(around.After, StringComparison.Ordinal));
         return $"{editor.Document.Text[start..^around.After.Length]} with {editor.Selection.Start - start} to {editor.Selection.End - start} selected, and the places {string.Join(' ', places.Select(it => it.IsDeleted ? "-" : $"{it.Offset - start}"))}";
      }
   }

   static IEnumerable<TextSelection> AtTheEdgesOfEachBlock(RenderedMarkdown rendered) =>
      rendered.Blocks.SelectMany(it => new[] { RenderedPosition.AtTheStartOf(it).Offset, RenderedPosition.AtTheEndOf(it).Offset }).Distinct().Select(TextSelection.CaretAt);

   static IEnumerable<TextSelection> FromEachBlockToTheNext(RenderedMarkdown rendered) =>
      rendered.Blocks.Zip(rendered.Blocks.Skip(1)).Select(it => new TextSelection(RenderedPosition.AtTheStartOf(it.First).Offset, RenderedPosition.AtTheEndOf(it.Second).Offset));

   [XF] public void at_either_end_of_a_block_does_the_same_as_in_a_short_one() => Exceptions(AtTheEdgesOfEachBlock, Edits).Must().BeEmpty();
   [XF] public void with_two_blocks_selected_does_the_same_as_in_a_short_one() => Exceptions(FromEachBlockToTheNext, EditsOfSelections).Must().BeEmpty();

   const string Start = "one\n\ntwo\n\nthree\n\nfour\n\n";
   const string End = "\n\nfive\n\nsix\n\nseven\n\neight";

   static string InTheMiddle(string markdown, params Action<RenderedEditor>[] edits) => Of(Start + markdown + End, edits);

   public class that_says_elsewhere_where_a_link_leads : Editing_a_long_document
   {
      const string Definition = "\n\n[a b]: c";

      [XF] public void beside_the_link_leaves_it_one() => InTheMiddle("d ⟦e *f⟧*[a b]" + Definition, Type("x")).Must().Be(Start + "d x‸[a b]" + Definition + End);

      [XF] public void by_typing_the_bracket_that_ends_the_link_makes_it_one()
      {
         using var editor = EditorOf(Start + "d [a b‸" + End + Definition);
         editor.Type("]");
         editor.Rendered.Blocks[4].Text.Chars.Count(it => it.Formatting.Link is not null).Must().Be(3);
      }

      [XF] public void by_pasting_the_link_makes_it_one()
      {
         using var editor = EditorOf(Start + "d ‸" + End + Definition);
         editor.Paste("[a b]");
         editor.Rendered.Blocks[4].Text.Chars.Count(it => it.Formatting.Link is not null).Must().Be(3);
      }

      [XF] public void in_the_definition_changes_where_the_link_leads()
      {
         using var editor = EditorOf("[a b]\n\n" + Start + "[a b]: c‸" + End);
         editor.Type("d");
         editor.Rendered.Blocks[0].Text.Chars[0].Formatting.Link!.Target.Must().Be("cd");
      }
   }

   [XF] public void by_starting_a_new_item_of_a_list_numbers_it_by_all_items_before_it() => Of("1. a\n1. b\n1. c\n1. d\n1. e\n1. f‸\n1. g\n1. h\n1. i\n1. j", it => it.StartNewBlock()).Must().Be("1. a\n1. b\n1. c\n1. d\n1. e\n1. f\n7. ‸\n1. g\n1. h\n1. i\n1. j");
   [XF] public void by_typing_a_fence_makes_code_of_it_and_leaves_the_rest_as_it_is() => InTheMiddle("‸", Type("```")).Must().Be(Start + "```\n‸\n```" + End);

   [XF] public void by_typing_what_starts_HTML_that_has_no_end_shows_the_rest_as_it_is_read_then()
   {
      using var editor = EditorOf(Start + "<!-‸" + End);
      editor.Type("-");
      editor.Rendered.Blocks.Select(it => it.Text.Value).Must().SequenceEqual([.."one two three four".Split(' '), "<!--\n\nfive\n\nsix\n\nseven\n\neight"]);
   }
}
