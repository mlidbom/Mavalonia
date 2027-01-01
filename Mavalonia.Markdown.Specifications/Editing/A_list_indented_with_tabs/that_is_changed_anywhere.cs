using AvaloniaEdit.Document;
using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Specifications.Editing.A_list_indented_with_tabs;

///<summary>Makes every edit at either end of each block in lists that are indented with tabs, and the same edits in the same lists with spaces in place of the tabs.</summary>
public class that_is_changed_anywhere
{
   static readonly string[] Documents =
   [
      "- a\n\t- b\n\t- c",
      "- a\n\t- b\n\t\t- c\n\n\t\t\td\n\t- e\n\t\t1. f\n\t\t\t- g\n- h\n\t- i",
      "1. a\n\t1. b\n\n\t\tc\n\t\t- d\n\t2. \n\t3. e\n2. f",
      "- a\n\t- \n\t- b\n\t\t- \n- c\n- ",
      "- [ ] a\n\t- [x] b\n\t- [ ] \n\t\t- c",
      "-\ta\n\n\tb\n\t- c\n-\td",
      "a\n\n- b\n\tc\n\t- d\n\n\t\te\n\t\tf\n\ng",
      "- a\n\n\t```\n\tb\n\t  c\n\t```\n\t- d\n\n\t\t```\n\t\te\n\t\t```",
      "- a\n\t- b\n\n\t\t| A | B |\n\t\t|---|---|\n\t\t| 1 | 2 |\n\t- c",
      "- a\n\n\t> b\n\t> c\n\t- d\n\n\t\t---\n\n\t\te",
      "- a\n  - b\n\t- c\n\t  - d\n- e\n\t- f",
      "- a\n\t-\t- - b\n\t-\t---c",
      "- a\n\t-\t[ ] ---\n\t-\tb"
   ];

   static readonly (string Name, Action<RenderedEditor> Make)[] Edits =
   [
      ("Backspace", it => it.DeleteCharacterBefore()), ("Delete", it => it.DeleteCharacterAfter()), ("Enter", it => it.StartNewBlock()), ("Shift+Enter", it => it.BreakLine()),
      ("Enter, x", it => { it.StartNewBlock(); it.Type("x"); }), ("Enter, Enter", it => { it.StartNewBlock(); it.StartNewBlock(); }),
      ("Indent", it => { if(it.CanIndent) it.Indent(); }), ("Outdent", it => { if(it.CanOutdent) it.Outdent(); }),
      ("Bullets", it => it.ToggleList(ListKind.Bulleted)), ("Numbers", it => it.ToggleList(ListKind.Numbered)), ("Tasks", it => it.ToggleTaskList()),
      ("x", it => it.Type("x")), ("Paste text", it => it.Paste("x\ny")), ("Paste list", it => it.Paste("- x\n\t- y")), ("Paste code", it => it.Paste("```\nx\n```")), ("Quote", it => it.Quote("x\n\ny")), ("Table", it => it.AddTable(2, 2)),
      ("Insert row", it => { if(it.CaretPosition.Block is TableCell { Table: var table }) it.Tables.InsertRows(table, 1); }), ("Delete table", it => { if(it.CaretPosition.Block is TableCell { Table: var table }) it.Tables.Delete(table); })
   ];

   static readonly bool[] EndsOfABlock = [false, true];

   static IEnumerable<string> InEveryForm(IEnumerable<string> documents) => documents.SelectMany(it => new[] { it, it.Replace("\n", "\r\n", StringComparison.Ordinal), string.Join('\n', it.Split('\n').Select(line => line.Length == 0 ? ">" : "> " + line)) });

   ///<summary>Each list after each edit at each place, and the same with spaces. They're the same for every fact here.</summary>
   static readonly Lazy<IReadOnlyList<(string Edit, Edited WithTabs, Edited WithSpaces)>> EditedLists = new(() =>
   [
      ..from document in InEveryForm(Documents)
        from number in Enumerable.Range(0, RenderedMarkdown.Of(document).Blocks.Count)
        from isAtTheEnd in EndsOfABlock
        from edit in Edits
        select (edit.Name, new Edited(document, number, isAtTheEnd, edit.Make), new Edited(ExpandedTabs.In(document), number, isAtTheEnd, edit.Make))
   ]);

