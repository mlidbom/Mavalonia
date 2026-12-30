using Avalonia.VisualTree;
using Mavalonia.Markdown.Controls.Specifications.Differences;

namespace Mavalonia.Markdown.Controls.Specifications.Diffs;

///<summary>A <see cref="MarkdownView"/> with a diff that a person is reading.</summary>
class DiffInAView : ViewInAWindow
{
   internal DiffInAView(string markdown, int? maxLines = null) : base("")
   {
      View.MaxDiffLines = maxLines;
      View.Markdown = markdown;
      Window.RenderFrame();
   }

   ///<summary>A view of nothing but <paramref name="code"/>, all of it.</summary>
   internal static DiffInAView Of(string code) => new(ADiff.InMarkdown(code));

   IEnumerable<SideBySideDifferenceView> DifferenceViews => View.GetVisualDescendants().OfType<SideBySideDifferenceView>().OrderBy(it => Window.PointOf(it, default).Y);

   ///<summary>What shows the one diff that is shown side by side.</summary>
   internal SideBySideDifferenceView DifferenceView => DifferenceViews.Single();

   ///<summary>Each diff that is shown side by side.</summary>
   internal IReadOnlyList<SidesOfADifference> AllSides => [..DifferenceViews.Select(it => new SidesOfADifference(it, Window))];

   ///<summary>The one diff that is shown side by side.</summary>
   internal SidesOfADifference Sides => AllSides.Single();
}
