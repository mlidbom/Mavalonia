using Avalonia;
using Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;
using Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts;

///<summary>Lays out rendered markdown from top to bottom.</summary>
class DocumentLayoutBuilder
{
   readonly RenderedMarkdown _rendered;
   readonly MarkdownAppearance _appearance;
   readonly TextLayouts _texts;
   readonly Rect _area;
   readonly List<BlockLayout> _blocks = [];
   readonly List<ContainerDecoration> _decorations = [];
   readonly List<BoxLayout> _boxes = [];
   readonly List<TableLayout> _tables = [];

   ///<summary>Where the next block starts.</summary>
   double _top;

   RenderedBlock? _previous;
   double _bottomOfPrevious;

   DocumentLayoutBuilder(RenderedMarkdown rendered, MarkdownAppearance appearance, TextLayouts texts, double width, Thickness padding)
   {
      _rendered = rendered;
      _appearance = appearance;
      _texts = texts;
      _area = new Rect(0, 0, width, 0).Deflate(new Thickness(padding.Left, 0, padding.Right, 0));
      _top = padding.Top;
   }

   internal static DocumentLayout LayOut(RenderedMarkdown rendered, MarkdownAppearance appearance, TextLayouts texts, double width, Thickness padding)
   {
      var builder = new DocumentLayoutBuilder(rendered, appearance, texts, width, padding);
      builder.LayOutBlocks();
      builder.EndTheBoxesOfCode();
      return new DocumentLayout(rendered, builder._blocks, builder._decorations, builder._boxes, builder._tables, new Size(width, builder._top + padding.Bottom), widthOfTheBlocks: builder.RightOfTheBlocks + padding.Right, widthForTheButtons: builder.RightOfTheButtons + padding.Right);
   }

   double RightOfTheBlocks => _blocks.SelectMany(it => it.Below.Prepend(it)).Select(it => it.RightOfWhatItShows).DefaultIfEmpty(_area.Left).Max();
   double RightOfTheButtons => _blocks.Select(RightOfTheButtonsOf).DefaultIfEmpty(_area.Left).Max();

   ///<summary>How far to the right the buttons of <paramref name="block"/> need room, with the caption of its diagram beside them, also when there's no room for that.</summary>
   double RightOfTheButtonsOf(BlockLayout block) => WidthOfTheButtonsOf(block.Block) is {} width ? (block.Caption?.StartOfTheButtonsBesideIt ?? block.Bounds.Left) + width : _area.Left;

   ///<summary>As browsers and GitHub leave between paragraphs, so that markdown looks the same here as where it's read elsewhere.</summary>
   double SpaceBetweenBlocks => _appearance.Ems(1);

   ///<summary>As GitHub leaves.</summary>
   double SpaceAboveAHeading => _appearance.Ems(1.5);

   double SpaceBetweenListItems => _appearance.Scaled(3);
   double IndentationInAQuote => _appearance.Scaled(16);
   double SmallestIndentationInAListItem => _appearance.Scaled(24);
   double SpaceAfterAMarker => _appearance.Scaled(5);
   double PaddingOfCode => _appearance.Scaled(8);
   double SpaceAboveWhatIsBelowABlock => _appearance.Scaled(4);
   double NarrowestText => _appearance.Scaled(40);

   ///<summary>
   /// Where the lines of a text that starts at <paramref name="left"/> end, unless there's no room before it for <see cref="NarrowestText"/>.<br/>
   /// They may be as long as those of any other text, so text that is indented ends as much further to the right. Code, images and tables go on to where the area ends.
   ///</summary>
   double RightOfTextStartingAt(double left) => Math.Min(_area.Right, left + _texts.MaxLineWidth);

   double RightOfTheWidestText => _blocks.Where(it => it.Block is not (CodeBlock or TableCell)).Select(it => it.RightOfItsLinesWithin(RightOfTextStartingAt(it.Bounds.Left))).DefaultIfEmpty(_area.Left).Max();

   void LayOutBlocks()
   {
      foreach(var block in _rendered.Blocks)
      {
         if(block is not TableCell cell) LayOut(block);
         else if(cell == cell.Table.FirstCell) LayOut(cell.Table);

         _previous = block;
      }
   }

   ///<summary>Has the box of each <see cref="CodeBlock"/>, also of each diagram, end where the widest text does, or after its own code when that goes further to the right, and that of each <see cref="DiagramErrorBlock"/> after its own text. To be done once all blocks are laid out, as the widest text may be after the code.</summary>
   void EndTheBoxesOfCode()
   {
      var rightOfTheWidestText = RightOfTheWidestText;
      foreach(var (index, block) in _blocks.Index().ToList()) _blocks[index] = WithItsBoxEnded(block).WithBelow([..block.Below.Select(WithItsBoxEnded)]);

      BlockLayout WithItsBoxEnded(BlockLayout block) => block.Block switch
      {
         CodeBlock => block.EndingAt(Math.Max(rightOfTheWidestText, block.RightOfItsLinesWithin(_area.Right))),
         DiagramErrorBlock => block.EndingAt(block.RightOfItsLinesWithin(_area.Right)),
         _ => block
      };
   }

