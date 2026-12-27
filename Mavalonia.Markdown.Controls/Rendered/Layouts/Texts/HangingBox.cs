using Avalonia;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;

///<summary>The box that the text of a task starts with where it's only read, with the spaces after it. It's drawn to the left of the text, so that all lines of that start under one another.</summary>
///<remarks>It takes no room on its line: Avalonia can't have the first line of a text start further to the left than the others.</remarks>
class HangingBox : DrawableTextRun
{
   readonly DrawnBox _box;
   readonly double _distanceToTheText;

   ///<param name="box">The box.</param>
   ///<param name="length">How many chars the box and the spaces after it are.</param>
   ///<param name="distanceToTheText">How far to the left of the text the box starts.</param>
   internal HangingBox(DrawnBox box, int length, double distanceToTheText)
   {
      _box = box;
      _distanceToTheText = distanceToTheText;
      Length = length;
   }

   public override TextRunProperties? Properties => _box.Properties;
   public override int Length { get; }
   public override Size Size => new(0, _box.Size.Height);
   public override double Baseline => _box.Baseline;

   public override void Draw(DrawingContext drawingContext, Point origin) => _box.Draw(drawingContext, origin.WithX(origin.X - _distanceToTheText));

   ///<summary>How far from the start of the text the char at <paramref name="index"/> starts, which is the box, one of the spaces after it, or the first char of the text: to the left of that, so less than 0, but for the last.</summary>
   internal double LeftOf(int index)
   {
      var widthOfTheSpaces = _distanceToTheText - _box.Size.Width;
      return index == 0 ? -_distanceToTheText : -widthOfTheSpaces * (Length - index) / Math.Max(1, Length - 1);
   }

   ///<summary>The index of the char that starts nearest to <paramref name="x"/>, which is from the start of the text as <see cref="LeftOf"/> is: up to that of the first char of the text.</summary>
   internal int IndexNearestTo(double x) => Enumerable.Range(0, Length + 1).MinBy(it => Math.Abs(LeftOf(it) - x));
}
