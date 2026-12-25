using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.IO.Pipes;
using System.Runtime.InteropServices;

namespace Mavalonia.EditorPlugins.HiddenDesktops;

///<summary>A process on a <see cref="HiddenDesktop"/>.</summary>
///<remarks><see cref="System.Diagnostics.Process"/> can't start one on another desktop than that of the process that starts it.</remarks>
public sealed partial class HiddenProcess : IDisposable
{
   readonly AnonymousPipeServerStream _input = new(PipeDirection.Out, HandleInheritability.Inheritable);
   readonly AnonymousPipeServerStream _output = new(PipeDirection.In, HandleInheritability.Inheritable);
   readonly AnonymousPipeServerStream _errors = new(PipeDirection.In, HandleInheritability.Inheritable);

   internal unsafe HiddenProcess(string commandLine, string desktop, ProcessGroup group, IReadOnlyDictionary<string, string> environment)
   {
      const uint withoutAConsole = 0x08000000, suspended = 0x4, unicodeEnvironment = 0x400;
      const uint hasStandardHandles = 0x100;

      fixed(char* desktopName = desktop)
      fixed(char* line = commandLine + '\0')
      fixed(char* variables = BlockOf(environment))
      {
         var startup = new Startup
                       {
                          Size = sizeof(Startup),
                          Desktop = desktopName,
                          Flags = hasStandardHandles,
                          Input = _input.ClientSafePipeHandle.DangerousGetHandle(),
                          Output = _output.ClientSafePipeHandle.DangerousGetHandle(),
                          Errors = _errors.ClientSafePipeHandle.DangerousGetHandle()
                       };
         if(!CreateProcess(null, line, 0, 0, inheritsHandles: true, withoutAConsole | suspended | unicodeEnvironment, variables, null, &startup, out var started)) throw new Win32Exception();

         group.Add(started.Process);
         Process = Process.GetProcessById(started.ProcessId);
         _ = Process.SafeHandle; // Opened now, so that its exit code can be read once it has ended.
         _ = ResumeThread(started.Thread);
         CloseHandle(started.Thread);
         CloseHandle(started.Process);
      }

      _input.DisposeLocalCopyOfClientHandle();
      _output.DisposeLocalCopyOfClientHandle();
      _errors.DisposeLocalCopyOfClientHandle();
   }

   public Process Process { get; }

   public Stream Input => _input;
   public Stream Output => _output;
   public Stream Errors => _errors;

   public void Dispose()
   {
      _input.Dispose();
      _output.Dispose();
      _errors.Dispose();
      Process.Dispose();
   }

   ///<summary>The environment variables of this process with <paramref name="added"/>, as Windows takes them: each ended by a null character, sorted, and one more at the end.</summary>
   static string BlockOf(IReadOnlyDictionary<string, string> added)
   {
      var variables = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
      foreach(DictionaryEntry own in Environment.GetEnvironmentVariables()) variables[(string)own.Key] = (string)own.Value!;
      foreach(var (name, value) in added) variables[name] = value;
      return string.Concat(variables.Select(it => $"{it.Key}={it.Value}\0")) + '\0';
   }

   unsafe struct Startup
   {
      internal int Size;
      internal char* Reserved, Desktop, Title;
      internal int X, Y, Width, Height, CharactersPerRow, CharacterRows, Fill;
      internal uint Flags;
      internal short Show, ReservedSize;
      internal nint ReservedToo, Input, Output, Errors;
   }

   struct Started
   {
      internal nint Process, Thread;
      internal int ProcessId, ThreadId;
   }

   [LibraryImport("kernel32.dll", EntryPoint = "CreateProcessW", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static unsafe partial bool CreateProcess(char* program, char* commandLine, nint processSecurity, nint threadSecurity, [MarshalAs(UnmanagedType.Bool)] bool inheritsHandles, uint flags, char* environment, char* folder, Startup* startup, out Started started);

   [LibraryImport("kernel32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial uint ResumeThread(nint thread);

   [LibraryImport("kernel32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool CloseHandle(nint handle);
}
