using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

namespace Mavalonia.EditorPlugins.VisualStudio.Updates;

///<summary>Visual Studio's own installer of extensions, without a window, for one instance of Visual Studio.</summary>
///<remarks>
/// It waits up to a minute for all processes of the instance to end, and ends none that has a window.<br/>
/// When one is still there after that, such as another Visual Studio, it gives up, and the instance keeps the version that it has.
///</remarks>
sealed record SilentInstaller(string Program, string InstanceId)
{
   ///<summary>Where the installer tells what it did, in the folder for temporary files.</summary>
   internal const string LogFileName = "mavalonia-update.log";

   ///<param name="programs">The folder that Visual Studio runs from.</param>
   ///<param name="userData">The folder for the user's data in the running Visual Studio.<br/>
   /// Its name ends with the instance's id, and after that the suffix, when Visual Studio was started with one.</param>
   ///<returns>Null for a Visual Studio that was started with a suffix: the installer would also change the one without.</returns>
   internal static SilentInstaller? Of(string programs, string userData) =>
      Regex.Match(userData, @"_([0-9a-f]{8})\\?$") is { Success: true } match ? new SilentInstaller(Path.Combine(programs, "VSIXInstaller.exe"), match.Groups[1].Value) : null;

   internal void Start(string vsix)
   {
      using var _ = Process.Start(new ProcessStartInfo(Program, $"/quiet /instanceIds:{InstanceId} /logFile:{LogFileName} \"{vsix}\"") { UseShellExecute = false, CreateNoWindow = true });
   }
}
