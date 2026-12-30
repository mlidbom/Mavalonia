using Mavalonia.Markdown.Differences;

namespace Mavalonia.Markdown.Controls.Differences;

///<summary>What changes are drawn in: red for what was removed and green for what was added.</summary>
static class DifferenceColors
{
   internal static readonly ThemeBrush AddedLine = new("#E3F4E6", "#1E3A22");
   internal static readonly ThemeBrush RemovedLine = new("#FBE6E4", "#3F1F1E");

   ///<param name="kind">Of a line that was removed or added.</param>
   internal static ThemeBrush GetLineBrush(DifferenceKind kind) => kind == DifferenceKind.Added ? AddedLine : RemovedLine;

   internal static readonly ThemeBrush AddedWord = new("#A9DFB2", "#2F6B3B");
   internal static readonly ThemeBrush RemovedWord = new("#F5BDB8", "#7A3431");

   ///<summary>A line across a version, where the other one has lines that were added.</summary>
   internal static readonly ThemeBrush PlaceOfAddedLines = new("#3A9E4F", "#6CB46F");

   ///<summary>A line across a version, where the other one has lines that were removed.</summary>
   internal static readonly ThemeBrush PlaceOfRemovedLines = new("#AE2539", "#E5605A");

   internal static readonly ThemeBrush AdditionConnector = new("#CDEBD2", "#28512F");
   internal static readonly ThemeBrush RemovalConnector = new("#F6CECA", "#5A2A28");
   internal static readonly ThemeBrush ReplacementConnector = new("#DCE6F0", "#2C3743");

   ///<summary>Behind the header of a hunk, and between the two that belong together. What is behind it is seen through it.</summary>
   internal static readonly ThemeBrush Header = new("#20808080", "#30808080");
}
