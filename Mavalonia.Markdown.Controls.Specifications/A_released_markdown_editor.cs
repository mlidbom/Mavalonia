using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications;

public class A_released_markdown_editor
{
   readonly HeadlessWindow _window = new(new MarkdownEditor());
   readonly TextDocument _document = new("one");

   [XFOnUIThread] public void is_not_kept_alive_by_its_document() => IsKeptAlive(ShownAndReleased()).Must().BeFalse();
   [XFOnUIThread] public void that_never_was_shown_is_not_kept_alive_by_its_document() => IsKeptAlive(ReleasedWithoutBeingShown()).Must().BeFalse();

   [XFOnUIThread] public void is_not_kept_alive_by_what_can_be_undone_of_what_was_typed_in_it() => IsKeptAlive(EditedAndReleased()).Must().BeFalse();
   [XFOnUIThread] public void is_not_kept_alive_by_what_can_be_undone_of_what_was_typed_in_its_source_view() => IsKeptAlive(EditedAndReleased(showsSource: true)).Must().BeFalse();
   [XFOnUIThread] public void is_not_kept_alive_by_what_can_be_undone_of_what_was_typed_over_in_its_source_view() => IsKeptAlive(EditedAndReleased(showsSource: true, selectsAll: true)).Must().BeFalse();

   WeakReference ShownAndReleased() => EditedAndReleased(typed: "");

   ///<remarks>Another gets the keyboard, as Avalonia keeps the control that had it last alive until another does.</remarks>
   WeakReference EditedAndReleased(string typed = "x", bool showsSource = false, bool selectsAll = false)
   {
      var editor = new MarkdownEditor { Document = _document, ShowsSource = showsSource };
      _window.Content = editor;
      editor.FocusTheView();
      if(selectsAll) editor.SelectAll();
      _window.Type(typed);

      var another = new MarkdownEditor();
      _window.Content = another;
      another.FocusTheView();
      return new WeakReference(editor);
   }

   WeakReference ReleasedWithoutBeingShown() => new(new MarkdownEditor { Document = _document });

   ///<summary>While its document lives on.</summary>
   bool IsKeptAlive(WeakReference editor)
   {
      var isKeptAlive = _window.IsKeptAlive(editor);
      GC.KeepAlive(_document);
      return isKeptAlive;
   }
}
