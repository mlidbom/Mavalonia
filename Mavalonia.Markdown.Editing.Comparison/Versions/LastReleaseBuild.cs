using System.Diagnostics;

namespace Mavalonia.Markdown.Editing.Comparison.Versions;

///<summary>Gets the last release of the package Mavalonia from the feed, with the packages that it was released with, by building <c>LastRelease/LastRelease.csproj</c>.</summary>
static class LastReleaseBuild
{
   static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "LastRelease");
   static readonly string AssembliesFolder = Path.Combine(Folder, "assemblies");

   ///<summary>Asks the feed each time, as NuGet otherwise takes the release that was the last one when it last asked.</summary>
   ///<returns>The path of the assembly that was built, which has those of the release beside it.</returns>
   internal static string Run()
   {
      var start = new ProcessStartInfo("dotnet", ["build", Path.Combine(Folder, "LastRelease.csproj"), "--output", AssembliesFolder, "-p:RestoreForce=true", "-p:RestoreNoHttpCache=true"]) { RedirectStandardOutput = true, CreateNoWindow = true };
      using var build = Process.Start(start)!;
      var output = build.StandardOutput.ReadToEnd();
      build.WaitForExit();
      return build.ExitCode == 0
                ? Path.Combine(AssembliesFolder, "LastRelease.dll")
                : throw new InvalidOperationException($"The last release couldn't be downloaded:\n{output}");
   }
}
