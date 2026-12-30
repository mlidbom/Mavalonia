using System.Text.Json.Serialization;

namespace Mavalonia.EditorPlugins.EditorProcess.WindowSizes;

///<summary>Writes a <see cref="StoredWindowSize"/> as JSON and reads it.</summary>
[JsonSerializable(typeof(StoredWindowSize))]
[JsonSourceGenerationOptions(WriteIndented = true)]
partial class StoredWindowSizeJson : JsonSerializerContext;