   ///<summary>What <paramref name="getException"/> returns of each, as far as that isn't null.</summary>
   static IReadOnlyList<string> Exceptions(Func<Edited, Edited, string?> getException) =>
   [
      ..from edited in EditedLists.Value
        let exception = getException(edited.WithTabs, edited.WithSpaces)
        where exception is not null
        select $"{edited.Edit} in {edited.WithTabs.Before} => {edited.WithTabs.Markdown}: {exception}"
   ];

   static string? Difference(string actual, string expected) => actual == expected ? null : $"{actual} rather than {expected}";

   [XF] public void shows_the_same_as_with_spaces() => Exceptions((tabs, spaces) => Difference(tabs.Shown, spaces.Shown)).Must().BeEmpty();
   [XF] public void has_the_caret_where_it_is_with_spaces() => Exceptions((tabs, spaces) => Difference(tabs.Caret, spaces.Caret)).Must().BeEmpty();
   [XF] public void has_what_is_attached_to_its_text_where_it_is_with_spaces() => Exceptions((tabs, spaces) => Difference(tabs.Places, spaces.Places)).Must().BeEmpty();
   [XF] public void is_what_it_was_once_that_is_undone() => Exceptions((tabs, _) => Difference(tabs.MarkdownUndone, tabs.MarkdownBefore)).Must().BeEmpty();
   [XF] public void has_what_is_attached_to_its_text_where_it_is_with_spaces_once_that_is_undone() => Exceptions((tabs, spaces) => Difference(tabs.PlacesUndone, spaces.PlacesUndone)).Must().BeEmpty();
   [XF] public void has_its_tabs_on_each_line_that_is_as_far_in_as_it_was() => Exceptions((tabs, _) => tabs.LineWrittenAnew).Must().BeEmpty();

   ///<summary>A document after an edit, and after that is undone.</summary>
   sealed class Edited
   {
      internal Edited(string document, int blockNumber, bool isAtTheEnd, Action<RenderedEditor> edit)
      {
         var rendered = RenderedMarkdown.Of(document);
         var block = rendered.Blocks[blockNumber];
         var caret = (isAtTheEnd ? RenderedPosition.AtTheEndOf(block) : RenderedPosition.AtTheStartOf(block)).Offset;
         using var editor = new RenderedEditor(new TextDocument(document), TextSelection.CaretAt(caret));
         editor.Document.UndoStack.ClearAll();
         var places = rendered.Blocks.SelectMany(it => Enumerable.Range(0, it.Text.Length).Select(index => new RenderedPosition(it, index + 1).Offset)).Select(editor.Document.CreateAnchor).ToList();

         MarkdownBefore = document;
         Before = new MarkdownWithSelection(document, editor.Selection).ToString();
         edit(editor);
         Markdown = editor.Document.Text;
         Shown = string.Join(", ", ExpandedTabs.Describe(editor.Rendered));
         Caret = Describe(editor.Rendered, editor.Selection.Caret);
         Places = DescribePlaces();

         while(editor.Document.UndoStack.CanUndo) editor.Undo();
         MarkdownUndone = editor.Document.Text;
         PlacesUndone = DescribePlaces();

         string DescribePlaces() => string.Join(' ', places.Select(it => it.IsDeleted ? "deleted" : Describe(editor.Rendered, it.Offset)));
      }

      internal string MarkdownBefore { get; }
      internal string Before { get; }
      internal string Markdown { get; }
      internal string Shown { get; }
      internal string Caret { get; }

      ///<summary>Where each char of the text before the edit ends after it, such as the end of a link that the application shows there.</summary>
      internal string Places { get; }

      internal string MarkdownUndone { get; }
      internal string PlacesUndone { get; }

      ///<summary>One that is the same with spaces as one before the edit, but not with its tabs. Null when there is none.</summary>
      internal string? LineWrittenAnew
      {
         get
         {
            var linesBefore = MarkdownBefore.Split('\n').ToLookup(ExpandedTabs.In);
            return Markdown.Split('\n').FirstOrDefault(it => linesBefore.Contains(ExpandedTabs.In(it)) && !linesBefore[ExpandedTabs.In(it)].Contains(it));
         }
      }

      static string Describe(RenderedMarkdown rendered, int offset)
      {
         var number = Math.Max(0, rendered.Blocks.Count(it => it.Text.Source.Start <= offset) - 1);
         return $"{number}:{rendered.Blocks[number].Text.IndexAt(offset)}";
      }
   }
}