   void LayOut(RenderedBlock block)
   {
      LeaveSpaceBefore(block);

      var caption = CaptionOf(block);
      var spaceAbove = SpaceAbove(block, caption);
      _top += spaceAbove;
      var alone = LayOutAtTheTop(block);
      var withoutSpaceBelow = alone.With(LayOutBelow(_appearance.ShownBelow(block)), caption, spaceAbove);
      var layout = withoutSpaceBelow.WithSpaceBelow(SpaceBelow(withoutSpaceBelow));
      _blocks.Add(layout);
      _top += layout.SpaceBelow;
      if(block is TaskParagraph task) LayOutTheBoxOf(task, layout);
      DecorateContainersOf(block, layout.StartOfFirstLine.Y, layout.BaselineOfTheFirstLine);
   }

   ///<summary>Lays out the box of <paramref name="task"/> before <paramref name="text"/>, the first line of its text.</summary>
   void LayOutTheBoxOf(TaskParagraph task, BlockLayout text)
   {
      var width = _texts.WidthOfTheBoxBeforeTheTextOf(task);
      var bounds = new Rect(text.Bounds.Left - width, text.Bounds.Top, width, text.HeightOfTheFirstLine);
      _boxes.Add(new BoxLayout(task, _texts.BoxOf(task), bounds, text.BaselineOfTheFirstLine));
   }

   ///<summary>Null when <paramref name="block"/> describes no diagram, or one of a type that isn't known.</summary>
   CaptionOfABlock? CaptionOf(RenderedBlock block) =>
      block is CodeBlock { DescribesDiagram: true } code && MermaidDiagramTypes.Of(code.Text.Value) is {} type ? new CaptionOfABlock(_texts.OfCaption(type), LeftOf(block), _area.Right, WidthOfTheButtonsOf(block)) : null;

   ///<summary>The width that the buttons of <paramref name="block"/> need. Null when it has none, as in an editor.</summary>
   double? WidthOfTheButtonsOf(RenderedBlock block) => block is CodeBlock { HasCode: true } code && _appearance.SpaceForCodeBlockButtons > 0 ? _appearance.WidthOfTheButtonsOf(code) : null;

   ///<summary>The room for the buttons of <paramref name="block"/>, and for <paramref name="caption"/> when that's beside them.</summary>
   double SpaceAbove(RenderedBlock block, CaptionOfABlock? caption) => WidthOfTheButtonsOf(block) is null ? 0 : Math.Max(_appearance.SpaceForCodeBlockButtons, caption?.SpaceAbove ?? 0);

   ///<summary>
   /// The room below <paramref name="block"/> for its <see cref="BlockLayout.Caption"/>, when that's shown there. While its diagram is outdated, no less than the caption of that had:<br/>
   /// the code may say another type by now, or none that is known, and what is below stays where it is while a person writes.
   ///</summary>
   double SpaceBelow(BlockLayout block)
   {
      var captionOfTheDiagram = block.DiagramOrOutdatedOne is {} diagram ? CaptionOf(diagram.Block) : null;
      return Math.Max(block.Caption?.SpaceBelow(block) ?? 0, captionOfTheDiagram?.SpaceBelow(block) ?? 0);
   }

   ///<summary>Lays out what is <see cref="BlockLayout.Below"/> a block, each under the one before, but for why the diagram before it is outdated: over that, so that nothing below moves when it comes and goes while a person writes.</summary>
   IReadOnlyList<BlockLayout> LayOutBelow(IReadOnlyList<RenderedBlock> blocks)
   {
      var below = new List<BlockLayout>();
      foreach(var block in blocks) below.Add(below is [.., { Block: DiagramBlock } diagram] ? LayOutOver(diagram, block) : LayOutUnderWhatIsBefore(block));
      return below;

      BlockLayout LayOutUnderWhatIsBefore(RenderedBlock block)
      {
         _top += SpaceAboveWhatIsBelowABlock;
         return LayOutAtTheTop(block);
      }

      BlockLayout LayOutOver(BlockLayout diagram, RenderedBlock block)
      {
         var over = LayOutAt(diagram.Bounds.TopLeft, block);
         _top = Math.Max(_top, over.Bounds.Bottom);
         var mostOfTheDiagramIsSeen = diagram.Bounds.Bottom - over.Bounds.Bottom >= over.Bounds.Height;
         return mostOfTheDiagramIsSeen ? over : over.CoveringTheHeightOf(diagram); // What little is seen of it otherwise shows nothing, but looks like a step in the box.
      }
   }

