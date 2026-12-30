using System.Collections.Immutable;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>What the application draws in place of links in a <see cref="RenderedMarkdownView"/>. It's asked for each <see cref="LinkToDraw"/> once.</summary>
sealed class LinkDrawings
{
   readonly Func<LinkToDraw, LinkDrawing?> _draw;
   readonly Dictionary<LinkToDraw, LinkDrawing?> _drawings = [];

   ///<param name="draw">The application's <see cref="RenderedMarkdownView.DrawLink"/>.</param>
   internal LinkDrawings(Func<LinkToDraw, LinkDrawing?> draw) => _draw = draw;

   ///<summary>Null for a link that the application doesn't draw.</summary>
   internal LinkDrawing? Of(LinkToDraw link)
   {
      if(!_drawings.TryGetValue(link, out var drawing)) _drawings[link] = drawing = _draw(link);
      return drawing;
   }

   ///<summary>The <see cref="Link.Target"/> of each link in <paramref name="rendered"/> that the application draws: of those that it has given a drawing of every link to, whatever its text and its font size are.</summary>
   ///<param name="rendered">What the links are in.</param>
   ///<param name="appearance">Says the font size that each is to be drawn in.</param>
   internal ImmutableHashSet<string> FindDrawnLinks(RenderedMarkdown rendered, MarkdownAppearance appearance)
   {
      var links = from block in rendered.Blocks
                  from link in block.Text.Objects.OfType<DrawableLink>()
                  select (Target: link.Address, IsDrawn: Of(appearance.LinkToDraw(link, block)) is not null);

      return [..links.GroupBy(it => it.Target, it => it.IsDrawn).Where(it => it.All(isDrawn => isDrawn)).Select(it => it.Key)];
   }
}
