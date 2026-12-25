using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>Ranges of a <see cref="PlainText"/> in place of which other text is displayed, longer or shorter: says where the rest of it is then.</summary>
///<param name="replacements">Each range, with how long what is displayed in place of it is. In the order of the text, and none overlaps another.</param>
sealed class ReplacedRanges(IReadOnlyList<(PlainTextRange Range, int LengthDisplayed)> replacements)
{
   ///<summary>Where <paramref name="range"/> is in the text that is displayed. Any part of a replaced range covers all that is displayed in place of it.</summary>
   internal PlainTextRange Displayed(PlainTextRange range)
   {
      var start = Displayed(range.Start, atEnd: false);
      return new PlainTextRange(start, range.Length == 0 ? 0 : Displayed(range.End, atEnd: true) - start);
   }

   ///<summary>Where <paramref name="index"/> is in the text that is displayed. Inside a replaced range, that is where what is displayed in place of it starts, or, with <paramref name="atEnd"/>, where that ends.</summary>
   internal int Displayed(int index, bool atEnd)
   {
      var difference = 0;
      foreach(var (range, lengthDisplayed) in replacements)
      {
         if(index <= range.Start) break;
         if(index < range.End) return range.Start + difference + (atEnd ? lengthDisplayed : 0);
         difference += lengthDisplayed - range.Length;
      }
      return index + difference;
   }
}
