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

   ///<remarks>
   /// Another open one takes its place, as Avalonia, as of 12.1.5, keeps two things alive until others like them come:<br/>
   /// the control that had the focus last, and the last column with a star and a <see cref="ColumnDefinition.MaxWidth"/> that a <see cref="Grid"/> laid out,<br/>
   /// which stays in the array that all grids share (<c>Grid.TempDefinitions</c>, of which <c>Grid.SetValid</c> clears the first half alone).
   ///</remarks>
   WeakReference OpenedAndReleased()
   {
      var released = new WeakReference(OpenOneFor(_document));
      OpenOneFor(new TextDocument("one"));
      return released;
   }

   FindBar OpenOneFor(TextDocument document)
   {
      var editor = new MarkdownEditor { Document = document };
      var bar = new FindBar { Editor = editor };
      _window.Content = new DockPanel { Children = { bar, editor } };
      bar.Open();
      _window.Type("one");
      return bar;
   }
}
