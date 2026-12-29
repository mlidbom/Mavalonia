namespace Mavalonia.Markdown.Controls.Rendered.Layouts;

///<summary>Where the rows of a table are laid out, from the top down, or its columns, from the left. Each ends where the next starts.</summary>
class TableTracks
{
   internal TableTracks(IReadOnlyList<double> edges) => Edges = edges;

   ///<summary>Where each of them starts, and then where the last ends.</summary>
   internal IReadOnlyList<double> Edges { get; }

   internal double Start => Edges[0];
   internal double End => Edges[^1];

   internal double GetLength(int index) => Edges[index + 1] - Edges[index];
   internal double GetMiddle(int index) => (Edges[index] + Edges[index + 1]) / 2;

   ///<summary>The number of the row or column that <paramref name="position"/> is in. Null when it's outside of all of them.</summary>
   internal int? FindIndex(double position)
   {
      for(var index = 0; index < Edges.Count - 1; index++)
         if(Edges[index] <= position && position < Edges[index + 1]) return index;

      return null;
   }

   ///<summary>The number of the edge that is nearest to <paramref name="position"/>.</summary>
   internal int GetNearestEdge(double position) => Enumerable.Range(0, Edges.Count).MinBy(it => Math.Abs(Edges[it] - position));
}
