using Avalonia;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;

///<summary>A line that says what type a diagram is of, with links to the pages about that type.</summary>
sealed class DiagramCaption : IDisposable
{
   readonly DiagramType _type;
   readonly MarkdownAppearance _appearance;
   readonly TextLayout _name;
   readonly TextLayout _howToRead;
   readonly TextLayout _howToWrite;

   internal DiagramCaption(DiagramType type, MarkdownAppearance appearance)
   {
      _type = type;
      _appearance = appearance;
      _name = new TextLayout(type.Name, new Typeface(appearance.FontFamily, weight: FontWeight.SemiBold), appearance.FontSize, appearance.Foreground);
      _howToRead = Link("How to read it");
      _howToWrite = Link("How to write it");

      TextLayout Link(string text) => new(text, new Typeface(appearance.FontFamily), appearance.FontSize, appearance.LinkForeground, textDecorations: TextDecorations.Underline);
   }

   ///<summary>From left to right.</summary>
   IReadOnlyList<Part> Parts => [new(_name, Target: null), new(_howToRead, _type.PageOnReading), new(_howToWrite, _type.PageOnWriting)];

   Thickness Padding => new(_appearance.Scaled(8), _appearance.Scaled(2));
   double SpaceBetweenParts => _appearance.Scaled(14);

   internal Size Size => new Size(Parts.Sum(it => it.Text.Width) + SpaceBetweenParts * (Parts.Count - 1), Parts.Max(it => it.Text.Height)).Inflate(Padding);

   ///<summary>Nothing is seen through it, as it may be drawn over the diagram.</summary>
   internal void Draw(DrawingContext context, Point topLeft)
   {
      context.DrawRectangle(_appearance.BackgroundOfButtons, null, new Rect(topLeft, Size), _appearance.Scaled(4), _appearance.Scaled(4));
      foreach(var (part, left) in PlacedParts) part.Text.Draw(context, topLeft + new Point(left, Padding.Top));
   }

   ///<summary>Where the link at <paramref name="point"/>, counted from the corner of the caption, leads. Null when none is there.</summary>
   internal string? TargetAt(Point point) => PlacedParts.Where(it => new Rect(it.Left, 0, it.Part.Text.Width, Size.Height).Contains(point)).Select(it => it.Part.Target).FirstOrDefault();

   IEnumerable<(Part Part, double Left)> PlacedParts
   {
      get
      {
         var left = Padding.Left;
         foreach(var part in Parts)
         {
            yield return (part, left);
            left += part.Text.Width + SpaceBetweenParts;
         }
      }
   }

   public void Dispose()
   {
      _name.Dispose();
      _howToRead.Dispose();
      _howToWrite.Dispose();
   }

   ///<param name="Text">What it says.</param>
   ///<param name="Target">Where it leads. Null when it's no link.</param>
   readonly record struct Part(TextLayout Text, string? Target);
}
