using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Mavalonia.EditorPlugins.HiddenDesktops;

//refactor: Replace this sproj with our package Hesks, which Mavalonia.DesktopHost.HeskLauncher uses. IHesk starts programs and runs code on such a desktop, and ends the programs with the borrower.
//   It also reuses desktops. Each specification creates a new one here, which slows the screen a little until Windows' window manager restarts.
//   Hesks has nothing for SPECIFICATIONS_DESKTOP, which the specifications need on GitHub.
///<summary>A desktop of Windows that is never shown. What runs on it can't take the keyboard focus from the desktop that a person uses.</summary>
///<remarks>All that was started on it ends when it's disposed, and when the process that made it ends.<br/>
/// The environment variable <c>SPECIFICATIONS_DESKTOP</c> names one to use instead, such as <c>Default</c>, the ordinary one, for a computer that nobody looks at: see <c>editor-plugins.yml</c>.</remarks>
public sealed partial class HiddenDesktop : IDisposable
{
   readonly nint _desktop;
   readonly string _name = Environment.GetEnvironmentVariable("SPECIFICATIONS_DESKTOP") ?? $"mavalonia-hidden-{Guid.NewGuid():N}";
   readonly ProcessGroup _processes = new();

   public HiddenDesktop()
   {
      const uint allAccess = 0x10000000;
      _desktop = CreateDesktop(_name, 0, 0, 0, allAccess, 0);
      if(_desktop == 0) throw new Win32Exception();
   }

   public void Dispose()
   {
      _processes.Dispose();
      CloseDesktop(_desktop);
   }

   ///<summary>Starts a program on the desktop. What it starts is on the desktop too.</summary>
   ///<param name="commandLine">The path of the program, in quotes, and its arguments.</param>
   ///<param name="environment">Environment variables, beside those of this process.</param>
   public HiddenProcess Start(string commandLine, IReadOnlyDictionary<string, string>? environment = null) => new(commandLine, $@"WinSta0\{_name}", _processes, environment ?? new Dictionary<string, string>());

   ///<summary>Runs <paramref name="action"/> on a new thread whose windows are on the desktop.</summary>
   public Thread StartThread(Action action)
   {
      var thread = new Thread(() =>
      {
         MoveThisThreadHere();
         action();
      }) { IsBackground = true }; // Not in a single-threaded apartment: COM gives such a thread a window, sometimes before it's moved.
      thread.Start();
      return thread;
   }

   ///<summary>Only for a thread that has no window yet.</summary>
   void MoveThisThreadHere()
   {
      if(!SetThreadDesktop(_desktop)) throw new Win32Exception();
   }

   [LibraryImport("user32.dll", EntryPoint = "CreateDesktopW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial nint CreateDesktop(string name, nint device, nint mode, uint flags, uint access, nint security);

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool CloseDesktop(nint desktop);

   [LibraryImport("user32.dll", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool SetThreadDesktop(nint desktop);
}
