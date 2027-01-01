using Avalonia.Headless;
using Testalonia;

namespace Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

///<summary>The thread that Avalonia's controls must be created and used on.</summary>
static class UIThread
{
   static readonly HeadlessUnitTestSession Session = HeadlessUnitTestSession.StartNew(typeof(HeadlessApplication));

   ///<summary>Runs <paramref name="action"/> on the UI thread, in a <see cref="HeadlessApplication"/> of its own, and closes the windows that it leaves open.</summary>
   public static Task Run(Func<ValueTask> action) =>
      Session.Dispatch(async () =>
                       {
                          await RunAndCloseAllWindows(action);
                          return true; // Dispatch awaits only an action that returns a result.
                       },
                       CancellationToken.None);

   ///<summary>Closes the windows also when <paramref name="action"/> throws: they would stay in memory until the process ends.</summary>
   static async ValueTask RunAndCloseAllWindows(Func<ValueTask> action)
   {
      try
      {
         await action();
      }
      finally
      {
         IDesktop.Current.CloseAllWindows();
      }
   }
}
