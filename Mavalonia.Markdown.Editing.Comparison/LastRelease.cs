using System.Diagnostics;
using System.Reflection;
using System.Runtime.Loader;

namespace Mavalonia.Markdown.Editing.Comparison;

///<summary>Loads the last release of the editor beside that of the checkout: the assemblies of the package, and those of the packages that it was released with.</summary>
sealed class LastRelease : AssemblyLoadContext
{
   static readonly string Folder = Path.Combine(AppContext.BaseDirectory, nameof(LastRelease));
   static readonly string FolderOfAssemblies = Path.Combine(Folder, "assemblies");

   readonly AssemblyDependencyResolver _assemblies = new(Path.Combine(FolderOfAssemblies, $"{nameof(LastRelease)}.dll"));

   internal static EditorVersion Load()
   {
      Download();
      var release = new LastRelease();
      var editor = new EditorVersion(release.LoadFromAssemblyPath(typeof(EditRunner).Assembly.Location));
      if(GetLoadContext(editor.Assembly) != release) throw new InvalidOperationException($"The editor of the release was to be loaded, and not {editor.Assembly.Location}.");
      return editor;
   }

   ///<summary>What the release doesn't have, such as .NET itself, is shared with the checkout.</summary>
   protected override Assembly? Load(AssemblyName assemblyName) => _assemblies.ResolveAssemblyToPath(assemblyName) is {} path ? LoadFromAssemblyPath(path) : null;

   ///<summary>Asks the feed each time, as NuGet otherwise takes the release that was the last one when it last asked.</summary>
   static void Download()
   {
      var start = new ProcessStartInfo("dotnet", ["build", Path.Combine(Folder, $"{nameof(LastRelease)}.csproj"), "--output", FolderOfAssemblies, "-p:RestoreForce=true", "-p:RestoreNoHttpCache=true"]) { RedirectStandardOutput = true, CreateNoWindow = true };
      using var build = Process.Start(start)!;
      var output = build.StandardOutput.ReadToEnd();
      build.WaitForExit();
      if(build.ExitCode != 0) throw new InvalidOperationException($"The last release couldn't be downloaded:\n{output}");
   }
}
