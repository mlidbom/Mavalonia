using System.Text.RegularExpressions;

namespace Mavalonia.Markdown.Diagrams;

///<summary>A part of a message for a person, which is either code or not.</summary>
///<param name="Text">Without the backticks around code.</param>
///<param name="IsCode">Whether it was between backticks.</param>
readonly partial record struct MessagePart(string Text, bool IsCode)
{
   ///<summary>A backtick alone can be code too, as in <c>got ```</c>.</summary>
   [GeneratedRegex("`(?<code>`|[^`]+)`")]
   private static partial Regex Code { get; }

   ///<summary>Divides <paramref name="message"/> into what is code and what isn't.</summary>
   internal static IReadOnlyList<MessagePart> Split(string message)
   {
      List<MessagePart> parts = [];
      var end = 0;
      foreach(Match code in Code.Matches(message))
      {
         Add(message[end..code.Index], isCode: false);
         Add(code.Groups["code"].Value, isCode: true);
         end = code.Index + code.Length;
      }

      Add(message[end..], isCode: false);
      return parts;

      void Add(string text, bool isCode)
      {
         if(text.Length > 0) parts.Add(new MessagePart(text, isCode));
      }
   }
}
