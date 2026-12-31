using System.Reflection;
using Jint;
using Jint.Runtime.Modules;

namespace Mavalonia.Markdown.Diagrams.Mermaid;

///<summary>The JavaScript modules in this assembly: Mermaid's own, from the package Visimer, and ours, which call it. They refer to each other, and nothing else can be loaded.</summary>
sealed class EmbeddedModules : ModuleLoader
{
   internal const string DrawDiagram = "./draw-diagram.js";

   ///<summary>As in <c>Mavalonia.Markdown.csproj</c>.</summary>
   const string ResourcePrefix = "Mermaid/";

   static readonly Assembly Assembly = typeof(EmbeddedModules).Assembly;

   ///<summary>All of them are in one folder.</summary>
   public override ResolvedSpecifier Resolve(string? referencingModuleLocation, ModuleRequest moduleRequest) =>
      new(moduleRequest, ResourcePrefix + moduleRequest.Specifier.Replace("./", "", StringComparison.Ordinal), Uri: null, SpecifierType.RelativeOrAbsolute);

   protected override string LoadModuleContents(Engine engine, ResolvedSpecifier resolved)
   {
      using var resource = Assembly.GetManifestResourceStream(resolved.Key) ?? throw new FileNotFoundException($"There is no module {resolved.Key} in {Assembly.GetName().Name}.");
      using var text = new StreamReader(resource);
      return text.ReadToEnd();
   }
}
