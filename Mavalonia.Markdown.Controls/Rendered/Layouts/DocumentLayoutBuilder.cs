using Avalonia;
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
      return new DocumentLayout(rendered, builder._blocks, builder._decorations, new Size(width, builder._top + padding.Bottom), builder.RightOfWhatIsShown + padding.Right);
   }

   double RightOfWhatIsShown => _blocks.Select(it => it.RightOfWhatItShows).DefaultIfEmpty(_area.Left).Max();

   ///<summary>As browsers and GitHub leave between paragraphs, so that markdown looks the same here as where it's read elsewhere.</summary>
   double SpaceBetweenBlocks => _appearance.Ems(1);

   ///<summary>As GitHub leaves.</summary>
   double SpaceAboveAHeading => _appearance.Ems(1.5);

   double SpaceBetweenListItems => _appearance.Scaled(3);
   double IndentationInAQuote => _appearance.Scaled(16);
   double SmallestIndentationInAListItem => _appearance.Scaled(24);
   double SpaceAfterAMarker => _appearance.Scaled(5);
   double PaddingOfCode => _appearance.Scaled(8);
   double SpaceBetweenALineAndTheCodeBelowIt => _appearance.Scaled(4);
   double NarrowestText => _appearance.Scaled(40);

   ///<summary>Where the lines of text end, unless what they're in leaves them no room before it. Code, images and tables go on to where the area ends.</summary>
   double RightOfText => Math.Min(_area.Right, _area.Left + _texts.MaxLineWidth);

   double RightOfTheWidestText => _blocks.Where(it => it.Block is not (CodeBlock or TableCell)).Select(it => it.RightOfItsLinesWithin(RightOfText)).DefaultIfEmpty(_area.Left).Max();

   void LayOutBlocks()
   {
      foreach(var block in _rendered.Blocks)
      {
         if(block is not TableCell cell) LayOut(block);
         else if(cell == cell.Table.FirstCell) LayOut(cell.Table);

         _previous = block;
      }
   }

   ///<summary>Has the box of each <see cref="CodeBlock"/> end where the widest text does, or after its own code when that goes further to the right. To be done once all blocks are laid out, as the widest text may be after the code.</summary>
   void EndTheBoxesOfCode()
   {
      var rightOfTheWidestText = RightOfTheWidestText;
      foreach(var (index, block) in _blocks.Index().ToList())
      {
         if(block.Block is CodeBlock) _blocks[index] = WithItsBoxEnded(block);
         else if(block.CodeBelow is {} code) _blocks[index] = block.WithCodeBelow(WithItsBoxEnded(code));
      }

      BlockLayout WithItsBoxEnded(BlockLayout code) => code.EndingAt(Math.Max(rightOfTheWidestText, code.RightOfItsLinesWithin(_area.Right)));
   }

   void LayOut(RenderedBlock block)
   {
      LeaveSpaceBefore(block);
      if(block is CodeBlock) _top += _appearance.SpaceForCodeBlockButtons;

      var layout = AtTheTop(block);
      _top = layout.Bounds.Bottom;
      if(block is CodeInclusionLine line && _appearance.CodeBelow(line) is {} code) layout = layout.WithCodeBelow(LayOutBelowTheLine(code));

      _blocks.Add(layout);
      DecorateContainersOf(block, layout.StartOfFirstLine.Y, layout.BaselineOfTheFirstLine);
   }

   BlockLayout LayOutBelowTheLine(IncludedCodeBlock code)
   {
      _top += SpaceBetweenALineAndTheCodeBelowIt;
      var layout = AtTheTop(code);
      _top = layout.Bounds.Bottom;
      return layout;
   }

   ///<summary>The layout of <paramref name="block"/> where the next block starts.</summary>
   BlockLayout AtTheTop(RenderedBlock block)
   {
      var left = LeftOf(block);
      var padding = block is CodeBlock ? PaddingOfCode : 0;
      var rightOfLines = block is CodeBlock ? _area.Right : RightOfText;
      var text = _texts.Of(block, new WidthLimits(OfLines: rightOfLines - left - 2 * padding, OfImages: _area.Right - left - 2 * padding).AtLeast(NarrowestText));
      var right = Math.Min(_area.Right, Math.Max(RightOfText, left + text.WidthIncludingTrailingWhitespace + 2 * padding));
      var bounds = new Rect(left, _top, Math.Max(0, right - left), text.Height + 2 * padding);

      return new BlockLayout(block, bounds, text, originOfText: bounds.TopLeft + new Point(padding, padding), _appearance);
   }

   void LayOut(Table table)
   {
      LeaveSpaceBefore(table.FirstCell);

      var topLeft = new Point(LeftOf(table.FirstCell), _top);
      var tableLayout = new TableLayout(table, _appearance, _texts, topLeft, _area.Right - topLeft.X);

      _blocks.AddRange(tableLayout.Cells);
      _top = tableLayout.Bottom;
      DecorateContainersOf(table.FirstCell, topLeft.Y, baseline: tableLayout.BaselineOfTheFirstRow);
   }

   void LeaveSpaceBefore(RenderedBlock block)
   {
      _bottomOfPrevious = _top;
      if(_previous is not null) _top += block.IsTheNextItemOfAListAfter(_previous) ? SpaceBetweenListItems : block is Heading ? SpaceAboveAHeading : SpaceBetweenBlocks;
   }

   double LeftOf(RenderedBlock block) => LeftInside(block.Containers.OutermostFirst);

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
