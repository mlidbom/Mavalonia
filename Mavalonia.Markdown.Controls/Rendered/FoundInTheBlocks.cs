using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>
/// What the application shows over ranges of the markdown, such as the <see cref="MarkdownEditor.Highlights"/>, as it's found in the blocks of what is rendered.<br/>
/// It's found when a frame is drawn, and kept for the next ones, until the application shows something else or something else is rendered.
///</summary>
///<typeparam name="TItem">What the application gives, with its range of the markdown, such as a <see cref="SourceHighlight"/>.</typeparam>
///<typeparam name="TShown">What is shown of it in a block, such as the brush of a highlight.</typeparam>
sealed class FoundInTheBlocks<TItem, TShown>
{
   readonly Func<TItem, (TShown Shown, SourceRange Range)> _shownWhere;
   PartsByBlock<TShown> _found = PartsByBlock<TShown>.None;

   ///<summary>What <see cref="_found"/> was found in. Null until it's first found.</summary>
   RenderedMarkdown? _rendered;

   ///<summary>The items that <see cref="_found"/> is of. Null until it's first found.</summary>
   IReadOnlyList<TItem>? _items;

   ///<param name="shownWhere">What is shown of an item, and the markdown that it's shown over.</param>
   internal FoundInTheBlocks(Func<TItem, (TShown Shown, SourceRange Range)> shownWhere) => _shownWhere = shownWhere;

   ///<summary>What is shown of <paramref name="items"/> in the blocks of <paramref name="rendered"/>. A list that is set anew is found anew, whatever it holds.</summary>
   internal PartsByBlock<TShown> Of(IReadOnlyList<TItem> items, RenderedMarkdown rendered)
   {
      if(rendered == _rendered && ReferenceEquals(items, _items)) return _found;

      (_items, _rendered) = (items, rendered);
      return _found = new PartsByBlock<TShown>(items.Select(_shownWhere).Select(it => (it.Shown, rendered.PartsShowing(it.Range))));
   }
}
