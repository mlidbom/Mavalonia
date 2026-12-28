using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>
/// What is shown over ranges of the markdown, such as the <see cref="MarkdownEditor.Highlights"/>, as it's found in the blocks of what is rendered.<br/>
/// It's found when a frame is drawn, and kept for the next ones, until something else is shown or something else is rendered.
///</summary>
///<typeparam name="TItem">What is shown, with its range of the markdown, such as a <see cref="SourceHighlight"/>.</typeparam>
///<typeparam name="TShown">What is shown of it in a block, such as the brush of a highlight.</typeparam>
sealed class FoundInTheBlocks<TItem, TShown>
{
   readonly Func<TItem, (TShown Shown, SourceRange Range)> _shownWhere;
   readonly Func<RenderedMarkdown, SourceRange, IEnumerable<PartOfABlock>> _partsShowing;
   PartsByBlock<TShown> _found = PartsByBlock<TShown>.None;

   ///<summary>What <see cref="_found"/> was found in. Null until it's first found.</summary>
   RenderedMarkdown? _rendered;

   ///<summary>The items that <see cref="_found"/> is of. Null until it's first found.</summary>
   IReadOnlyList<TItem>? _items;

   ///<param name="shownWhere">What is shown of an item, and the markdown that it's shown over.</param>
   ///<param name="partsShowing">The parts of the blocks that something over a range of the markdown is shown over.</param>
   internal FoundInTheBlocks(Func<TItem, (TShown Shown, SourceRange Range)> shownWhere, Func<RenderedMarkdown, SourceRange, IEnumerable<PartOfABlock>> partsShowing)
   {
      _shownWhere = shownWhere;
      _partsShowing = partsShowing;
   }

   ///<summary>What is shown of <paramref name="items"/> in the blocks of <paramref name="rendered"/>. A list that is set anew is found anew, whatever it holds.</summary>
   internal PartsByBlock<TShown> Of(IReadOnlyList<TItem> items, RenderedMarkdown rendered)
   {
      if(rendered == _rendered && ReferenceEquals(items, _items)) return _found;

      (_items, _rendered) = (items, rendered);
      return _found = new PartsByBlock<TShown>(items.Select(_shownWhere).Select(it => (it.Shown, _partsShowing(rendered, it.Range))));
   }
}
