using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Specifications.Objects_in_the_editor;

///<summary>How the specifications say the text of blocks in which images are shown, or links are drawn.</summary>
static class ObjectAsSaid
{
   ///<summary>The char that an object is in the text of its block.</summary>
   internal const char StandIn = (char)0xFFFC;

   ///<summary>What an object is said as, in place of <see cref="StandIn"/>.</summary>
   internal const string Object = "▣";

   internal static string In(string text) => text.Replace(StandIn.ToString(), Object, StringComparison.Ordinal);

   extension(RenderedBlock @this)
   {
      internal string TextWithObjects => In(@this.Text.Value);
   }

   extension(RenderedMarkdown @this)
   {
      ///<summary>The text of each block, with <see cref="Object"/> for each object.</summary>
      internal IReadOnlyList<string> TextsWithObjects => [..@this.Blocks.Select(it => it.TextWithObjects)];
   }
}
