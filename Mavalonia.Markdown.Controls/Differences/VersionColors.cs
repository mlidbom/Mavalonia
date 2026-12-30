namespace Mavalonia.Markdown.Controls.Differences;

///<summary>What the changes in one of two versions are drawn in.</summary>
///<param name="ChangedLine">Is behind a line that the other version doesn't have.</param>
///<param name="ChangedWord">Is behind a word that the similar line of the other version doesn't have.</param>
///<param name="MissingLines">A line across the version, where the other one has lines that this one doesn't have.</param>
sealed record VersionColors(ThemeBrush ChangedLine, ThemeBrush ChangedWord, ThemeBrush MissingLines)
{
   internal static readonly VersionColors Before = new(DifferenceColors.RemovedLine, DifferenceColors.RemovedWord, DifferenceColors.PlaceOfAddedLines);

   internal static readonly VersionColors After = new(DifferenceColors.AddedLine, DifferenceColors.AddedWord, DifferenceColors.PlaceOfRemovedLines);
}
