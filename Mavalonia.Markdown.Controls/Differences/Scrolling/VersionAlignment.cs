namespace Mavalonia.Markdown.Controls.Differences.Scrolling;

///<summary>Which heights in two versions belong together.<br/>
/// It has a height of its own, the common one, in which each change is as high as in the version where it is higher. Going through that at an even pace goes through all of both versions, and one waits while the other goes through what only that has.</summary>
sealed class VersionAlignment
{
   ///<param name="changes">Where each change is in the two versions, from the first to the last.</param>
   ///<param name="beforeHeight">That of all of the former version.</param>
   ///<param name="afterHeight">That of all of the other version.</param>
   public VersionAlignment(IEnumerable<(VerticalRange Before, VerticalRange After)> changes, double beforeHeight, double afterHeight)
   {
      var aligned = new List<AlignedHeights> { new(0, 0, 0) };
      foreach(var (before, after) in changes)
      {
         Add(before.Top, after.Top);
         Add(before.Bottom, after.Bottom);
      }

      Add(beforeHeight, afterHeight);
      CommonHeight = aligned[^1].Common;
      Before = new HeightConversion([..aligned.Select(it => new HeightConversion.Point(it.Before, it.Common))]);
      After = new HeightConversion([..aligned.Select(it => new HeightConversion.Point(it.After, it.Common))]);

      void Add(double before, double after)
      {
         var last = aligned[^1];
         aligned.Add(new AlignedHeights(before, after, last.Common + Math.Max(before - last.Before, after - last.After)));
      }
   }

   public double CommonHeight { get; }

   ///<summary>Between the heights in the former version and the common ones.</summary>
   public HeightConversion Before { get; }

   ///<summary>Between the heights in the other version and the common ones.</summary>
   public HeightConversion After { get; }

   ///<summary>Heights that are level when the versions are aligned.</summary>
   readonly record struct AlignedHeights(double Before, double After, double Common);
}
