using System.Diagnostics;
using System.Runtime.Versioning;
using Hesks;

namespace Mavalonia.DesktopHost;

///<summary>Runs the application on a hesk, a hidden desktop of Windows, where an aigent can use its real window without disturbing whoever is using the computer.<br/>
/// <c>dotnet run --project Mavalonia.DesktopHost -- --on-a-hesk</c></summary>
///<remarks>It prints what Windows-MCP finds the window by: the name of the hesk, and the id of the application's process.<br/>
/// The application ends with the process that launched it, however that ends.</remarks>
[SupportedOSPlatform("windows")]
class HeskLauncher
{
   readonly IReadOnlyList<string> _applicationArguments;

   internal HeskLauncher(IReadOnlyList<string> applicationArguments) => _applicationArguments = applicationArguments;

   ///<returns>The exit code of the application, once that has ended.</returns>
   internal int RunApplication()
   {
      using var hesk = IHesk.Borrow(ProgramLifetime.BoundToBorrower);
      using var application = hesk.Start(new ProcessStartInfo(Environment.ProcessPath!, _applicationArguments)
                                         {
                                            Environment = { ["WEBVIEW2_USER_DATA_FOLDER"] = GetEngineDataFolder(hesk) }
                                         });
      Console.WriteLine($"Hesk: {hesk.Name}, process id: {application.Id}");
      application.WaitForExit();
      return application.ExitCode;
   }

   ///<summary>Where the engine that shows the diagram editor stores its data: a folder that only the borrower of <paramref name="hesk"/> uses.</summary>
   ///<remarks>Programs that share a folder share the engine's process too, and that is on the desktop of the first of them.</remarks>
   static string GetEngineDataFolder(IHesk hesk) => Path.Combine(Path.GetTempPath(), $"Mavalonia.DesktopHost on {hesk.Name}");
}
