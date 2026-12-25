namespace Mavalonia.Markdown.CodeInclusions;

///<summary>Some lines of a file, one after the other. The first line of a file is number 1.</summary>
///<param name="First">The number of the first.</param>
///<param name="Last">The number of the last. One less than <paramref name="First"/> when there are none, as between two lines that say where a region starts and ends.</param>
readonly record struct LinesOfAFile(int First, int Last)
{
   ///<summary>As the end of a link to them says it, such as <c>L12-L16</c>, as on GitHub. One line is <c>L12-L12</c>, so that it's to be selected too, and not only gone to. Where there are none, it's the line to go to.</summary>
   internal string InALink => Last >= First ? $"L{First}-L{Last}" : $"L{First}";

   ///<summary>The number that <see cref="Last"/> has when the lines go on to the end of the file, however long that is.</summary>
   internal const int EndOfTheFile = int.MaxValue;

   ///<summary>As whoever includes them says them, such as <c>12-16</c>, or <c>12-</c> up to the end.</summary>
   public override string ToString() => Last == EndOfTheFile ? $"{First}-" : Last > First ? $"{First}-{Last}" : $"{First}";
}
