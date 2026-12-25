using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Mavalonia.EditorPlugins.EditorProcess.Protocol;

///<summary>Writes any text as JSON, in ASCII, and reads it back the same.</summary>
///<remarks>
/// <see cref="JsonSerializer"/> itself replaces or refuses a half of a surrogate pair that is without its other half, and an edit may insert just that:<br/>
/// Windows sends an emoji that is typed as two characters, one after the other.
///</remarks>
sealed class TextConverter : JsonConverter<string>
{
   const char Backslash = '\\';

   public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
   {
      var text = Encoding.UTF8.GetString(reader.ValueSpan);
      return reader.ValueIsEscaped ? Unescape(text) : text;
   }

   public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) => writer.WriteRawValue($"\"{Escape(value)}\"", skipInputValidation: true);

   static string Escape(string text)
   {
      var escaped = new StringBuilder(text.Length);
      foreach(var character in text)
      {
         if(character is >= ' ' and <= '~' and not ('"' or Backslash))
            escaped.Append(character);
         else
            escaped.Append(Backslash).Append('u').Append(((int)character).ToString("x4", CultureInfo.InvariantCulture));
      }

      return escaped.ToString();
   }

   static string Unescape(string escaped)
   {
      var text = new StringBuilder(escaped.Length);
      for(var at = 0; at < escaped.Length; at++)
      {
         if(escaped[at] != Backslash)
         {
            text.Append(escaped[at]);
            continue;
         }

         at++;
         if(escaped[at] == 'u')
         {
            text.Append((char)int.Parse(escaped.AsSpan(at + 1, 4), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture));
            at += 4;
         }
         else
         {
            text.Append(escaped[at] switch
            {
               'b' => '\b',
               'f' => '\f',
               'n' => '\n',
               'r' => '\r',
               't' => '\t',
               var itself => itself
            });
         }
      }

      return text.ToString();
   }
}
