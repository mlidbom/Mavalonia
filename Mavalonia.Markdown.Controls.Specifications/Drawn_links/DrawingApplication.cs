using Avalonia;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Specifications.Drawn_links;

///<summary>An application that draws the links that lead to <c>chip:</c> and something, each 60 wide and 16 high, but for <c>chip:wide</c>, which would be far wider than the window.</summary>
class DrawingApplication
{
   ///<summary>The links that it was asked for, in that order.</summary>
   internal List<LinkToDraw> AskedFor { get; } = [];

   ///<summary>The colour that it draws them in.</summary>
   internal IBrush Colour { get; set; } = Brushes.Orange;

   ///<summary>The links that it draws no more, or not yet, by where they lead.</summary>
   internal HashSet<string> NotDrawn { get; } = [];

   ///<summary>What it has drawn, by the links.</summary>
   internal Dictionary<LinkToDraw, ChipInOneColour> Drawings { get; } = [];

   internal LinkDrawing? Draw(LinkToDraw link)
   {
      AskedFor.Add(link);
      if(!link.Target.StartsWith("chip:", StringComparison.Ordinal) || NotDrawn.Contains(link.Target)) return null;

      return Drawings[link] = new ChipInOneColour(Colour) { Size = link.Target == "chip:wide" ? new Size(5000, ChipInOneColour.Height) : new Size(ChipInOneColour.Width, ChipInOneColour.Height) };
   }
}
