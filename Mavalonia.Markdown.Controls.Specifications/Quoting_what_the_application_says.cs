using Avalonia;
using Avalonia.Input;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.Markdown.Controls.Specifications;

public class Quoting_what_the_application_says
{
   static EditorInAWindow Quote(string into, bool inTheSource = false)
   {
      var editor = new EditorInAWindow(into) { Editor = { ShowsSource = inTheSource } };
      editor.Editor.Quote("**x**");
      return editor;
   }

   [XFOnUIThread] public void adds_the_quote_and_puts_the_caret_after_it() => Quote("a‸").Markdown.Must().Be("a\n\n> **x**\n\n‸");
   [XFOnUIThread] public void and_then_typing_writes_after_the_quote() => Quote("‸").Type("y").Markdown.Must().Be("> **x**\n\ny‸");
   [XFOnUIThread] public void is_undone_at_once() => Quote("a‸").Press(PhysicalKey.Z, RawInputModifiers.Control).Markdown.Must().Be("a‸");
   [XFOnUIThread] public void in_the_source_view_puts_the_caret_after_it_there() => Quote("a‸", inTheSource: true).Markdown.Must().Be("a\n\n> **x**\n\n‸");

   [XFOnUIThread] public void then_pressing_Enter_and_typing_shows_the_same_gap_as_reopening_the_markdown()
   {
      var live = Quote("a‸").Press(PhysicalKey.Enter).Type("b");
      var whileWriting = GetCaretRectanglesAtBlockStarts(live);
      var reopened = new EditorInAWindow(new TextDocument(live.Editor.Document.Text));
      whileWriting.Must().SequenceEqual(GetCaretRectanglesAtBlockStarts(reopened));
   }

   static IReadOnlyList<Rect> GetCaretRectanglesAtBlockStarts(EditorInAWindow editor) =>
      [..editor.RenderedView.Editor!.Rendered.Blocks.Select(it =>
      {
         editor.Editor.Selection = TextSelection.CaretAt(it.Text.Source.Start);
         return editor.Editor.CaretRectangle;
      })];

   [XFOnUIThread] public void into_an_editor_that_is_not_shown_adds_the_quote_and_puts_the_caret_after_it()
   {
      var editor = new MarkdownEditor { Document = new TextDocument("a") };
      editor.Quote("x");
      new { editor.Document.Text, editor.Selection }.Must().Satisfy(it => it.Text == "a\n\n> x\n\n" && it.Selection == TextSelection.CaretAt(it.Text.Length));
   }
}
