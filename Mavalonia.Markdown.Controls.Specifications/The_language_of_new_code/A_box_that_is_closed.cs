using System.Runtime.CompilerServices;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

public class A_box_that_is_closed
{
   readonly EditorThatAsksForALanguage _editor = new();

   [XFOnUIThread] public void is_not_kept_alive_by_its_editor()
   {
      var box = OpenedAndClosed();
      _ = OpenedAndClosed(); // The editor may keep the last one.
      _editor.Window.IsKeptAlive(box).Must().BeFalse();
      GC.KeepAlive(_editor);
   }

   [MethodImpl(MethodImplOptions.NoInlining)]
   WeakReference OpenedAndClosed()
   {
      _editor.Type("```c");
      var box = new WeakReference(_editor.Box);
      _editor.PressEnter().Undo().Undo().Press(PhysicalKey.Home);
      return box;
   }
}
