using System.Reflection;
using System.Runtime.Loader;

namespace Mavalonia.Markdown.Editing.Comparison.Versions;

///<summary>Loads the last release of the editor beside that of the checkout: the assemblies of the package, and those of the packages that it was released with.</summary>
sealed class LastRelease : AssemblyLoadContext
{
   readonly AssemblyDependencyResolver _assemblies;

   ///<param name="builtAssembly">The path that <see cref="LastReleaseBuild.Run"/> returns.</param>
   LastRelease(string builtAssembly) => _assemblies = new AssemblyDependencyResolver(builtAssembly);

   internal static EditorVersion Load()
   {
      var release = new LastRelease(LastReleaseBuild.Run());
      var editor = new EditorVersion(release.LoadFromAssemblyPath(typeof(EditRunner).Assembly.Location));
      return GetLoadContext(editor.Assembly) == release
                ? editor
                : throw new InvalidOperationException($"The editor of the release was to be loaded, and not {editor.Assembly.Location}.");
   }

   ///<summary>What the release doesn't have, such as .NET itself, is shared with the checkout.</summary>
   protected override Assembly? Load(AssemblyName assemblyName) => _assemblies.ResolveAssemblyToPath(assemblyName) is {} path ? LoadFromAssemblyPath(path) : null;
}
