using System.Text;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Comparison;

///<summary>What a person sees of a document.</summary>
static class ShownBlocks
{
   ///<summary>The text of all the blocks in a row.</summary>
   internal static string GetText(RenderedMarkdown rendered) => string.Concat(rendered.Blocks.Select(it => it.Text.Value));

   ///<summary>
   /// Describes them on a single line, such as <c>- "a" ¦ · > "{Bold:b} c"</c>: an item of a list, with the paragraph a, and a quote of b in bold and c.<br/>
   /// Each block has before it what it's inside, with <c>·</c> for what the block before it is inside too.
   ///</summary>
   internal static string Describe(RenderedMarkdown rendered) => string.Join(" ¦ ", rendered.Blocks.Select((block, number) => Describe(block, previous: number == 0 ? null : rendered.Blocks[number - 1])));

   static string Describe(RenderedBlock block, RenderedBlock? previous) =>
      string.Concat(block.Containers.OutermostFirst.Select(it => (previous?.IsInside(it) == true ? "·" : Describe(it)) + " "))
      + (block is Paragraph ? "" : block.GetType().Name + " ")
      + $"\"{Describe(block.Text)}\"";

   static string Describe(BlockContainer container) => container switch
   {
      ListItem item => item.ShownNumber ?? "-",
      Alert alert   => $"{alert.Kind}>",
      _             => ">"
   };

   ///<remarks>White space looks the same in bold or italic, so it's described as if it were formatted as what is before it.</remarks>
   static string Describe(RenderedText text)
   {
      var description = new StringBuilder();
      var formats = "";
      foreach(var character in text.Chars)
      {
         if(!character.IsWhiteSpace) ChangeFormats(Describe(character.Formatting));
         description.Append(character.Value);
      }

      ChangeFormats("");
      return VisibleMarkdown.Of(description.ToString());

      void ChangeFormats(string newFormats)
      {
         if(newFormats == formats) return;
         if(formats.Length > 0) description.Append('}');
         if(newFormats.Length > 0) description.Append('{').Append(newFormats).Append(':');
         formats = newFormats;
      }
   }

   static string Describe(TextFormatting formatting) =>
      string.Join(' ', new[] { formatting.Formats == TextFormats.None ? null : formatting.Formats.ToString(), formatting.Link is {} link ? $"Link to {link.Target}" : null }.OfType<string>());
}
