using Avalonia;
using Avalonia.Threading;
using Compze.Must;

namespace Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

public class When_a_specification_has_the_XFOnUIThread_attribute
{
   readonly bool _itsConstructorRanOnTheUIThread = IsOnTheUIThread;

   static bool IsOnTheUIThread => Application.Current is HeadlessApplication && Dispatcher.UIThread.CheckAccess();

   [XFOnUIThread] public void its_constructor_runs_on_the_UI_thread() => _itsConstructorRanOnTheUIThread.Must().BeTrue();
   [XFOnUIThread] public void it_runs_on_the_UI_thread() => IsOnTheUIThread.Must().BeTrue();

   [XFOnUIThread] public async Task it_continues_on_the_UI_thread_after_awaiting()
   {
      await Task.Delay(1);
      IsOnTheUIThread.Must().BeTrue();
   }

   public class and_its_class_is_disposable : When_a_specification_has_the_XFOnUIThread_attribute, IDisposable
   {
      [XFOnUIThread] public void it_is_disposed_on_the_UI_thread() {} // Dispose runs after it, and fails it by throwing.

      public void Dispose() => IsOnTheUIThread.Must().BeTrue();
   }
}
