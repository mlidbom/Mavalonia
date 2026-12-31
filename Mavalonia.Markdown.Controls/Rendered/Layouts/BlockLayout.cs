using Avalonia;
using Avalonia.Media;
using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Controls.Differences;
using Mavalonia.Markdown.Controls.Links;
using Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;
using Mavalonia.Markdown.Controls.SpellChecking;
using Mavalonia.Markdown.Diffs;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts;

///<summary>Where a block is drawn, and how.</summary>
class BlockLayout
{
   const double ThicknessOfLines = 1;

   ///<summary>How much the selection may hide of an image or a drawn link that it's drawn over, however little is seen through its brush: from 0 to 1.</summary>
   const double MostThatTheSelectionHidesOfAnObject = 0.5;

   ///<summary>How far a highlight goes on around an image or a drawn link that it's behind, where text has a font size of 14: nothing is seen of it behind most of those.</summary>
   const double HighlightAroundAnObject = 3;

   readonly LaidOutText _text;
   readonly Point _originOfText;
   readonly MarkdownAppearance _appearance;

   internal BlockLayout(RenderedBlock block, Rect bounds, LaidOutText text, Point originOfText, MarkdownAppearance appearance)
   {
      Block = block;
      Bounds = bounds;
      _text = text;
      _originOfText = originOfText;
      _appearance = appearance;
   }

   ///<summary>The same as <paramref name="block"/>, but with <paramref name="bounds"/>.</summary>
   BlockLayout(BlockLayout block, Rect bounds) : this(block.Block, bounds, block._text, block._originOfText, block._appearance)
   {
      Below = block.Below;
      Caption = block.Caption;
      SpaceAbove = block.SpaceAbove;
      SpaceBelow = block.SpaceBelow;
   }

   internal RenderedBlock Block { get; }

   ///<summary>Where it is, without what is <see cref="Below"/>.</summary>
   internal Rect Bounds { get; }

   ///<summary>What is shown below the block and isn't of the markdown, the uppermost last: what the block, which is edited, stands for, such as a diagram, or why it stands for none.</summary>
   internal IReadOnlyList<BlockLayout> Below { get; private init; } = [];

   internal Rect BoundsWithWhatIsBelow => Below.Aggregate(Bounds, (all, it) => all.Union(it.Bounds));

   ///<summary>What is told of the diagram that the block describes, while the pointer is at it. Null when it describes none, or one of a type that isn't known.</summary>
   internal CaptionOfABlock? Caption { get; private init; }

   ///<summary>The room above it for what is shown while the pointer is at it: its buttons, and the caption of its diagram beside them. 0 in an editor.</summary>
   internal double SpaceAbove { get; private init; }

   ///<summary>The room below it, and below what is <see cref="Below"/>, for the caption of its diagram. 0 when that's shown elsewhere.</summary>
   internal double SpaceBelow { get; private init; }

   ///<summary>How far to the left its buttons can start: after the caption of its diagram, when that's beside them.</summary>
   internal double StartOfItsButtons => Caption is { IsBesideTheButtons: true } ? Caption.StartOfTheButtonsBesideIt : Bounds.Left;

   ///<summary>The same block in the same place, but for where its <see cref="Bounds"/> end.</summary>
   internal BlockLayout EndingAt(double right) => new(this, Bounds.WithWidth(Math.Max(0, right - Bounds.Left)));

   ///<summary>The same block in the same place, but no lower than <paramref name="other"/>, which starts where it does.</summary>
   internal BlockLayout CoveringTheHeightOf(BlockLayout other) => new(this, Bounds.WithHeight(Math.Max(Bounds.Height, other.Bounds.Height)));

   ///<summary>The same block in the same place, with <paramref name="below"/> as what is <see cref="Below"/>.</summary>
   internal BlockLayout WithBelow(IReadOnlyList<BlockLayout> below) => new(this, Bounds) { Below = below };

   ///<summary>The same block in the same place, with what is shown around it.</summary>
   internal BlockLayout With(IReadOnlyList<BlockLayout> below, CaptionOfABlock? caption, double spaceAbove) => new(this, Bounds) { Below = below, Caption = caption, SpaceAbove = spaceAbove };

