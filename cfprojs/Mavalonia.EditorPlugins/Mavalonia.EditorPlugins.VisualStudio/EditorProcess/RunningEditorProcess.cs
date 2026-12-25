using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using System.Threading.Tasks;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;

namespace Mavalonia.EditorPlugins.VisualStudio.EditorProcess;

///<summary>The process that shows the editors. It ends by itself when Visual Studio does, however Visual Studio ends.</summary>
sealed class RunningEditorProcess
{
   ///<summary>The program that the extension brings.</summary>
   internal static string Program => Path.Combine(Path.GetDirectoryName(typeof(RunningEditorProcess).Assembly.Location)!, "editor-process", "Mavalonia.EditorPlugins.EditorProcess.exe");

   readonly Process _process;
   readonly Action<string> _tellOfErrors;
   readonly Stopwatch _sinceItsStart = Stopwatch.StartNew();
   readonly Channel<MessageFromIde> _toSend = Channel.CreateUnbounded<MessageFromIde>(new UnboundedChannelOptions { SingleReader = true });

   ///<param name="program">The path of the program.</param>
   ///<param name="tellOfErrors">To be told what the process writes when it fails, on any thread.</param>
   internal RunningEditorProcess(string program, Action<string> tellOfErrors)
   {
      _tellOfErrors = tellOfErrors;
      _process = Process.Start(new ProcessStartInfo(program) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true })!;
   }

   internal int Id => _process.Id;

   ///<summary>For how long it has run.</summary>
   internal TimeSpan Age => _sinceItsStart.Elapsed;

   ///<summary>Never waits for the process.</summary>
   internal void Send(MessageFromIde message) => _toSend.Writer.TryWrite(message);

   ///<summary>Waits for the next message. Null when the process has ended.</summary>
   internal async Task<MessageToIde?> ReceiveAsync()
   {
      if(await _process.StandardOutput.ReadLineAsync().ConfigureAwait(false) is {} line) return JsonSerializer.Deserialize(line, Messages.Default.MessageToIde);

      End(); // Nothing more can be sent.
      return null;
   }

   ///<summary>Lets what was sent arrive, and has the process end.</summary>
   internal void End() => _toSend.Writer.TryComplete();

   ///<summary>Gives the process what is sent, and tells of its errors, on other threads. To be called once.</summary>
   ///<returns>What is done when the process has ended, and <see cref="ReceiveAsync"/> has told so.</returns>
   internal Task ServeAsync() => Task.WhenAll(Task.Run(SendAllAsync), Task.Run(ReadTheErrorsAsync));

   async Task SendAllAsync()
   {
      try
      {
         using var input = new StreamWriter(_process.StandardInput.BaseStream, Encoding.ASCII) { AutoFlush = true, NewLine = "\n" };
         while(await _toSend.Reader.WaitToReadAsync().ConfigureAwait(false))
            while(_toSend.Reader.TryRead(out var message))
               await input.WriteLineAsync(JsonSerializer.Serialize(message, Messages.Default.MessageFromIde)).ConfigureAwait(false);
      }
      catch(IOException)
      {
         // The process has ended, which ReceiveAsync tells. It no longer needs any messages.
      }
   }

   async Task ReadTheErrorsAsync()
   {
      var errors = await _process.StandardError.ReadToEndAsync().ConfigureAwait(false);
      if(!string.IsNullOrWhiteSpace(errors)) _tellOfErrors(errors);
   }
}
