using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications;

public class A_released_markdown_editor
{
   readonly HeadlessWindow _window = new(new MarkdownEditor());
   readonly TextDocument _document = new("one");

   [XFOnUIThread] public void is_not_kept_alive_by_its_document() => AfterCollecting(ShownAndReleased()).IsAlive.Must().BeFalse();
   [XFOnUIThread] public void that_never_was_shown_is_not_kept_alive_by_its_document() => AfterCollecting(ReleasedWithoutBeingShown()).IsAlive.Must().BeFalse();

   WeakReference ShownAndReleased()
   {
      var editor = new MarkdownEditor { Document = _document };
      _window.Content = editor;
      _window.Content = new MarkdownEditor();
      return new WeakReference(editor);
   }

   WeakReference ReleasedWithoutBeingShown() => new(new MarkdownEditor { Document = _document });

   ///<summary><paramref name="editor"/> once the garbage collector has had its chances to collect it, while its document lives on.</summary>
   WeakReference AfterCollecting(WeakReference editor)
   {
      for(var attempt = 0; attempt < 5 && editor.IsAlive; attempt++)
      {
         _window.RenderFrame();
         GC.Collect();
         GC.WaitForPendingFinalizers();
      }

      GC.KeepAlive(_document);
      return editor;
   }
}