   ///<summary>The same block in the same place, with <paramref name="spaceBelow"/> as its <see cref="SpaceBelow"/>.</summary>
   internal BlockLayout WithSpaceBelow(double spaceBelow) => new(this, Bounds) { SpaceBelow = spaceBelow };

   ///<summary>
   /// Whether the buttons of the code, if there is any, are shown while the pointer is at <paramref name="point"/>: on the code or what is <see cref="Below"/> it, or in the space around those where they and the caption are.<br/>
   /// Also to the right of those, as the buttons go on past code that is narrower than they are.
   ///</summary>
   internal bool ShowsItsButtonsAt(Point point) => Block is CodeBlock { HasCode: true } && IsAtOrAround(BoundsWithWhatIsBelow, point);

   ///<summary>Whether the caption of the diagram that the block describes, if there is any, is shown while the pointer is at <paramref name="point"/>: at the diagram, or, while none is drawn of the code as it is, at the code or at why there is none.</summary>
   internal bool ShowsItsCaptionAt(Point point) => Caption is not null && IsAtOrAround(Diagram?.Bounds ?? BoundsWithWhatIsBelow, point);

   ///<summary>Whether <paramref name="point"/> is on <paramref name="bounds"/>, which are of the block or of what is <see cref="Below"/> it, in the <see cref="SpaceAbove"/> or the <see cref="SpaceBelow"/> them, or to the right of any of those.</summary>
   bool IsAtOrAround(Rect bounds, Point point) => point.X >= bounds.Left && point.Y >= bounds.Top - SpaceAbove && point.Y <= bounds.Bottom + SpaceBelow;

   ///<summary>The diagram that the block is shown as, or that is <see cref="Below"/> it. Null when none is drawn of the code as it is now.</summary>
   internal BlockLayout? Diagram => DiagramOrOutdatedOne is { Block: DiagramBlock { IsOutdated: false } } diagram ? diagram : null;

   ///<summary>The <see cref="Diagram"/>, or else the one that was drawn of the code before. Null when none was.</summary>
   internal BlockLayout? DiagramOrOutdatedOne => Below.Prepend(this).FirstOrDefault(it => it.Block is DiagramBlock);

   ///<summary>Where what the block shows is, however far its box goes on to the right: see <see cref="RightOfWhatItShows"/>.</summary>
   internal Rect BoundsOfWhatItShows => Bounds.WithWidth(RightOfWhatItShows - Bounds.Left);

   ///<summary>How far to the right what the block shows reaches: the borders of a cell of a table, or else its widest line, with as much space after it as code has before it.</summary>
   internal double RightOfWhatItShows => Block is TableCell ? Bounds.Right : _originOfText.X + _text.WidthIncludingTrailingWhitespace + (_originOfText.X - Bounds.Left);

   ///<summary>Whether a diagram is at <paramref name="point"/>, in place of the code that describes it or below that, which is drawn smaller than it is, as there's no room for all of its width.</summary>
   internal bool ShowsADiagramMadeSmallerAt(Point point) => Below.Prepend(this).Any(it => it.IsADiagramMadeSmaller && it.Bounds.Contains(point));

   ///<summary>Not when it's outdated: the code describes another now, or none.</summary>
   bool IsADiagramMadeSmaller => Block is DiagramBlock { IsOutdated: false } && _text.HasAnImageMadeSmaller;

   ///<summary>
   /// How far to the right its lines reach where they may go no further than <paramref name="limit"/>. That's <paramref name="limit"/> itself once any of them is wrapped,<br/>
   /// though each ends a little before it: otherwise what is aligned to them would move by a few pixels as text is written.
   ///</summary>
   internal double RightOfItsLinesWithin(double limit) => _text.IsWrapped ? limit : Math.Min(limit, RightOfWhatItShows);

