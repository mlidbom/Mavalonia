namespace Mavalonia.Markdown.Diffs;

///<summary>Where a <see cref="DiffHunk"/> is, before or after the change.</summary>
///<param name="File">The file that it's in, for the first <see cref="DiffHunk"/> of one. Null for the others, when the diff doesn't say which file it is, and when there is no file on this side of the change, as before one was added.</param>
///<param name="FirstLine">The number of its first line, or, when it has no lines on this side, that of the line before it. Null when the diff doesn't say, and when there is no file on this side.</param>
readonly record struct DiffHunkSide(DiffFileName? File, int? FirstLine);
