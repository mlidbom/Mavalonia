using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.EditorPlugins.HiddenDesktops;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.UsingRealWindows;

///<summary>The editor process itself, started as an IDE starts it, but on a hidden desktop.</summary>
sealed class RunningEditorProcess : IDisposable
{
   static readonly TimeSpan LongEnough = TimeSpan.FromMinutes(1); // For the process to start, answer or end, which is many times slower on GitHub's machines than on a developer's.

   ///<summary>Where it stores the sizes of windows, rather than where that of the user does.</summary>
   readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("mavalonia-window-sizes-");

   readonly HiddenProcess _process;
   readonly StreamWriter _input;
   readonly BlockingCollection<MessageToIde> _received = [];
   readonly Task<string> _errors;

   internal RunningEditorProcess(HiddenDesktop desktop, DiagramEditorEngine engine)
   {
      _process = desktop.Start($"\"{Path.Combine(AppContext.BaseDirectory, "Mavalonia.EditorPlugins.EditorProcess.exe")}\" \"{_folder.FullName}\"", engine.Environment);
      _input = new StreamWriter(_process.Input, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)) { AutoFlush = true, NewLine = "\n" };
      _errors = Task.Run(ReadTheErrors);
      new Thread(ReceiveAll) { IsBackground = true }.Start();
   }

   public void Dispose()
   {
      _process.Process.Kill();
      _process.Process.WaitForExit(LongEnough); // Until then, it may have a file in the folder open.
      _input.Dispose();
      _process.Dispose();
      _received.Dispose();
      _folder.Delete(recursive: true);
   }

   internal int Id => _process.Process.Id;

   internal void Tell(MessageFromIde message) => _input.WriteLine(JsonSerializer.Serialize(message, Messages.Default.MessageFromIde));

   ///<summary>What an IDE that ends does to it, however it ends: Windows closes what it had open.</summary>
   internal void CloseTheConnection() => _input.Dispose();

   internal bool EndsSoon() => _process.Process.WaitForExit(LongEnough);

   internal int ExitCode => _process.Process.ExitCode;

   ///<summary>Waits for the next message that <paramref name="isTheOne"/> says is the one, and passes over those before it.</summary>
   internal TMessage Next<TMessage>(Func<TMessage, bool>? isTheOne = null) where TMessage : MessageToIde
   {
      for(var waiting = Stopwatch.StartNew(); waiting.Elapsed < LongEnough;)
         if(_received.TryTake(out var message, LongEnough - waiting.Elapsed) && message is TMessage one && isTheOne?.Invoke(one) != false)
            return one;

      throw new TimeoutException($"No {typeof(TMessage).Name} came. The process {(_process.Process.HasExited ? $"has ended, and wrote: {_errors.Result}" : "is running")}.");
   }

   ///<summary>Whether a message that <paramref name="isTheOne"/> says is the one has come. Passes over those before it, or over all of them when it hasn't.</summary>
   internal bool HasTold<TMessage>(Func<TMessage, bool> isTheOne) where TMessage : MessageToIde
   {
      while(_received.TryTake(out var message))
         if(message is TMessage one && isTheOne(one))
            return true;

      return false;
   }

   string ReadTheErrors()
   {
      using var errors = new StreamReader(_process.Errors, Encoding.UTF8);
      return errors.ReadToEnd();
   }

   ///<summary>Does <paramref name="action"/> again and again until a <typeparamref name="TMessage"/> comes: a click hits nothing before the first frame is drawn.</summary>
   internal TMessage NextAfterRepeating<TMessage>(Action action) where TMessage : MessageToIde
   {
      for(var waiting = Stopwatch.StartNew(); waiting.Elapsed < LongEnough;)
      {
         action();
         while(_received.TryTake(out var message, TimeSpan.FromMilliseconds(100)))
            if(message is TMessage one)
               return one;
      }

      throw new TimeoutException($"No {typeof(TMessage).Name} came.");
   }

   void ReceiveAll()
   {
      using var output = new StreamReader(_process.Output, Encoding.UTF8);
      while(output.ReadLine() is {} line) _received.Add(JsonSerializer.Deserialize(line, Messages.Default.MessageToIde)!);
   }
}