   ///<summary>Draws what is behind the text of the block: the background of code or a diagram, the borders of a cell of a table, the line of a thematic break.</summary>
   ///<remarks>It's drawn before highlights and the selection, which an opaque <see cref="MarkdownAppearance.CodeBackground"/> would otherwise hide.</remarks>
   internal void DrawBackground(DrawingContext context)
   {
      var pen = new Pen(_appearance.LineBrush, ThicknessOfLines);
      switch(Block)
      {
         case DiagramBlock or DiagramErrorBlock: DrawABox(_appearance.BackgroundOfDiagrams); break;
         case CodeBlock:
            DrawABox(_appearance.CodeBackground);
            foreach(var (line, brush) in ChangedLines) context.FillRectangle(brush, line);
            break;
         case TableCell cell: context.DrawRectangle(cell.IsInTheHeader ? _appearance.CodeBackground : null, pen, Bounds); break;
         case ThematicBreak: context.DrawLine(pen, new Point(Bounds.Left, Bounds.Center.Y), new Point(Bounds.Right, Bounds.Center.Y)); break;
      }

      if(Block is not CodeBlock) DrawTheBackgroundOfTheCodeInTheText(context);

      void DrawABox(IBrush background) => context.DrawRectangle(background, null, Bounds, _appearance.Scaled(4), _appearance.Scaled(4));
   }

   ///<summary>The lines of a diff that is shown as it's written that were removed or added, as wide as its box, and what is drawn behind them. None in other blocks, nor where diffs are shown as any other code is.</summary>
   IReadOnlyList<(Rect Bounds, IBrush Brush)> ChangedLines => field ??= _appearance.RecognizesDiffs && Block is CodeBlock { Diff: {} diff } and not VisualizedCodeBlock ? [..FindChangedLines(diff)] : [];

   IEnumerable<(Rect Bounds, IBrush Brush)> FindChangedLines(Diff diff) =>
      from line in Lines
      let changed = diff.FindChangedLine(line.Start.Index)
      where changed is not null
      select (line.Bounds.WithX(Bounds.Left).WithWidth(Bounds.Width), DifferenceColors.GetLineBrush(changed.Value.Kind).GetFor(_appearance.IsDark));

   ///<summary>Draws the background of the code in a line of text, such as <c>`code`</c>. A link that the application draws has none, also when its text is code.</summary>
   void DrawTheBackgroundOfTheCodeInTheText(DrawingContext context)
   {
      foreach(var code in Block.Text.StretchesOfTheSameFormatting.Where(it => it.Formatting.Has(TextFormats.Code) && it.Formatting.InlineObject is null))
         foreach(var rectangle in BoundsOf(PartOf(code))) context.FillRectangle(_appearance.CodeBackground, rectangle);
   }

   ///<summary>Draws that what is between two offsets in the markdown is selected, as far as it is in the block.</summary>
   internal void DrawSelection(DrawingContext context, SourceRange selected)
   {
      if(selected.End < Block.Text.Source.Start || selected.Start > Block.Text.Source.End) return;

      var (start, end) = (Block.Text.IndexAt(selected.Start), Block.Text.IndexAt(selected.End));
      if(end > start)
         foreach(var rectangle in BoundsOf(new PartOfABlock(Block, start, end))) context.FillRectangle(_appearance.SelectionBrush, rectangle);
      else if(Block.Text.IsEmpty)
         context.FillRectangle(_appearance.SelectionBrush, CaretAt(0).WithWidth(_appearance.Scaled(5)));
   }

   ///<summary>Draws over the images and the drawn links that are between two offsets in the markdown that they're selected, which can't be seen behind them. They're seen through it, whatever brush the selection has.</summary>
   internal void DrawSelectionOverObjects(DrawingContext context, SourceRange selected)
   {
      var part = new PartOfABlock(Block, Block.Text.IndexAt(selected.Start), Block.Text.IndexAt(selected.End));
      foreach(var (_, bounds) in ObjectsDrawnIn(part))
         using(context.PushOpacity(OpacityOfTheSelectionOverObjects))
            context.FillRectangle(_appearance.SelectionBrush, bounds);
   }

   ///<summary>What the brush of the selection is drawn with over an object, besides the opacity that it has itself.</summary>
   double OpacityOfTheSelectionOverObjects => Math.Min(1, MostThatTheSelectionHidesOfAnObject / OpacityOf(_appearance.SelectionBrush));

   static double OpacityOf(IBrush brush) => brush.Opacity * (brush is ISolidColorBrush { Color.A: var alpha } ? alpha / 255.0 : 1);

