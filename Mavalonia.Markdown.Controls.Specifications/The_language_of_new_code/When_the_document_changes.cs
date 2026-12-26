using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using static Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code.EditorThatAsksForALanguage;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

///<summary>The language is said by the fence that was typed, wherever that is by then, or by none.</summary>
public class When_the_document_changes
{
   readonly EditorThatAsksForALanguage _editor = AfterAFence("one\n\n```\ntwo\n```\n\n‸").Type("cs");

   TextDocument Document => _editor.Editor.Document;

   int OffsetOfTheFence => Document.Text.LastIndexOf("```\n\n```", StringComparison.Ordinal);

   ///<summary>What another editor of the document does, such as one in another window.</summary>
   EditorThatAsksForALanguage InAnotherEditor(Action<TextDocument> edit)
   {
      edit(Document);
      HeadlessWindow.DoWhatIsPending();
      return _editor;
   }

   [XFOnUIThread] public void before_the_code_the_fence_is_found_where_it_is_then() =>
      InAnotherEditor(it => it.Insert(0, "zero\n\n")).PressEnter().Type("x").Markdown.Must().Be("zero\n\none\n\n```\ntwo\n```\n\n```csharp\nx‸\n```");

   [XFOnUIThread] public void before_the_code_the_box_moves_with_it()
   {
      var before = _editor.Bounds;
      InAnotherEditor(it => it.Insert(0, "zero\n\n")).Bounds.Must().Satisfy(it => it.Top > before.Top + 20 && Math.Abs(it.Left - before.Left) < 1);
   }

   [XFOnUIThread] public void in_the_code_it_stays_there() =>
      InAnotherEditor(it => it.Insert(OffsetOfTheFence + 4, "three")).PressEnter().Markdown.Must().Be("one\n\n```\ntwo\n```\n\n```csharp\n‸three\n```");

   [XFOnUIThread] public void so_that_the_fence_is_gone_the_box_closes_and_writes_nothing() =>
      InAnotherEditor(it => it.Remove(OffsetOfTheFence, 8)).Must().Satisfy(it => !it.IsAsking && it.Editor.IsKeyboardFocusWithin && it.Editor.Document.Text == "one\n\n```\ntwo\n```\n\n");

   [XFOnUIThread] public void so_that_the_fence_says_a_language_the_box_closes_and_writes_nothing() =>
      InAnotherEditor(it => it.Insert(OffsetOfTheFence + 3, "go")).Must().Satisfy(it => !it.IsAsking && it.Editor.Document.Text == "one\n\n```\ntwo\n```\n\n```go\n\n```");

   [XFOnUIThread] public void as_a_whole_the_box_closes_and_writes_nothing() =>
      InAnotherEditor(it => it.Text = "```\n\n```").Must().Satisfy(it => !it.IsAsking && it.Editor.Document.Text == "```\n\n```");

   [XFOnUIThread] public void to_another_the_box_closes_and_writes_nothing()
   {
      var before = Document;
      _editor.Editor.Document = new TextDocument("```\n\n```");
      HeadlessWindow.DoWhatIsPending();
      (_editor.IsAsking, _editor.Editor.IsKeyboardFocusWithin, _editor.Editor.Document.Text, before.Text).Must().Be((false, true, "```\n\n```", "one\n\n```\ntwo\n```\n\n```\n\n```"));
   }

   [XFOnUIThread] public void to_be_shown_as_its_source_the_box_closes_and_writes_nothing()
   {
      _editor.Editor.ShowsSource = true;
      HeadlessWindow.DoWhatIsPending();
      (_editor.IsAsking, _editor.Type("x").Markdown).Must().Be((false, "one\n\n```\ntwo\n```\n\n```\nx‸\n```"));
   }

   [XFOnUIThread] public void so_that_the_code_is_scrolled_out_of_sight_the_box_closes()
   {
      InAnotherEditor(it => it.Insert(it.TextLength, string.Concat(Enumerable.Repeat("\n\na", 60))));
      _editor.IsAsking.Must().BeTrue();
      _editor.Editor.GetVisualDescendants().OfType<ScrollViewer>().First().Offset = new Vector(0, 700);
      HeadlessWindow.DoWhatIsPending();
      _editor.IsAsking.Must().BeFalse();
   }
}
