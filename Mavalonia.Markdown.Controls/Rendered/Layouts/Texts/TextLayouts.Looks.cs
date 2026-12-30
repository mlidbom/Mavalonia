using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;

partial class TextLayouts
{
   ///<summary>All that decides how a text is laid out, but for the width.</summary>
   // ReSharper disable NotAccessedPositionalProperty.Local : they are what makes two equal.
   readonly record struct Looks(string Text, string Formatting, string KindOfBlock, string Objects)
   {
      internal bool HasObjects => Objects.Length > 0;

      internal static Looks Of(RenderedBlock block, MarkdownAppearance appearance) =>
         new(block.Text.Value, new string([..block.Text.Chars.Select(it => InOneChar(it.Formatting))]), KindOf(block), ObjectsIn(block, appearance));

      static char InOneChar(TextFormatting formatting) => (char)((int)formatting.Formats + (formatting.Link is null ? 0 : 16) + (formatting.IsShownAsSource ? 32 : 0) + (formatting.InlineObject is null ? 0 : 64));

      ///<summary>Which images in the block are there to be shown, and which links are drawn. A diagram is one of its own, once it's drawn, and so is a diff.</summary>
      static string ObjectsIn(RenderedBlock block, MarkdownAppearance appearance)
      {
         if(block is DiagramBlock diagram) return appearance.DiagramOf(diagram) is null ? "" : "diagram";
         if(block is DiffBlock) return "diff";

         var shown = block.Text.Chars.Select(it => it.Formatting.InlineObject).OfType<InlineObject>().Distinct().Where(it => IsShown(it, appearance));
         return string.Join('\n', shown.Select(it => $"{it.Address} {it.Text}"));
      }

      ///<summary>What the application draws a link as is another only once all links are drawn anew, and then all texts are laid out anew.</summary>
      static bool IsShown(InlineObject inlineObject, MarkdownAppearance appearance) => inlineObject is not InlineImage image || appearance.ImageOf(image) is not null;

      static string KindOf(RenderedBlock block) => block switch
      {
         Heading heading => $"heading {heading.Level}",
         TableCell { IsInTheHeader: true } => "header",
         DiagramBlock { IsOutdated: true } => "outdated diagram",
         DiagramBlock => "diagram",
         DiagramErrorBlock => "diagram error",
         DiffBlock => "diff",
         CodeBlock => "code",
         AlertTitle title => title.Text.Value,
         _ => block.IsATaskThatIsOnlyRead ? "task" : "text"
      };
   }
}