   ///<summary>The images and the drawn links in <paramref name="part"/> of the block, and where they are. A visualization of code isn't one: a diagram can be seen through, and the view of a diff says itself that it's selected.</summary>
   IEnumerable<(DrawnObject Object, Rect Bounds)> ObjectsDrawnIn(PartOfABlock part) =>
      Block is VisualizedCodeBlock ? [] : _text.DrawnObjects.Where(it => it.Object.Start < part.End && it.Object.End > part.Start).Select(it => (it.Object, it.Bounds.Translate(_originOfText)));

   ///<summary>The position right before the image or the drawn link at <paramref name="point"/>. Null when none is there.</summary>
   internal RenderedPosition? PositionOfTheObjectAt(Point point) => ObjectAt(point) is {} drawn ? new RenderedPosition(Block, drawn.Start) : null;

   ///<summary>Whether a link that the application draws is at <paramref name="point"/>.</summary>
   internal bool HasADrawnLinkAt(Point point) => ObjectAt(point) is DrawnLink;

   ///<summary>The image or the drawn link that is on its line at <paramref name="point"/>, which may be above it there. Null when none is.</summary>
   DrawnObject? ObjectAt(Point point) => ObjectsDrawnIn(PartOfABlock.AllOf(Block)).Select(it => it.Object).FirstOrDefault(it => Shows(new PartOfABlock(Block, it.Start, it.End), point));

   PartOfABlock PartOf(StretchOfText stretch) => new(Block, stretch.Start, stretch.Start + stretch.Length);

   ///<summary>Where a part of the block is: a rectangle for each line of it.</summary>
   internal IEnumerable<Rect> BoundsOf(PartOfABlock part) => _text.BoundsOf(part.Start, part.End).Select(it => it.Translate(_originOfText));

   ///<summary>The part of the block whose lines are in <paramref name="viewport"/>, also if only a part of them is.</summary>
   internal PartOfABlock FindPartIn(Rect viewport)
   {
      var (start, end) = _text.FindCharactersBetween(viewport.Top - _originOfText.Y, viewport.Bottom - _originOfText.Y);
      return new PartOfABlock(Block, start, end);
   }

   ///<summary>Draws <paramref name="background"/> behind <paramref name="part"/> of the block, and around the images and the drawn links in it, which would hide it otherwise.</summary>
   internal void DrawHighlight(DrawingContext context, PartOfABlock part, IBrush background)
   {
      var cornersOfText = _appearance.Scaled(2);
      IReadOnlyList<Rect> aroundTheObjects = [..ObjectsDrawnIn(part).Select(it => it.Bounds.Inflate(_appearance.Scaled(HighlightAroundAnObject)))];

      if(aroundTheObjects.Count > 0) DrawAsOne();
      else
         foreach(var rectangle in BoundsOf(part)) context.DrawRectangle(background, null, rectangle, cornersOfText, cornersOfText);

      // A brush that is seen through is no darker then where the rectangles overlap.
      void DrawAsOne()
      {
         var cornersOfAnObject = _appearance.Scaled(5);
         context.DrawGeometry(background, null, new GeometryGroup
         {
            FillRule = FillRule.NonZero,
            Children = [..BoundsOf(part).Select(it => new RectangleGeometry(it, cornersOfText, cornersOfText)), ..aroundTheObjects.Select(it => new RectangleGeometry(it, cornersOfAnObject, cornersOfAnObject))]
         });
      }
   }

   internal void MarkAsMisspelled(DrawingContext context, PartOfABlock word)
   {
      foreach(var rectangle in BoundsOf(word)) WavyUnderline.Draw(context, rectangle, _appearance.FontSize, _appearance.BrushOfErrors);
   }

   ///<summary>Draws what is in <paramref name="viewport"/> of the text, with <paramref name="links"/> drawn as links.</summary>
   internal void DrawText(DrawingContext context, Rect viewport, LinkedStretches links) =>
      _text.Draw(context, _originOfText, new ColoursOfAText(Block is CodeBlock code and not VisualizedCodeBlock ? _appearance.ColoursOf(code) : null, links), viewport);

