using Avalonia.Controls;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.The_find_bar;

public class That_is_open_and_released
{
   readonly HeadlessWindow _window = new(new Panel());
   readonly TextDocument _document = new("one");

   [XFOnUIThread] public void is_not_kept_alive_by_the_document_of_its_editor()
   {
      var bar = OpenedAndReleased();
      for(var attempt = 0; attempt < 5 && bar.IsAlive; attempt++)
      {
         _window.RenderFrame();
         GC.Collect();
         GC.WaitForPendingFinalizers();
      }

      GC.KeepAlive(_document);
      bar.IsAlive.Must().BeFalse();
   }

   ///<summary>Avalonia keeps the control that had the focus last alive until another gets it, whatever control it is.</summary>
   void GiveTheFocusToAnother()
   {
      var another = new TextBox();
      _window.Content = another;
      another.Focus();
   }

   WeakReference OpenedAndReleased()
   {
      var editor = new MarkdownEditor { Document = _document };
      var bar = new FindBar { Editor = editor };
      _window.Content = new DockPanel { Children = { bar, editor } };
      bar.Open();
      _window.Type("one");
      GiveTheFocusToAnother();
      return new WeakReference(bar);
   }
}
