using System.Text.RegularExpressions;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Measurements;

///<summary>
/// A long document about code, such as a long reply of an AI, with names of code all through it: in paragraphs, in inline code, in lists and in code blocks.<br/>
/// The application shows each name as a link, as Cloyt does. It's the same each time.
///</summary>
static partial class ADocumentWithManyLinks
{
   static readonly string[] Words = "the editor shows what is selected as markdown and copies it with its markup when a person reads a long message that has been written by somebody else about code tables lists and other things which they want to quote".Split(' ');
   static readonly string[] Types = ["TheHub", "NewOrder", "PlainText", "DocumentLayout", "MarkdownView", "TextLink", "LinkLabels", "BlockLayout", "RenderedBlock", "LaidOutText"];
   static readonly string[] Members = ["Start", "Save", "PartsOf", "Draw", "Links", "Target", "Show", "Close", "Measure", "Arrange"];

   internal static string Create(int blocks)
   {
      var random = new Random(1);
      return string.Join("\n\n", Enumerable.Range(0, blocks).Select(_ => Block(random)));
   }

   static string Block(Random random) => random.Next(20) switch
   {
      0 => $"```csharp\n{string.Join('\n', Enumerable.Range(0, 10).Select(_ => $"var {Word(random)} = {Name(random)}({Word(random)}); // {Text(random, 3)}"))}\n```",
      1 or 2 => string.Join('\n', Enumerable.Range(0, 3).Select(_ => $"- {Text(random, 8)} {Name(random)} {Text(random, 4)}")),
      _ => $"{Text(random, 12)} {Name(random)} {Text(random, 10)} `{Name(random)}` {Text(random, 12)} {Name(random)}, **{Text(random, 2)}**, {Text(random, 6)} {Name(random)} {Text(random, 4)} {Name(random)}."
   };

   static string Text(Random random, int words) => string.Join(' ', Enumerable.Range(0, words).Select(_ => Word(random)));
   static string Word(Random random) => Words[random.Next(Words.Length)];
   static string Name(Random random) => $"{Types[random.Next(Types.Length)]}.{Members[random.Next(Members.Length)]}";

   ///<summary><paramref name="markdown"/> with each name of code in its paragraphs and lists written as a link that leads to the name. In code, no link is one.</summary>
   internal static string WithTheLinksWritten(string markdown) => string.Join("\n\n", markdown.Split("\n\n").Select(it => it.StartsWith("```", StringComparison.Ordinal) ? it : NameOfCodeInText().Replace(it, "[$0](code://$0)")));

   ///<summary>A link over each name of code in <paramref name="text"/>, leading to the name.</summary>
   internal static IReadOnlyList<TextLink> LinksIn(PlainText text) =>
      [..NameOfCode().Matches(text.Value).Select(it => new TextLink(new PlainTextRange(it.Index, it.Length), $"code://{it.Value}"))];

   [GeneratedRegex(@"\b[A-Z][A-Za-z]+\.[A-Z][A-Za-z]+\b")]
   private static partial Regex NameOfCode();

   [GeneratedRegex(@"(?<!`)\b[A-Z][A-Za-z]+\.[A-Z][A-Za-z]+\b")]
   private static partial Regex NameOfCodeInText();
}
