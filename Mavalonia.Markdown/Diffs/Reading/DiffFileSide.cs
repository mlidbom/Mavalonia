namespace Mavalonia.Markdown.Diffs.Reading;

///<summary>A file before or after the change.</summary>
///<param name="Name">Null when the diff doesn't say it, and when there is no such file.</param>
///<param name="Exists">Whether there is such a file: there is none before one was added, nor after one was deleted.</param>
sealed record DiffFileSide(DiffFileName? Name, bool Exists)
{
   internal static readonly DiffFileSide Unnamed = new(Name: null, Exists: true);

   internal static readonly DiffFileSide Missing = new(Name: null, Exists: false);

   internal DiffHunkSide CreateHunkSide(int? firstLine, bool isFirstHunk) => Exists ? new DiffHunkSide(isFirstHunk ? Name : null, firstLine) : default;
}
