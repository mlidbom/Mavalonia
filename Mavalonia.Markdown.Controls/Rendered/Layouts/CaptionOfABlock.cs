using Avalonia;
using Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts;

///<summary>The caption of the diagram that a block describes: when it's shown, and where.</summary>
readonly record struct CaptionOfABlock(BlockLayout Block, DiagramCaption Caption)
{
   ///<summary>Between it and what is beside it.</summary>
   internal const double SpaceAround = 4;

   ///<summary>The room that <paramref name="caption"/> needs above a block.</summary>
   internal static double SpaceAboveFor(DiagramCaption caption) => caption.Size.Height + SpaceAround;

   ///<summary>The room that it needs to the left of the buttons of the block, to be above that beside them.</summary>
   internal double WidthBesideTheButtons => Caption.Size.Width + SpaceAround;

   ///<summary>Whether it's shown while the pointer is at <paramref name="point"/>: at the diagram, or, while none is drawn of the code as it is, at the code or at why there is none.</summary>
   internal bool IsShownAt(Point point) => Block.IsBesideOrAbove(Block.Diagram?.Bounds ?? Block.BoundsWithWhatIsBelow, point);

   ///<summary>
   /// Where it's shown: above the block, where there's room for it beside the buttons, which are <paramref name="widthOfTheButtons"/> wide, before <paramref name="right"/>.<br/>
   /// Otherwise in the corner of the diagram, or, when none is drawn, beside the code, as far as there's room there. Then it's over the first line, which has little more than the type.
   ///</summary>
   internal PlacedCaption Place(double right, double widthOfTheButtons)
   {
      if(Block.SpaceAbove > 0 && Block.Bounds.Left + WidthBesideTheButtons + widthOfTheButtons <= right) return new PlacedCaption(Caption, AboveTheBlock);

      return new PlacedCaption(Caption, Block.Diagram is {} diagram ? InTheCornerOf(diagram) : BesideTheCode(right));
   }

   Point AboveTheBlock => Block.Bounds.TopLeft - new Point(0, SpaceAboveFor(Caption));
   static Point InTheCornerOf(BlockLayout diagram) => diagram.Bounds.TopLeft + new Point(SpaceAround, SpaceAround);
   Point BesideTheCode(double right) => new(Math.Min(Block.Bounds.Right + SpaceAround, right - Caption.Size.Width), Block.Bounds.Top + SpaceAround);
}
