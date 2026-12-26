using Avalonia;
using Avalonia.Media;
using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Controls.Links;
using Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts;

///<summary>Where everything that is rendered is drawn.</summary>
class DocumentLayout
{
   readonly RenderedMarkdown _rendered;
   readonly IReadOnlyList<BlockLayout> _blocks;
   readonly IReadOnlyList<ContainerDecoration> _decorations;

   internal DocumentLayout(RenderedMarkdown rendered, IReadOnlyList<BlockLayout> blocks, IReadOnlyList<ContainerDecoration> decorations, Size size, double widthOfWhatItShows)
   {
      _rendered = rendered;
      _blocks = blocks;
      _decorations = decorations;
      Size = size;
      WidthOfWhatItShows = Math.Min(size.Width, widthOfWhatItShows);
   }

   internal Size Size { get; }

   ///<summary>How wide it needs to be to show what it shows as it does: as wide as it's laid out, or less when none of its lines is that long.</summary>
   internal double WidthOfWhatItShows { get; }

   internal bool IsOf(RenderedMarkdown rendered, double width) => _rendered == rendered && Size.Width.Equals(width);

   ///<summary>Draws what is in <paramref name="viewport"/>, with the backgrounds of <paramref name="highlights"/>, and <paramref name="links"/>, the uppermost last of each, as they are in the blocks that it shows.</summary>
   internal void Draw(DrawingContext context, SourceRange? selected, PartsByBlock<IBrush> highlights, PartsByBlock<LinkOfTheApplication> links, Rect viewport)
   {
      var visible = _blocks.Where(it => it.BoundsWithWhatIsBelow.Intersects(viewport)).ToList();

      foreach(var decoration in _decorations.Where(it => it.Bounds.Intersects(viewport))) decoration.Draw(context);
      foreach(var block in visible) block.DrawBackground(context);
      foreach(var block in visible)
         foreach(var (background, part) in HighlightsBehind(block.Block, highlights)) block.DrawHighlight(context, part, background);
      if(selected is {} range)
         foreach(var block in visible) block.DrawSelection(context, range);

      foreach(var block in visible) block.DrawText(context, viewport, StretchesIn(block.Block, links));
      foreach(var block in visible) block.DrawWhatIsBelow(context, viewport);
   }

   ///<summary>Of those behind a diagram, only the uppermost: each is behind all of it, so that many seen through one another would hide what is under them.</summary>
   static IEnumerable<(IBrush Background, PartOfABlock Part)> HighlightsBehind(RenderedBlock block, PartsByBlock<IBrush> highlights) => block is DiagramBlock ? highlights.In(block).TakeLast(1) : highlights.In(block);

   ///<summary>The stretches of <paramref name="block"/> that <paramref name="links"/> are drawn over.</summary>
   static LinkedStretches StretchesIn(RenderedBlock block, PartsByBlock<LinkOfTheApplication> links) =>
      LinkedStretches.Of(links.In(block).Select(it => new LinkedStretches.Stretch(it.Part.Start, it.Part.End, it.Item.Looks)));

   BlockLayout LayoutOf(RenderedBlock block) => _blocks.First(it => it.Block == block);

   ///<inheritdoc cref="BlockLayout.CaretAt(Caret)"/>
   internal Rect CaretAt(Caret caret) => LayoutOf(caret.Block).CaretAt(caret);

   internal Point StartOfTheFirstLine => _blocks[0].StartOfFirstLine;

   internal RenderedPosition PositionNearestTo(Point point) => _blocks.MinBy(it => DistanceBetween(it.BoundsWithWhatIsBelow, point))!.PositionNearestTo(point);

   ///<summary>Where a part of a block is: a rectangle for each line of it.</summary>
   internal IEnumerable<Rect> BoundsOf(PartOfABlock part) => LayoutOf(part.Block).BoundsOf(part);

   ///<summary>Each block that has code, and so buttons for it, and how far to the left those can start, after the caption of a diagram.</summary>
   internal IEnumerable<(CodeBlock Block, double StartOfItsButtons)> CodeBlocks => _blocks.Where(it => it.Block is CodeBlock { HasCode: true }).Select(it => ((CodeBlock)it.Block, it.Bounds.Left + (it.CaptionOfItsDiagram?.WidthBesideTheButtons ?? 0)));

