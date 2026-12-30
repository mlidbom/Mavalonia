using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;
using Mavalonia.Markdown.Specifications;

namespace Mavalonia.Markdown.Controls.Specifications.Objects_in_the_editor;

///<summary>Does the same edit at every position of documents with objects, and tells where what is shown changes otherwise than the edit says: so each object is to stay the object that it is.</summary>
class EditsAnywhere
{
   readonly ViewWithObjects _view;
   readonly IReadOnlyList<string> _documents;

   internal EditsAnywhere(ViewWithObjects view, IReadOnlyList<string> documents)
   {
      _view = view;
      _documents = documents;
   }

   RenderedEditor Open(string document, TextSelection selection) => _view.Open(new MarkdownWithSelection(document, selection));

   ///<summary>Where the edit does something else than what <paramref name="expected"/> says of the text of the block and the index in it, or changes which objects there are. Null where it isn't to be done.</summary>
   internal IReadOnlyList<string> Exceptions(Action<RenderedEditor> edit, Func<RenderedBlock, string, int, IReadOnlyList<string>?> expected)
   {
      return [.._documents.SelectMany(ExceptionsIn)];

      IEnumerable<string> ExceptionsIn(string document)
      {
         var before = Open(document, TextSelection.CaretAt(0)).Rendered;
         var textsBefore = before.TextsWithObjects;
         foreach(var (number, block) in before.Blocks.Index().Where(it => it.Item is not SourceBlock))
            for(var index = 0; index <= block.Text.Length; index++)
            {
               if(expected(block, textsBefore[number], index) is not {} texts) continue;

               var caret = new RenderedPosition(block, index).Offset;
               var editor = Open(document, TextSelection.CaretAt(caret));
               edit(editor);

               IReadOnlyList<string> all = [..textsBefore.Take(number), ..texts, ..textsBefore.Skip(number + 1)];
               if(!all.SequenceEqual(editor.Rendered.TextsWithObjects)) yield return $"{document.Insert(caret, "‸")} => {ViewWithObjects.Described(editor)}, which shows {string.Join(" ¶ ", editor.Rendered.TextsWithObjects)}";
            }
      }
   }

   internal static bool CanBeSplit(RenderedBlock block, int index) => block is Paragraph or Heading && index > 0 && index < block.Text.Length && !block.Text.Chars[index - 1].IsWhiteSpace && !block.Text.Chars[index].IsWhiteSpace;

   ///<summary>In code, what is pasted is shown as it's written.</summary>
   internal static bool IsBesideCode(RenderedBlock block, int index) => block.Text.Chars.Skip(index - 1).Take(index == 0 ? 1 : 2).Any(it => it.Formatting.Has(TextFormats.Code));

   ///<summary>Markdown shows no space at the start of a line, nor at the end of a cell.</summary>
   internal static string AsShown(RenderedBlock block, string text)
   {
      var lines = string.Join('\n', text.Split('\n').Select(it => it.TrimStart(' ')));
      return block is TableCell ? lines.TrimEnd(' ') : lines;
   }

   ///<summary>Where formatting a part of the text changes more than how it's formatted.</summary>
   internal IReadOnlyList<string> ExceptionsToFormatting()
   {
      return
      [
         ..from document in _documents
           from block in Open(document, TextSelection.CaretAt(0)).Rendered.Blocks
           from start in Enumerable.Range(0, block.Text.Length)
           from end in Enumerable.Range(start + 1, block.Text.Length - start)
           from format in new[] { TextFormats.Bold, TextFormats.Italic, TextFormats.Code, TextFormats.Strikethrough }
           let exception = ExceptionTo(document, new TextSelection(new RenderedPosition(block, start).Offset, new RenderedPosition(block, end).Offset), format)
           where exception is not null
           select exception
      ];

      string? ExceptionTo(string document, TextSelection selected, TextFormats format)
      {
         var editor = Open(document, selected);
         var before = editor.Rendered.TextsWithObjects;
         editor.Toggle(format);
         return before.SequenceEqual(editor.Rendered.TextsWithObjects) ? null : $"{format} of {new MarkdownWithSelection(document, selected)} => {editor.Document.Text}";
      }
   }

   ///<summary>Where undoing several edits leaves other markdown than there was.</summary>
   internal IReadOnlyList<string> ExceptionsToUndoing() =>
   [
      .._documents.SelectMany(document => Enumerable.Range(0, document.Length + 1).Select(caret =>
      {
         var editor = Open(document, TextSelection.CaretAt(caret));
         editor.Type("x");
         editor.StartNewBlock();
         editor.DeleteCharacterBefore();
         editor.DeleteWordBefore();
         while(editor.Document.UndoStack.CanUndo) editor.Undo();
         return editor.Document.Text == document ? null : $"{document.Insert(caret, "‸")} => {editor.Document.Text}";
      }).OfType<string>())
   ];
}
