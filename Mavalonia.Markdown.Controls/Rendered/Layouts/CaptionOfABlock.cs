using Avalonia;
using Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts;

///<summary>
/// Where the caption of the diagram that a block describes is shown, which is decided as the block is laid out, so that nothing moves as the caption comes and goes.<br/>
/// It's where nothing is, or over the top of a diagram that is high. Where there's room for neither, room is kept for it below the block.
///</summary>
sealed class CaptionOfABlock
{
   ///<summary>Between it and what is beside it.</summary>
   const double SpaceAround = 4;

   ///<summary>
   /// The most of the height of a diagram that it may take when it's over that. In a lower diagram it would hide the names in the first row of what that shows,<br/>
   /// such as all there is to the left in a flowchart with a single row of nodes, and be where a person clicks to open it.
   ///</summary>
   const double LargestPartOfTheHeightToCover = 0.1;

   ///<summary>How much less room there may seem to be than there is: a view that is as wide as it needs to be adds the same widths in another order, which rounds the sum otherwise.</summary>
   const double Rounding = 0.001;

   readonly CaptionInLines _caption;
   readonly double _right;

   ///<param name="caption">The caption.</param>
   ///<param name="left">Where the block starts.</param>
   ///<param name="right">How far to the right there's room.</param>
   ///<param name="widthOfTheButtons">The room that the buttons of the block need. Null when it has none.</param>
   internal CaptionOfABlock(DiagramCaption caption, double left, double right, double? widthOfTheButtons)
   {
      _caption = caption.Within(right - left);
      _right = right;
      StartOfTheButtonsBesideIt = left + caption.OnOneLine.Size.Width + SpaceAround;
      IsBesideTheButtons = widthOfTheButtons is {} width && StartOfTheButtonsBesideIt + width <= right + Rounding;
   }

   ///<summary>Whether there's room for it above the block, beside the buttons.</summary>
   internal bool IsBesideTheButtons { get; }

   ///<summary>How far to the left the buttons can start for it to be beside them, whether or not there's room for that.</summary>
   internal double StartOfTheButtonsBesideIt { get; }

   ///<summary>What it needs beside something, or above or below it.</summary>
   double Height => _caption.Size.Height + SpaceAround;

   ///<summary>The room that it needs above the block. 0 when it's shown elsewhere.</summary>
   internal double SpaceAbove => IsBesideTheButtons ? Height : 0;

   ///<summary>The room that it needs below <paramref name="block"/> and what is below that. 0 when it's shown elsewhere.</summary>
   internal double SpaceBelow(BlockLayout block) => PlaceElsewhereThanBelow(block) is null ? Height : 0;

   internal PlacedCaption PlaceAt(BlockLayout block) => new(_caption, PlaceElsewhereThanBelow(block) ?? BelowIt(block));

   ///<summary>Its place above <paramref name="block"/>, or among what that shows. Null when there's room for it at neither.</summary>
   Point? PlaceElsewhereThanBelow(BlockLayout block) => IsBesideTheButtons ? AboveIt(block) : PlaceAmongWhatIsShown(block);

   Point AboveIt(BlockLayout block) => block.Bounds.TopLeft - new Point(0, Height);
   static Point BelowIt(BlockLayout block) => block.BoundsWithWhatIsBelow.BottomLeft + new Point(0, SpaceAround);

   ///<summary>
   /// Its place at the diagram, or, when none is drawn of the code as it is now, at the code. Null when there's no room for it there.<br/>
   /// While a diagram is outdated, there's room for it when there was before, so that what is below stays where it is while a person writes.
   ///</summary>
   Point? PlaceAmongWhatIsShown(BlockLayout block)
   {
      if(!_caption.IsOnOneLine) return null;
      if(block.DiagramOrOutdatedOne is not {} diagram) return BesideTheCode(block);
      if(PlaceAtADiagram(diagram.BoundsOfWhatItShows) is not {} atTheDiagram) return null;

      return block.Diagram is null ? BesideTheCode(block) : atTheDiagram;
   }

   ///<summary>To the right of the code, as far as there's room there. Then it's over the first line, which has little more than the type.</summary>
   Point BesideTheCode(BlockLayout block) => new(Math.Min(block.Bounds.Right + SpaceAround, _right - _caption.Size.Width), block.Bounds.Top + SpaceAround);

   ///<summary>In the corner of <paramref name="diagram"/>, or else to the right of it. Null when the diagram is too low for it to be over that, and there's no room to the right.</summary>
   Point? PlaceAtADiagram(Rect diagram)
   {
      Point[] places = [diagram.TopLeft + new Point(SpaceAround, SpaceAround), diagram.TopRight + new Point(SpaceAround, SpaceAround)];
      return places.Where(HasRoom).Select(it => (Point?)it).FirstOrDefault();

      bool HasRoom(Point topLeft)
      {
         var bounds = new Rect(topLeft, _caption.Size);
         return bounds.Right <= _right && bounds.Bottom <= diagram.Bottom && bounds.Intersect(diagram).Height <= LargestPartOfTheHeightToCover * diagram.Height;
      }
   }
}
