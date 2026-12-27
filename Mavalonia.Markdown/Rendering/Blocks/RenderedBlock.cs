using JetBrains.Annotations;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering.Blocks;

///<summary>One of the blocks that a markdown text is rendered as, such as a paragraph. Each has a text of its own, in which a caret can be.</summary>
public abstract class RenderedBlock
{
   internal RenderedBlock(BlockContainers containers, RenderedText text, SourceRange source)
   {
      Containers = containers;
      Text = text;
      Source = source;
   }

   ///<summary>The quotes and list items that the block is inside.</summary>
   public BlockContainers Containers { get; }

   public RenderedText Text { get; internal set; }

   ///<summary>The whole of the block in the markdown: its own markup included, but not what its containers put before it on its first line.</summary>
   internal SourceRange Source { get; }

   [PublicAPI]
   public bool IsInside(BlockContainer container) => Containers.OutermostFirst.Contains(container);

   ///<summary>Whether the block starts an item of a list right after <paramref name="previous"/>, which is in an item of a list too:<br/>
   /// the next item of the same list, or the first item of a list inside the item that <paramref name="previous"/> is in. The items of a list are shown close together.</summary>
   internal bool IsTheNextItemOfAListAfter(RenderedBlock previous) => previous.Containers.OutermostFirst.OfType<ListItem>().Any() && Containers.Innermost is ListItem item && !previous.IsInside(item);

   ///<summary>Whether a paragraph typed on the line right after the block would be a block of its own.</summary>
   internal virtual bool EndsWithItsLastLine => true;

   ///<summary>Whether the block is a task in a text that is only read, whose <see cref="Text"/> starts with its box. Where a person edits, a task is a <see cref="TaskParagraph"/>.</summary>
   internal virtual bool IsATaskThatIsOnlyRead => false;

   internal bool LooksLike(RenderedBlock other) => IsTheSameKindAs(other) && Containers.LookLike(other.Containers) && Text.LooksLike(other.Text);

   ///<summary>Whether <paramref name="other"/> is the same kind of block, so that the same text in either looks the same.</summary>
   internal abstract bool IsTheSameKindAs(RenderedBlock other);
}
