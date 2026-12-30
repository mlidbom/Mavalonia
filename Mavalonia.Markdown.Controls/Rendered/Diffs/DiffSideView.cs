using Avalonia;
using Avalonia.Media;
using Mavalonia.Markdown.Controls.Differences;
using Mavalonia.Markdown.Controls.Rendered.Layouts;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Diffs;

///<summary>Shows the code of a diff, as it was before the change or as it is after that, with a header above each hunk.</summary>
sealed class DiffSideView : VersionMarkdownView
{
   ///<summary>Between the code of a hunk and the header of the next.</summary>
   const double SpaceBetweenHunks = 14;

   const double SpaceBelowHeader = 7;

   ///<summary>Around the code of a side, and above the first header.</summary>
   static readonly Thickness CodeMargin = new(8, 6);

   ///<summary>For each header, by its number.</summary>
   IReadOnlyDictionary<int, double> _extraSpaceAboveHeaders = new Dictionary<int, double>();

   ///<param name="followsLinksOnClick">See <see cref="FollowsLinksOnClick"/>.</param>
   internal DiffSideView(bool followsLinksOnClick)
   {
      FollowsLinksOnClick = followsLinksOnClick;
      Padding = CodeMargin;
      CodeBackground = Brushes.Transparent; // What the diff is shown on is behind it.
   }

   ///<summary>What the application's styles set for a <see cref="MarkdownView"/> is for the one that the diff is in, which this one follows.</summary>
   protected override Type StyleKeyOverride => typeof(DiffSideView);

   internal override bool WrapsLines => false;

   ///<summary>As in the text around the diff.</summary>
   internal override bool FollowsLinksOnClick { get; }

   ///<summary>The same at any width, as none of its lines wraps: it needn't be laid out anew while a person makes a side wider.</summary>
   private protected override double GetLayoutWidth(double width) => double.PositiveInfinity;

   ///<summary>Those of the diff copy and open all of it.</summary>
   private protected override bool HasCodeBlockButtons => false;

   private protected override CodeSheetLayout CodeSheet => new(GetSpaceAbove);

   double GetSpaceAbove(RenderedBlock block)
   {
      var number = Shown.Rendered.NumberOf(block);
      if(!IsHeader(block)) return number == 0 ? 0 : IsHeader(Shown.Rendered.Blocks[number - 1]) ? SpaceBelowHeader : SpaceBetweenHunks;

      var headerNumber = Shown.Rendered.Blocks.Take(number).Count(IsHeader);
      return (number == 0 ? 0 : SpaceBetweenHunks) + _extraSpaceAboveHeaders.GetValueOrDefault(headerNumber);
   }

   static bool IsHeader(RenderedBlock block) => block is not CodeBlock;

   ///<summary>How much space more than usual there is above some headers, by their number.</summary>
   internal IReadOnlyDictionary<int, double> ExtraSpaceAboveHeaders
   {
      set
      {
         if(value.Count == 0 && _extraSpaceAboveHeaders.Count == 0) return;
         _extraSpaceAboveHeaders = value;
         LayOutAnewWithTheSameTexts();
      }
   }

   ///<returns>How far below the top of the view each header is, from the first to the last.</returns>
   internal IReadOnlyList<double> FindHeaderTops()
   {
      var layout = Layout;
      return [..Shown.Rendered.Blocks.Where(IsHeader).Select(it => layout.BoundsOf(it).Top)];
   }

   ///<returns>How high the view is, also before it has been measured.</returns>
   internal double FindHeight() => Layout.Size.Height;

   ///<returns>How high a view is that has <paramref name="count"/> lines of code, each <paramref name="lineHeight"/> high, and no headers.</returns>
   internal static double GetHeightOfLines(int count, double lineHeight) => count * lineHeight + CodeMargin.Top + CodeMargin.Bottom;
}
