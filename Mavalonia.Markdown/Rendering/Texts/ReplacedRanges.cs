namespace Mavalonia.Markdown.Rendering.Texts;

///<summary>Ranges of a text in place of which other text is displayed, longer or shorter: says where the rest of it is then.</summary>
sealed class ReplacedRanges
{
   readonly IReadOnlyList<Replacement> _replacements;

   ///<param name="replacements">Each range, with how long what is displayed in place of it is. In the order of the text, and none overlaps another.</param>
   internal ReplacedRanges(IEnumerable<(PlainTextRange Range, int LengthDisplayed)> replacements)
   {
      var all = new List<Replacement>();
      var difference = 0;
      foreach(var (range, lengthDisplayed) in replacements)
      {
         all.Add(new Replacement(range, new PlainTextRange(range.Start + difference, lengthDisplayed)));
         difference += lengthDisplayed - range.Length;
      }

      _replacements = all;
   }

   ///<summary>Where <paramref name="range"/> is in the text that is displayed. Any part of a replaced range covers all that is displayed in place of it.</summary>
   internal PlainTextRange Displayed(PlainTextRange range)
   {
      var start = Displayed(range.Start, atEnd: false);
      return new PlainTextRange(start, range.Length == 0 ? 0 : Displayed(range.End, atEnd: true) - start);
   }

   ///<summary>Where <paramref name="index"/> is in the text that is displayed. Inside a replaced range, that is where what is displayed in place of it starts, or, with <paramref name="atEnd"/>, where that ends.</summary>
   internal int Displayed(int index, bool atEnd)
   {
      var countBeforeIt = _replacements.BinarySearchForTheFirst(it => it.Range.Start >= index);
      if(countBeforeIt == 0) return index;

      var (range, displayed) = _replacements[countBeforeIt - 1];
      if(index < range.End) return atEnd ? displayed.End : displayed.Start;
      return index - range.End + displayed.End;
   }

   ///<param name="Range">What is replaced.</param>
   ///<param name="Displayed">Where what is displayed in place of it is.</param>
   readonly record struct Replacement(PlainTextRange Range, PlainTextRange Displayed);
}
