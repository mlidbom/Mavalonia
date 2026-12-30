namespace Mavalonia.Markdown.Diffs;

///<summary>A part of a file in which something was changed, with the lines around that.</summary>
///<param name="Before">Where it was before the change.</param>
///<param name="After">Where it is after the change.</param>
///<param name="Lines">From the first to the last. None of a file that was only renamed.</param>
sealed record DiffHunk(DiffHunkSide Before, DiffHunkSide After, IReadOnlyList<DiffLine> Lines);
