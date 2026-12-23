using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Looks;

///<summary>How a block is to look to the person who sees it.</summary>
class BlockLooks
{
   readonly RenderedBlock _blockOfTheSameKind;
   readonly BlockContainers _containers;
   readonly FormattedText _text;

   BlockLooks(RenderedBlock blockOfTheSameKind, BlockContainers containers, FormattedText text)
   {
      _blockOfTheSameKind = blockOfTheSameKind;
      _containers = containers;
      _text = text;
   }

   ///<summary>As <paramref name="block"/> looks, but with <paramref name="text"/> as its text.</summary>
   internal static BlockLooks Of(RenderedBlock block, FormattedText text) => new(block, block.Containers, text);

   internal static BlockLooks OfAParagraph(BlockContainers containers, FormattedText text) => new(Paragraph.EmptyAt(0, containers), containers, text);

   ///<summary>Of a task that isn't done yet.</summary>
   internal static BlockLooks OfANewTask(BlockContainers containers, FormattedText text) => new(new TaskParagraph(containers, RenderedText.EmptyAt(0), SourceRange.EmptyAt(0), isTicked: false), containers, text);

   internal bool AreThoseOf(RenderedBlock block) => _blockOfTheSameKind.IsTheSameKindAs(block) && _containers.LookLike(block.Containers) && _text.LooksLike(block.Text);
}
