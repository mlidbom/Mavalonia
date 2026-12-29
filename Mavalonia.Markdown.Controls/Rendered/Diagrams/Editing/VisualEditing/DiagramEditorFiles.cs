using System.Reflection;
using System.Security.Cryptography;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;

///<summary>The files of the web page in which a person edits a diagram. They're from the package Visimer, and inside this assembly, so that an application gets them with it.<br/>
/// A web view can open them only from a folder, so they're written to one, which all programs of the person share.</summary>
static class DiagramEditorFiles
{
   const string ResourcePrefix = "DiagramEditor/"; // As in Mavalonia.Markdown.Controls.csproj.

   static readonly Assembly Assembly = typeof(DiagramEditorFiles).Assembly;

   ///<summary>The address of the page. Those of the files that aren't in the folder are written first, each time: writing them may have failed before, or somebody may have deleted them.</summary>
   internal static Uri GetPageAddress() => new(Path.Combine(EnsureWritten(), "diagram-editor.html"));

   static IReadOnlyList<(string Name, byte[] Content)> Files => [..Assembly.GetManifestResourceNames().Where(it => it.StartsWith(ResourcePrefix, StringComparison.Ordinal)).Order(StringComparer.Ordinal).Select(it => (it[ResourcePrefix.Length..], Read(it)))];

   static byte[] Read(string resource)
   {
      using var content = Assembly.GetManifestResourceStream(resource)!;
      var bytes = new byte[content.Length];
      content.ReadExactly(bytes);
      return bytes;
   }

   ///<returns>The folder that they're in.</returns>
   static string EnsureWritten()
   {
      var files = Files;
      var folder = Directory.CreateDirectory(Path.Combine(DiagramEditorFolders.Files, GetHash(files))).FullName;
      foreach(var (name, content) in files.Where(it => !File.Exists(Path.Combine(folder, it.Name)))) Write(content, Path.Combine(folder, name));
      return folder;
   }

   ///<summary>Each version of them has a folder of its own, so that a program never finds those of another version than its own.</summary>
   static string GetHash(IEnumerable<(string Name, byte[] Content)> files) => Convert.ToHexStringLower(SHA256.HashData([..files.SelectMany(it => SHA256.HashData(it.Content))]))[..16];

   ///<summary>Writes to another file first, so that no program ever finds a part of one at <paramref name="path"/>.</summary>
   static void Write(byte[] content, string path)
   {
      var unfinished = $"{path}.{Guid.NewGuid():N}";
      File.WriteAllBytes(unfinished, content);
      try
      {
         File.Move(unfinished, path);
      }
      catch(IOException) when(File.Exists(path)) // Another program has written it at the same time.
      {
         File.Delete(unfinished);
      }
   }
}
