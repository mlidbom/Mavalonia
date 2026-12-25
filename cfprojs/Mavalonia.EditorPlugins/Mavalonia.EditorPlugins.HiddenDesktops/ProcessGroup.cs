using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Mavalonia.EditorPlugins.HiddenDesktops;

///<summary>Processes and all that they start, which end when it's disposed, or when the process that made it ends. A job object of Windows.</summary>
sealed partial class ProcessGroup : IDisposable
{
   readonly nint _job;

   internal unsafe ProcessGroup()
   {
      const int extendedLimits = 9;
      const uint killWhenClosed = 0x2000;

      _job = CreateJobObject(0, 0);
      if(_job == 0) throw new Win32Exception();

      var limits = new ExtendedLimits { Basic = { Flags = killWhenClosed } };
      if(!SetInformationJobObject(_job, extendedLimits, &limits, (uint)sizeof(ExtendedLimits))) throw new Win32Exception();
   }

   public void Dispose()
   {
      TerminateJobObject(_job, 1);
      CloseHandle(_job);
   }

   internal void Add(nint process)
   {
      if(!AssignProcessToJobObject(_job, process)) throw new Win32Exception();
   }

   struct BasicLimits
   {
      internal long ProcessTime, JobTime;
      internal uint Flags;
      internal nuint LeastWorkingSet, MostWorkingSet;
      internal uint Processes;
      internal nuint Affinity;
      internal uint Priority, Scheduling;
   }

   struct ExtendedLimits
   {
      internal BasicLimits Basic;
      internal unsafe fixed ulong InputAndOutput[6];
      internal nuint ProcessMemory, JobMemory, MostProcessMemory, MostJobMemory;
   }

   [LibraryImport("kernel32.dll", EntryPoint = "CreateJobObjectW", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial nint CreateJobObject(nint security, nint name);

   [LibraryImport("kernel32.dll", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static unsafe partial bool SetInformationJobObject(nint job, int kind, void* information, uint length);

   [LibraryImport("kernel32.dll", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool AssignProcessToJobObject(nint job, nint process);

   [LibraryImport("kernel32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool TerminateJobObject(nint job, uint exitCode);

   [LibraryImport("kernel32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool CloseHandle(nint handle);
}
