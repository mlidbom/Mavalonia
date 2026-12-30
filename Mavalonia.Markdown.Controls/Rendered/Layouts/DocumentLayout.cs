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
   readonly IReadOnlyList<BoxLayout> _boxes;
   readonly IReadOnlyList<TableLayout> _tables;

   internal DocumentLayout(RenderedMarkdown rendered, IReadOnlyList<BlockLayout> blocks, IReadOnlyList<ContainerDecoration> decorations, IReadOnlyList<BoxLayout> boxes, IReadOnlyList<TableLayout> tables, Size size, double widthOfTheBlocks, double widthForTheButtons)
   {
      _rendered = rendered;
      _blocks = blocks;
      _decorations = decorations;
      _boxes = boxes;
      _tables = tables;
      Size = size;
      WidthForTheButtons = widthForTheButtons;
      WidthOfWhatItShows = Math.Min(size.Width, Math.Max(widthOfTheBlocks, widthForTheButtons));
   }

   internal Size Size { get; }

   ///<summary>
   /// How wide it needs to be to show what it shows as it does, also what is shown only while the pointer is there, such as the buttons of code:<br/>
   /// as wide as it's laid out, or less when none of its lines is that long.
   ///</summary>
   internal double WidthOfWhatItShows { get; }

   ///<summary>How wide it needs to be for the buttons of all its code, with the caption of a diagram beside them. More than it's laid out when there's no room for that.</summary>
   internal double WidthForTheButtons { get; }

   internal bool IsOf(RenderedMarkdown rendered, double width) => _rendered == rendered && Size.Width.Equals(width);

   ///<summary>Draws what is in <paramref name="viewport"/>, with the backgrounds of <paramref name="highlights"/>, and <paramref name="links"/>, the uppermost last of each, as they are in the blocks that it shows, and with <paramref name="misspelledWords"/> marked.</summary>
   internal void Draw(DrawingContext context, SourceRange? selected, PartsByBlock<IBrush> highlights, PartsByBlock<LinkOfTheApplication> links, PartsByBlock<SourceRange> misspelledWords, Rect viewport)
   {
      var visible = _blocks.Where(it => it.BoundsWithWhatIsBelow.Intersects(viewport)).ToList();

      foreach(var decoration in _decorations.Where(it => it.Bounds.Intersects(viewport))) decoration.Draw(context);
      foreach(var box in _boxes.Where(it => it.Bounds.Intersects(viewport))) box.Draw(context);
      foreach(var block in visible) block.DrawBackground(context);
      foreach(var block in visible)
         foreach(var (background, part) in HighlightsBehind(block, highlights, viewport)) block.DrawHighlight(context, part, background);
      if(selected is {} range)
         foreach(var block in visible) block.DrawSelection(context, range);

      foreach(var block in visible) block.DrawText(context, viewport, StretchesIn(block.Block, links));
      foreach(var block in visible)
         foreach(var (_, word) in misspelledWords.In(block.Block)) block.MarkAsMisspelled(context, word);
      if(selected is {} rangeOverObjects)
         foreach(var block in visible) block.DrawSelectionOverObjects(context, rangeOverObjects);

      foreach(var block in visible) block.DrawWhatIsBelow(context, viewport);
   }

   ///<summary>Those behind what is in <paramref name="viewport"/> of <paramref name="block"/>.</summary>
   ///<remarks>There may be thousands behind the rest of it, such as in a long diff, and it takes far longer to find where each of them is than to draw the few that are seen.</remarks>
   static IEnumerable<(IBrush Background, PartOfABlock Part)> HighlightsBehind(BlockLayout block, PartsByBlock<IBrush> highlights, Rect viewport)
   {
      var drawn = block.FindPartIn(viewport);
      return HighlightsBehind(block.Block, highlights).Where(it => it.Part.Overlaps(drawn));
   }

   ///<summary>Of those behind a diagram, only the uppermost: each is behind all of it, so that many seen through one another would hide what is under them. None behind a diff, whose view shows them itself.</summary>
   static IEnumerable<(IBrush Background, PartOfABlock Part)> HighlightsBehind(RenderedBlock block, PartsByBlock<IBrush> highlights) => block switch
   {
      DiagramBlock => highlights.In(block).TakeLast(1),
      DiffBlock => [],
      _ => highlights.In(block)
   };

   ///<summary>The stretches of <paramref name="block"/> that <paramref name="links"/> are drawn over. None of a diff, whose view shows them itself.</summary>
   static LinkedStretches StretchesIn(RenderedBlock block, PartsByBlock<LinkOfTheApplication> links) =>
      LinkedStretches.Of((block is DiffBlock ? [] : links.In(block)).Select(it => new LinkedStretches.Stretch(it.Part.Start, it.Part.End, it.Item.Looks)));

   BlockLayout LayoutOf(RenderedBlock block) => _blocks.First(it => it.Block == block);

   ///<inheritdoc cref="BlockLayout.CaretAt(Caret)"/>
   internal Rect CaretAt(Caret caret) => LayoutOf(caret.Block).CaretAt(caret);

   ///<summary>Where all of <paramref name="block"/> is.</summary>
   internal Rect BoundsOf(RenderedBlock block) => LayoutOf(block).Bounds;

   internal Point StartOfTheFirstLine => _blocks[0].StartOfFirstLine;

   internal RenderedPosition PositionNearestTo(Point point) => _blocks.MinBy(it => DistanceBetween(it.BoundsWithWhatIsBelow, point))!.PositionNearestTo(point);

   ///<inheritdoc cref="BlockLayout.PositionOfTheObjectAt"/>
   internal RenderedPosition? PositionOfTheObjectAt(Point point) => _blocks.FirstOrDefault(it => it.Bounds.Contains(point))?.PositionOfTheObjectAt(point);

   ///<inheritdoc cref="BlockLayout.HasADrawnLinkAt"/>
   internal bool HasADrawnLinkAt(Point point) => _blocks.FirstOrDefault(it => it.Bounds.Contains(point))?.HasADrawnLinkAt(point) == true;

   ///<summary>Where a part of a block is: a rectangle for each line of it.</summary>
   internal IEnumerable<Rect> BoundsOf(PartOfABlock part) => LayoutOf(part.Block).BoundsOf(part);

   ///<summary>The caption that is shown while the pointer is at <paramref name="point"/>, that of the diagram there. Null when none is there.</summary>
   internal PlacedCaption? CaptionAt(Point point) => _blocks.FirstOrDefault(it => it.ShowsItsCaptionAt(point)) is {} block ? block.Caption?.PlaceAt(block) : null;

   ///<summary>The code of the diagram whose caption is shown while the pointer is at <paramref name="point"/>. Null when none is there.</summary>
   internal CodeBlock? CodeOfTheCaptionAt(Point point) => (CodeBlock?)_blocks.FirstOrDefault(it => it.ShowsItsCaptionAt(point))?.Block;

   ///<summary>The code whose buttons are shown while the pointer is at <paramref name="point"/>, also code that is shown below the line that includes it. Null when none is there.</summary>
   internal PlacedCode? CodeAt(Point point) =>
      _blocks.SelectMany(it => it.Below.Prepend(it)).FirstOrDefault(it => it.ShowsItsButtonsAt(point)) is {} layout ? new PlacedCode((CodeBlock)layout.Block, layout.Bounds, layout.StartOfItsButtons) : null;

   ///<summary>The code of the diagram at <paramref name="point"/>, when that is drawn smaller than it is. Null when no such diagram is there.</summary>
   internal CodeBlock? CodeOfTheDiagramMadeSmallerAt(Point point) => _blocks.Where(it => it.ShowsADiagramMadeSmallerAt(point)).Select(it => (CodeBlock)it.Block).FirstOrDefault();

   ///<summary>
   /// Where what can be clicked at <paramref name="point"/> leads: a link of the markdown, or else an image, or else the last of <paramref name="links"/> there.
   /// Null when none is there.
   ///</summary>
   internal LinkDestination? FindDestination(Point point, PartsByBlock<LinkOfTheApplication> links)
   {
      if(_blocks.FirstOrDefault(it => it.Bounds.Contains(point)) is not {} block) return null;
      return block.TargetAt(point) is {} target ? LinkDestination.From(target) : FindDestination(point, block, links);
   }

   ///<inheritdoc cref="BlockLayout.CodeInclusionAt"/>
   internal CodeInclusion? CodeInclusionAt(Point point) => _blocks.Select(it => it.CodeInclusionAt(point)).FirstOrDefault(it => it is not null);

   static LinkDestination? FindDestination(Point point, BlockLayout block, PartsByBlock<LinkOfTheApplication> links) =>
      links.In(block.Block).Where(it => block.Shows(it.Part, point)).Select(it => (LinkDestination?)it.Item.Destination).LastOrDefault();

   ///<summary>The task whose box is at <paramref name="point"/>. Null when none is.</summary>
   internal TaskParagraph? TaskWhoseBoxIsAt(Point point) => _boxes.FirstOrDefault(it => it.Bounds.Contains(point))?.Task;

   ///<summary>The table at <paramref name="point"/>, or that has <paramref name="point"/> no more than <paramref name="margin"/> above it or to the left of it. Null when none does.</summary>
   internal TableLayout? FindTable(Point point, double margin) => _tables.FirstOrDefault(it => it.Bounds.Inflate(new Thickness(margin, margin, 0, 0)).Contains(point));

   ///<summary>Whether <paramref name="table"/> is one of those that it lays out.</summary>
   internal bool HasTable(TableLayout table) => _tables.Contains(table);

   ///<summary>The cell of a table at <paramref name="point"/>. Null when none is there.</summary>
   internal TableCell? FindTableCell(Point point) => _blocks.FirstOrDefault(it => it.Block is TableCell && it.Bounds.Contains(point))?.Block as TableCell;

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
