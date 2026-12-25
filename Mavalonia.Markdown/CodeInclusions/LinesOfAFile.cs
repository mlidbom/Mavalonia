namespace Mavalonia.Markdown.CodeInclusions;

///<summary>Some lines of a file, one after the other. The first line of a file is number 1.</summary>
///<param name="First">The number of the first.</param>
///<param name="Last">The number of the last. One less than <paramref name="First"/> when there are none, as between two lines that say where a region starts and ends.</param>
readonly record struct LinesOfAFile(int First, int Last)
{
   ///<summary>As the end of a link to them says it, such as <c>L12-L16</c>, as on GitHub.</summary>
   internal string InALink => Last > First ? $"L{First}-L{Last}" : $"L{First}";

   public override string ToString() => Last > First ? $"{First}-{Last}" : $"{First}";
}
