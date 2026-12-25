using System.Text.Json;
using System.Text.Json.Serialization;

namespace Mavalonia.EditorPlugins.EditorProcess.Protocol;

///<summary>Writes messages as JSON and reads them.</summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, Converters = [typeof(TextConverter)], RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(MessageFromIde))]
[JsonSerializable(typeof(MessageToIde))]
partial class Messages : JsonSerializerContext;
