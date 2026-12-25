extern alias Extension;
using System.Diagnostics;
using Compze.Must;
using Compze.xUnitBDD;
using Extension::Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Extension::Mavalonia.EditorPlugins.VisualStudio.EditorProcess;

namespace Mavalonia.EditorPlugins.VisualStudio.Specifications.EditorProcess;

///<summary>The editor process itself. It has no window, since it's told to show no editor.</summary>
public class A_running_editor_process
{
   static readonly TimeSpan LongEnough = TimeSpan.FromMinutes(1); // It takes 0.5 s on a developer's machine, and up to 8 s on GitHub's when the process crashes.
   static readonly string Program = Path.ChangeExtension(typeof(Mavalonia.EditorPlugins.EditorProcess.Protocol.IdeConnection).Assembly.Location, ".exe");

   readonly List<string> _errors = [];
   readonly RunningEditorProcess _process;
   readonly Task _served;

   public A_running_editor_process()
   {
      _process = new RunningEditorProcess(Program, _errors.Add);
      _served = _process.ServeAsync();
      _process.Send(new MessageFromIde.Open(1, "text", "\n"));
   }

   [XF] public async Task ends_when_told_to_and_has_no_errors()
   {
      _process.End();
      (await _process.ReceiveAsync().WaitAsync(LongEnough)).Must().BeNull();
      await _served.WaitAsync(LongEnough);
      _errors.Must().BeEmpty();
   }

   [XF] public async Task tells_that_it_has_ended_also_when_it_was_ended_by_another()
   {
      Process.GetProcessById(_process.Id).Kill();
      (await _process.ReceiveAsync().WaitAsync(LongEnough)).Must().BeNull();
   }

   [XF] public async Task tells_the_error_that_ended_it()
   {
      _process.Send(new MessageFromIde.Close(2)); // Which was never opened.
      (await _process.ReceiveAsync().WaitAsync(LongEnough)).Must().BeNull();
      await _served.WaitAsync(LongEnough);
      _errors.Single().Must().Contain("Unhandled exception");
   }
}