   ///<summary>Lays out <paramref name="block"/> where the next block starts, and has that start after it.</summary>
   BlockLayout LayOutAtTheTop(RenderedBlock block)
   {
      var layout = LayOutAt(new Point(LeftOf(block), _top), block);
      _top = layout.Bounds.Bottom;
      return layout;
   }

   ///<summary>A visualization of code has space around it of its own.</summary>
   double PaddingOf(RenderedBlock block) => _appearance.CodeSheet is null && block is CodeBlock and not VisualizedCodeBlock or DiagramErrorBlock ? PaddingOfCode : 0;

   BlockLayout LayOutAt(Point topLeft, RenderedBlock block)
   {
      var left = topLeft.X;
      var padding = PaddingOf(block);
      var rightOfText = RightOfTextStartingAt(left);
      var rightOfLines = block is CodeBlock ? _area.Right : rightOfText;
      var text = _texts.Of(block, new WidthLimits(OfLines: rightOfLines - left - 2 * padding, OfImages: _area.Right - left - 2 * padding).AtLeast(NarrowestText));
      var right = Math.Min(_area.Right, Math.Max(rightOfText, left + text.WidthIncludingTrailingWhitespace + 2 * padding));
      var bounds = new Rect(topLeft, new Size(Math.Max(0, right - left), text.Height + 2 * padding));

      return new BlockLayout(block, bounds, text, originOfText: bounds.TopLeft + new Point(padding, padding), _appearance);
   }

   void LayOut(Table table)
   {
      LeaveSpaceBefore(table.FirstCell);

      var topLeft = new Point(LeftOf(table.FirstCell), _top);
      var tableLayout = new TableLayout(table, _appearance, _texts, topLeft, _area.Right - topLeft.X);

      _tables.Add(tableLayout);
      _blocks.AddRange(tableLayout.Cells);
      _top = tableLayout.Bottom;
      DecorateContainersOf(table.FirstCell, topLeft.Y, baseline: tableLayout.BaselineOfTheFirstRow);
   }

   void LeaveSpaceBefore(RenderedBlock block)
   {
      _bottomOfPrevious = _top;
      if(_appearance.CodeSheet is {} codeSheet) _top += codeSheet.GetSpaceAbove(block);
      else if(_previous is not null) _top += block.IsTheNextItemOfAListAfter(_previous) ? SpaceBetweenListItems : block is Heading ? SpaceAboveAHeading : SpaceBetweenBlocks;
   }

   ///<summary>Where the text of <paramref name="block"/>, or the box that code is in, starts: that of a task after its box.</summary>
   double LeftOf(RenderedBlock block) => LeftInside(block.Containers.OutermostFirst) + _texts.WidthOfTheBoxBeforeTheTextOf(block);

   double LeftInside(IEnumerable<BlockContainer> containers) => _area.Left + containers.Sum(IndentationIn);

   double IndentationIn(BlockContainer container) => container switch
   {
      Quote => IndentationInAQuote,
      ListItem { ShownNumber: {} shownNumber } => Math.Max(SmallestIndentationInAListItem, _texts.OfListMarker(shownNumber).Width + SpaceAfterAMarker),
      _ => SmallestIndentationInAListItem
   };

   void DecorateContainersOf(RenderedBlock block, double topOfText, double baseline)
   {
      foreach(var (depth, container) in block.Containers.OutermostFirst.Index())
      {
         var around = block.Containers.OutermostFirst.Take(depth).ToList();
         var isTheFirstBlockInside = _previous?.IsInside(container) != true;

         if(container is Quote quote) AddBarOf(quote, LeftInside(around), top: isTheFirstBlockInside ? topOfText : _bottomOfPrevious);
         else if(container is ListItem item && isTheFirstBlockInside) AddMarkerOf(item, block.Containers, baseline);
      }
   }

   void AddBarOf(Quote quote, double left, double top) =>
      _decorations.Add(new ContainerDecoration.QuoteBar(new Rect(left + _appearance.Scaled(2), top, _appearance.Scaled(3), _top - top), quote is Alert alert ? _appearance.BrushOf(alert) : _appearance.LineBrush));

   ///<summary>Adds the marker of <paramref name="item"/>, one of the <paramref name="containers"/> of the first block inside it.</summary>
   void AddMarkerOf(ListItem item, BlockContainers containers, double baseline)
   {
      var marker = _texts.OfListMarker(containers.MarkerOf(item));
      _decorations.Add(new ContainerDecoration.ListMarker(marker, new Point(LeftInside(containers.Around(item).OutermostFirst) + IndentationIn(item) - SpaceAfterAMarker, baseline - marker.Baseline)));
   }
}
