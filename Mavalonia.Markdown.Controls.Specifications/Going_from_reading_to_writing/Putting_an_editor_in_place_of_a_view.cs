using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Specifications.Going_from_reading_to_writing;

///<summary>As dev_docs/using-the-controls-in-an-application.md says how to: once a person clicks in a <see cref="MarkdownView"/>.</summary>
public class Putting_an_editor_in_place_of_a_view
{
   readonly MarkdownView _view = new() { Markdown = "# One\n\ntwo **three** four", Padding = new Thickness(10) };
   readonly ContentControl _placeOfTheText = new();
   readonly HeadlessWindow _window;

   public Putting_an_editor_in_place_of_a_view()
   {
      _placeOfTheText.Content = _view;
      _view.Tapped += StartWriting;
      _window = new HeadlessWindow(_placeOfTheText);
   }

   void StartWriting(object? sender, TappedEventArgs e)
   {
      var editor = new MarkdownEditor { Document = new TextDocument(_view.Markdown), Selection = TextSelection.CaretAt(_view.GetOffsetAt(e.GetPosition(_view))), Padding = _view.Padding };
      _placeOfTheText.Content = editor;
      editor.FocusTheView();
   }

   string MarkdownAfterAClickAtTheEndOf(string text, string andTyping)
   {
      var range = new PlainTextRange(_view.PlainText.Value.IndexOf(text, StringComparison.Ordinal), text.Length);
      var bounds = _view.BoundsOf(range)[0];
      _window.Click(_window.PointOf(_view, new Point(bounds.Right - 1, bounds.Center.Y)));
      _window.Type(andTyping);
      return ((MarkdownEditor)_placeOfTheText.Content!).Document.Text;
   }

   [XFOnUIThread] public void writes_what_is_typed_then_where_the_click_was() => MarkdownAfterAClickAtTheEndOf("two", andTyping: "x").Must().Be("# One\n\ntwox **three** four");
   [XFOnUIThread] public void writes_bold_text_after_a_click_at_the_end_of_a_bold_word() => MarkdownAfterAClickAtTheEndOf("three", andTyping: "x").Must().Be("# One\n\ntwo **threex** four");
}
