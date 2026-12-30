using System.Text.Json;
using Avalonia.Controls;

namespace Mavalonia.EditorPlugins.EditorProcess.WindowSizes;

///<summary>Has each window in front of the IDE be as large as a person left the last one of its <see cref="WindowKind"/>, also after a restart of the IDE, and in another IDE.</summary>
sealed class WindowSizeStore
{
   readonly string _folder;

   ///<param name="folder">Where to store the sizes. It needn't exist.</param>
   internal WindowSizeStore(string folder) => _folder = folder;

   ///<summary>That of the person who uses the computer.</summary>
   internal static WindowSizeStore ForCurrentUser => new(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Mavalonia", "EditorPlugins"));

   ///<summary>Makes <paramref name="window"/>, which isn't shown yet, as large as the last one of its <paramref name="kind"/> was, and stores how large it is as it's closed.</summary>
   internal void Follow(Window window, WindowKind kind)
   {
      FindLast(kind)?.ApplyTo(window);
      var tracker = new WindowSizeTracker(window);
      window.Closed += (_, _) => Store(kind, tracker.Size);
   }

   ///<summary>Null when there was none.</summary>
   StoredWindowSize? FindLast(WindowKind kind) => new FileInfo(GetPath(kind)) is { Exists: true } file ? JsonSerializer.Deserialize(File.ReadAllText(file.FullName), StoredWindowSizeJson.Default.StoredWindowSize) : null;

   ///<remarks>The file is replaced as a whole, so that another IDE never reads a part of it.</remarks>
   void Store(WindowKind kind, StoredWindowSize size)
   {
      Directory.CreateDirectory(_folder);
      var (path, written) = (GetPath(kind), Path.Combine(_folder, $"{Guid.NewGuid()}.tmp"));
      File.WriteAllText(written, JsonSerializer.Serialize(size, StoredWindowSizeJson.Default.StoredWindowSize));
      File.Move(written, path, overwrite: true);
   }

   string GetPath(WindowKind kind) => Path.Combine(_folder, kind switch
   {
      WindowKind.Code => "size-of-code-window.json",
      WindowKind.Diagram => "size-of-diagram-window.json",
      _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Its size isn't stored.")
   });
}
