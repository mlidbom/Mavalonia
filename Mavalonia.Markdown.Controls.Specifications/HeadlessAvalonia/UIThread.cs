using Avalonia.Headless;
using Testalonia;

namespace Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

///<summary>The thread that Avalonia's controls must be created and used on.</summary>
static class UIThread
{
   static readonly HeadlessUnitTestSession Session = HeadlessUnitTestSession.StartNew(typeof(HeadlessApplication));

   ///<summary>Runs <paramref name="action"/> on the UI thread, in a <see cref="HeadlessApplication"/> of its own, and closes the windows that it leaves open, also when it throws: they would stay in memory until the process ends.</summary>
   public static Task Run(Func<ValueTask> action) =>
      Session.Dispatch(async () =>
                       {
                          try
                          {
                             await action();
                          }
                          finally
                          {
                             IDesktop.Current.CloseAllWindows();
                          }

                          return true; // Dispatch awaits only an action that returns a result.
                       },
                       CancellationToken.None);
}
