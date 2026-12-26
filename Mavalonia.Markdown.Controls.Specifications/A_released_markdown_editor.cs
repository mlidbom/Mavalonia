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

   WeakReference ShownAndReleased()
   {
      var editor = new MarkdownEditor { Document = _document };
      _window.Content = editor;
      _window.Content = new MarkdownEditor();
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
