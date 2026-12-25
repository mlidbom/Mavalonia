using System.Diagnostics;
using Avalonia.Threading;

namespace Mavalonia.EditorPlugins.EditorProcess;

///<summary>Ends the process when its UI thread hangs, for the IDE to start another.</summary>
///<remarks>
/// Windows handles the keyboard and the mouse for the windows of the IDE and those embedded in them as if they were of one thread, so the IDE would hang too.<br/>
/// The IDE has the text, so only what was typed while the thread hung is lost.
///</remarks>
static class UIThreadWatch
{
   static readonly TimeSpan Pause = TimeSpan.FromSeconds(1);

   ///<summary>Longer than anything takes that the thread does, such as to show a very long document.</summary>
   static readonly TimeSpan LongestWait = TimeSpan.FromSeconds(10);

   internal static void Start() => new Thread(Watch) { IsBackground = true, Name = "Watching the UI thread" }.Start();

   static void Watch()
   {
      while(true)
      {
         using var isAlive = new ManualResetEventSlim();
         Dispatcher.UIThread.Post(isAlive.Set, DispatcherPriority.Send);
         if(!isAlive.Wait(LongestWait) && !Debugger.IsAttached) Environment.FailFast($"The UI thread hasn't answered for {LongestWait.TotalSeconds} s.");

         Thread.Sleep(Pause);
      }
   }
}