   ///<summary>Draws what is in <paramref name="viewport"/> of what is <see cref="Below"/>, each with its background over the one before.</summary>
   internal void DrawWhatIsBelow(DrawingContext context, Rect viewport)
   {
      foreach(var below in Below)
      {
         below.DrawBackground(context);
         below.DrawText(context, viewport, LinkedStretches.Of([]));
      }
   }

   ///<summary>
   /// Where <paramref name="caret"/> is drawn: over the start of the char after it, or, <see cref="Caret.IsOnTheSideOfTheCharBefore"/>, over the end of the one before it, as inside code where it ends.<br/>
   /// Inside code in a line of text it's drawn wider, so a person sees whether what they type will be code.<br/>
   /// It's drawn after the <see cref="Caret.SpacesBeforeItThatAreNotShown"/>, where what is typed next will be, so a person sees that each was typed. However many they are, it stays inside the block.
   ///</summary>
   internal Rect CaretAt(Caret caret)
   {
      var width = caret.IsInCode ? WidthOfACaretInCode : WidthOfACaret;
      var drawn = CaretAt(caret.Index).WithWidth(width);
      return caret.IsOnTheSideOfTheCharBefore ? drawn.Translate(new Vector(-width, 0)) : drawn.WithX(LeftAfterTheSpaces());

      double LeftAfterTheSpaces()
      {
         var spaces = caret.IsAtTheStartOfItsBlock ? "" : caret.SpacesBeforeItThatAreNotShown; // At the start, text typed after them doesn't show them either.
         if(spaces.Length == 0) return drawn.X;

         var furthestInside = Bounds.Right - ThicknessOfLines - width;
         return Math.Max(drawn.X, Math.Min(drawn.X + _text.WidthOfSpaces(spaces), furthestInside));
      }
   }

   ///<summary>Where a caret is drawn that is before the char at <paramref name="index"/>: over the start of that char.</summary>
   internal Rect CaretAt(int index) => _text.BoundsAt(index).Translate(_originOfText).WithWidth(WidthOfACaret);

   const double WidthOfACaret = 1.5;
   const double WidthOfACaretInCode = 2.25;

   internal double HeightOfTheFirstLine => _text.Lines[0].Height;
   internal double BaselineOfTheFirstLine => _originOfText.Y + _text.Baseline;

   ///<summary>Where text as a whole starts on its first line.</summary>
   internal Point StartOfFirstLine => _originOfText;

   internal IEnumerable<LineLayout> Lines
   {
      get
      {
         var top = _originOfText.Y;
         foreach(var line in _text.Lines)
         {
            yield return new LineLayout(this, line, new Rect(_originOfText.X, top, Math.Max(line.WidthIncludingTrailingWhitespace, 1), line.Height));
            top += line.Height;
         }
      }
   }

   ///<summary>The line that a caret before the character at <paramref name="index"/> is on.</summary>
   internal LineLayout LineOf(int index) => Lines.ElementAt(_text.NumberOfTheLineAt(index));

   ///<summary>Whether <paramref name="point"/> is on <paramref name="part"/> of the block.</summary>
   internal bool Shows(PartOfABlock part, Point point) => BoundsOf(part).Any(it => it.Contains(point));

   ///<summary>Where what the markdown makes clickable at <paramref name="point"/> leads: a link, or else an image. Null when none is there.</summary>
   internal string? TargetAt(Point point) =>
      Block.Text.StretchesOfTheSameFormatting.Where(it => it.Formatting.Target is not null && Shows(PartOf(it), point))
           .Select(it => it.Formatting.Target)
           .FirstOrDefault();

   ///<summary>What includes the code at <paramref name="point"/>, or the line there that includes code. Null when neither is there.</summary>
   internal CodeInclusion? CodeInclusionAt(Point point) => Block switch
   {
      IncludedCodeBlock code when Bounds.Contains(point) => code.Code.Inclusion,
      CodeInclusionLine line when Below.Any(it => it.Bounds.Contains(point)) || Shows(PartOfABlock.AllOf(line), point) => line.Inclusion,
      _ => null
   };

   ///<summary>The position in the block's text that is nearest to <paramref name="point"/>.</summary>
   internal RenderedPosition PositionNearestTo(Point point) => (Lines.FirstOrDefault(it => point.Y < it.Bounds.Bottom) ?? Lines.Last()).PositionNearestTo(point.X);
}