   ///<summary>The caption of the diagram at <paramref name="point"/>, where it's shown: see <see cref="CaptionOfABlock.Place"/>. Null when none is there.</summary>
   ///<param name="point">Where the pointer is.</param>
   ///<param name="right">How far to the right there's room.</param>
   ///<param name="widthOfTheButtonsOf">The room that the buttons of a block need.</param>
   internal PlacedCaption? CaptionAt(Point point, double right, Func<CodeBlock, double> widthOfTheButtonsOf) =>
      _blocks.FirstOrDefault(it => it.CaptionOfItsDiagram?.IsShownAt(point) == true) is { CaptionOfItsDiagram: {} caption, Block: CodeBlock code } ? caption.Place(right, widthOfTheButtonsOf(code)) : null;

   ///<summary>The code whose buttons are shown while the pointer is at <paramref name="point"/>, and where the code itself is drawn.</summary>
   internal (CodeBlock Block, Rect Bounds)? CodeAt(Point point) =>
      _blocks.FirstOrDefault(it => it.ShowsItsButtonsAt(point)) is {} layout ? ((CodeBlock)layout.Block, layout.Bounds) : null;

   ///<summary>The code of the diagram at <paramref name="point"/>, when that is drawn smaller than it is. Null when no such diagram is there.</summary>
   internal CodeBlock? CodeOfTheDiagramMadeSmallerAt(Point point) => _blocks.Where(it => it.ShowsADiagramMadeSmallerAt(point)).Select(it => (CodeBlock)it.Block).FirstOrDefault();

   ///<summary>
   /// Where what can be clicked at <paramref name="point"/> leads: a link of the markdown, or else an image, or else the last of <paramref name="links"/> there.
   /// Null when none is there.
   ///</summary>
   internal string? TargetAt(Point point, PartsByBlock<LinkOfTheApplication> links) =>
      _blocks.FirstOrDefault(it => it.Bounds.Contains(point)) is {} block ? block.TargetAt(point) ?? TargetOfTheLinkAt(point, block, links) : null;

   ///<inheritdoc cref="BlockLayout.CodeInclusionAt"/>
   internal CodeInclusion? CodeInclusionAt(Point point) => _blocks.Select(it => it.CodeInclusionAt(point)).FirstOrDefault(it => it is not null);

   static string? TargetOfTheLinkAt(Point point, BlockLayout block, PartsByBlock<LinkOfTheApplication> links) =>
      links.In(block.Block).Where(it => block.Shows(it.Part, point)).Select(it => it.Item.Target).LastOrDefault();

   ///<summary>What is to the left or right of a point is nearer to it than what is above or below, however far away: tuples are compared by what comes first in them first.</summary>
   static (double Vertical, double Horizontal) DistanceBetween(Rect bounds, Point point) =>
      (Vertical: Math.Max(0, Math.Max(bounds.Top - point.Y, point.Y - bounds.Bottom)),
       Horizontal: Math.Max(0, Math.Max(bounds.Left - point.X, point.X - bounds.Right)));

   internal LineLayout LineOf(RenderedPosition position) => LayoutOf(position.Block).LineOf(position.Index);

   ///<summary>The line above that of <paramref name="position"/> that is nearest to <paramref name="x"/>. Null when there is none above.</summary>
   internal LineLayout? LineAbove(RenderedPosition position, double x)
   {
      var above = LinesWhere(it => it.Center.Y < LineOf(position).Bounds.Top);
      return above.Count == 0 ? null : NearestTo(x, above.Where(it => it.Bounds.Bottom > above.Max(line => line.Bounds.Bottom) - it.Bounds.Height / 2));
   }

   ///<summary>The line below that of <paramref name="position"/> that is nearest to <paramref name="x"/>. Null when there is none below.</summary>
   internal LineLayout? LineBelow(RenderedPosition position, double x)
   {
      var below = LinesWhere(it => it.Center.Y > LineOf(position).Bounds.Bottom);
      return below.Count == 0 ? null : NearestTo(x, below.Where(it => it.Bounds.Top < below.Min(line => line.Bounds.Top) + it.Bounds.Height / 2));
   }

   List<LineLayout> LinesWhere(Func<Rect, bool> condition) => [.._blocks.SelectMany(it => it.Lines).Where(it => condition(it.Bounds))];

   static LineLayout NearestTo(double x, IEnumerable<LineLayout> lines) => lines.MinBy(it => Math.Max(0, Math.Max(it.Bounds.Left - x, x - it.Bounds.Right)))!;
}
